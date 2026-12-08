using PhotoEditor.Core.Abstractions;
using PhotoEditor.Core.Editing;
using PhotoEditor.Core.Model;
using PhotoEditor.Infrastructure;

namespace PhotoEditor.WinForms;

/// <summary>
/// Главное окно фоторедактора: список изображений слева, просмотр и операции справа.
/// Вся работа с пикселями идёт через существующие классы Core/Infrastructure —
/// форма только вызывает операции и перерисовывает картинку.
/// </summary>
public sealed class MainForm : Form
{
    private readonly IImageCodec _codec = new ImageSharpCodec();
    private readonly ITextRenderer _textRenderer = new ImageSharpTextRenderer();
    private readonly IWorkspaceRepository _repository;
    private readonly string _projectFolder;

    private readonly Workspace _workspace;
    // По одному редактору на фото — чтобы история undo/redo жила между операциями
    private readonly Dictionary<string, ImageEditor> _editors = new(StringComparer.OrdinalIgnoreCase);

    // FormattingEnabled: в списке хранятся имена, а показываются имена с пометкой «[коллаж]» (см. OnFormatImageItem)
    private readonly ListBox _images = new() { Dock = DockStyle.Fill, FormattingEnabled = true };
    // Панель операций редактирования: доступна только для фото, коллаж сначала склеивают
    private readonly FlowLayoutPanel _editTools = new() { Dock = DockStyle.Fill, AutoSize = true };
    private readonly PictureBox _picture = new() { Dock = DockStyle.Fill, SizeMode = PictureBoxSizeMode.Zoom, BackColor = System.Drawing.Color.FromArgb(40, 40, 40) };
    private readonly ListBox _history = new() { Dock = DockStyle.Fill };
    private readonly ComboBox _angle = new() { DropDownStyle = ComboBoxStyle.DropDownList, Width = 70 };
    private readonly Button _undoButton = new() { Text = "Отменить" };
    private readonly Button _redoButton = new() { Text = "Вернуть" };
    private readonly ToolStripStatusLabel _status = new() { Spring = true, TextAlign = System.Drawing.ContentAlignment.MiddleLeft };

    /// <summary>Создаёт главное окно и загружает последний сохранённый проект.</summary>
    public MainForm()
    {
        Text = "Фоторедактор";
        Width = 1150;
        Height = 720;
        StartPosition = FormStartPosition.CenterScreen;

        _repository = new JsonWorkspaceRepository(_codec);
        _projectFolder = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "project");
        _workspace = LoadLastProject();

        BuildLayout();
        WireEvents();
        RefreshImages();
        UpdateState();
    }

    // ---------- Построение окна ----------

    private void BuildLayout()
    {
        var root = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 2 };
        root.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 240));
        root.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        root.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        root.RowStyles.Add(new RowStyle(SizeType.AutoSize)); // статусная строка

        // Левая колонка: список изображений + кнопки файловых операций
        var left = new TableLayoutPanel { Dock = DockStyle.Fill, RowCount = 2 };
        left.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        left.RowStyles.Add(new RowStyle(SizeType.AutoSize));

        var fileButtons = new FlowLayoutPanel { Dock = DockStyle.Fill, AutoSize = true, FlowDirection = FlowDirection.TopDown, WrapContents = false };
        fileButtons.Controls.Add(MakeButton("Открыть…", OnOpen));
        fileButtons.Controls.Add(MakeButton("Экспорт…", OnExport));
        fileButtons.Controls.Add(MakeButton("Сохранить проект", OnSaveProject));
        fileButtons.Controls.Add(MakeButton("Переименовать…", OnRename));
        fileButtons.Controls.Add(MakeButton("Удалить", OnDelete));

        fileButtons.Controls.Add(new Label { Text = "Коллаж", AutoSize = true, Margin = new Padding(4, 10, 4, 0), Font = new Font(Font, FontStyle.Bold) });
        fileButtons.Controls.Add(MakeButton("Новый коллаж…", OnNewCollage));
        fileButtons.Controls.Add(MakeButton("Добавить в коллаж…", OnAddToCollage));
        fileButtons.Controls.Add(MakeButton("Убрать из коллажа…", OnRemoveFromCollage));
        fileButtons.Controls.Add(MakeButton("Сменить макет…", OnChangeLayout));
        fileButtons.Controls.Add(MakeButton("Склеить в фото…", OnFlatten));

        left.Controls.Add(_images, 0, 0);
        left.Controls.Add(fileButtons, 0, 1);

        // Правая колонка: панель операций, просмотр, история
        var right = new TableLayoutPanel { Dock = DockStyle.Fill, RowCount = 3 };
        right.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        right.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        right.RowStyles.Add(new RowStyle(SizeType.Absolute, 110));

        FlowLayoutPanel toolbar = _editTools;
        toolbar.Controls.Add(MakeButton("Яркость…", OnBrightness));
        toolbar.Controls.Add(MakeButton("Серый", (_, _) => ApplyOperation(new GrayscaleFilter())));
        toolbar.Controls.Add(MakeButton("Инверсия", (_, _) => ApplyOperation(new InvertFilter())));
        toolbar.Controls.Add(MakeButton("Сепия", (_, _) => ApplyOperation(new SepiaFilter())));
        _angle.Items.AddRange(new object[] { 90, 180, 270 });
        _angle.SelectedIndex = 0;
        toolbar.Controls.Add(_angle);
        toolbar.Controls.Add(MakeButton("Повернуть", OnRotate));
        toolbar.Controls.Add(MakeButton("Обрезать…", OnCrop));
        toolbar.Controls.Add(MakeButton("Текст…", OnText));
        toolbar.Controls.Add(MakeButton("Пиксель…", OnPixel));
        toolbar.Controls.Add(_undoButton);
        toolbar.Controls.Add(_redoButton);

        var historyGroup = new GroupBox { Text = "История операций", Dock = DockStyle.Fill };
        historyGroup.Controls.Add(_history);

        right.Controls.Add(toolbar, 0, 0);
        right.Controls.Add(_picture, 0, 1);
        right.Controls.Add(historyGroup, 0, 2);

        var statusStrip = new StatusStrip();
        statusStrip.Items.Add(_status);

        root.Controls.Add(left, 0, 0);
        root.Controls.Add(right, 1, 0);
        root.Controls.Add(statusStrip, 0, 1);
        root.SetColumnSpan(statusStrip, 2);

        Controls.Add(root);
    }

    private static Button MakeButton(string text, EventHandler onClick)
    {
        var button = new Button { Text = text, AutoSize = true, Margin = new Padding(4) };
        button.Click += onClick;
        return button;
    }

    private void WireEvents()
    {
        _images.SelectedIndexChanged += (_, _) => UpdateState();
        _images.Format += OnFormatImageItem;
        _undoButton.Click += (_, _) =>
        {
            ImageEditor? editor = CurrentEditor();
            if (editor is { CanUndo: true })
            {
                editor.Undo();
                UpdateState();
            }
        };
        _redoButton.Click += (_, _) =>
        {
            ImageEditor? editor = CurrentEditor();
            if (editor is { CanRedo: true })
            {
                editor.Redo();
                UpdateState();
            }
        };
    }

    // ---------- Состояние окна ----------

    /// <summary>Выбранное в списке изображение: фото или коллаж.</summary>
    private IImage? CurrentImage()
    {
        if (_images.SelectedItem is not string name)
            return null;
        return _workspace.Find(name);
    }

    /// <summary>Выбранное фото; null, если ничего не выбрано или выбран коллаж.</summary>
    private Photo? CurrentPhoto() => CurrentImage() as Photo;

    private ImageEditor? CurrentEditor()
    {
        Photo? photo = CurrentPhoto();
        if (photo is null)
            return null;

        if (!_editors.TryGetValue(photo.Name, out ImageEditor? editor))
        {
            editor = new ImageEditor(photo);
            _editors[photo.Name] = editor;
        }
        return editor;
    }

    /// <summary>Заново заполнить список изображений.</summary>
    /// <param name="select">Какое имя выбрать после обновления; null — первое в списке.</param>
    private void RefreshImages(string? select = null)
    {
        _images.Items.Clear();
        foreach (IImage image in _workspace.Images)
            _images.Items.Add(image.Name);

        IImage? wanted = select is null ? null : _workspace.Find(select);
        if (wanted is not null)
            _images.SelectedItem = wanted.Name;
        else if (_images.Items.Count > 0)
            _images.SelectedIndex = 0;
    }

    // В списке лежат имена, а показываем имя с пометкой, если это коллаж
    private void OnFormatImageItem(object? sender, ListControlConvertEventArgs e)
    {
        if (e.ListItem is string name && _workspace.Find(name) is Collage)
            e.Value = $"{name}   [коллаж]";
    }

    /// <summary>Перерисовать картинку, историю и кнопки под текущее состояние.</summary>
    private void UpdateState()
    {
        IImage? image = CurrentImage();
        Photo? photo = image as Photo;
        ImageEditor? editor = CurrentEditor();

        // Render работает для любого IImage: коллаж собирается из своих элементов при каждом показе
        Bitmap? old = _picture.Image as Bitmap;
        _picture.Image = image is null ? null : BitmapConverter.ToBitmap(image.Render());
        old?.Dispose();

        _editTools.Enabled = photo is not null;

        _history.Items.Clear();
        if (editor is not null)
            foreach (string entry in editor.History)
                _history.Items.Add(entry);

        _undoButton.Enabled = editor is { CanUndo: true };
        _redoButton.Enabled = editor is { CanRedo: true };
        _status.Text = image switch
        {
            null => "Откройте изображение кнопкой «Открыть…» слева.",
            Collage collage =>
                $"{collage.Name}: коллаж {collage.Width}×{collage.Height}, макет {collage.Layout.Id}, " +
                $"занято {collage.Items.Count} из {collage.Layout.SlotCount}. " +
                "Чтобы применять фильтры, склейте его в фото.",
            _ => $"{image.Name}: {image.Width}×{image.Height}",
        };
    }

    // ---------- Операции редактирования ----------

    /// <summary>Применить операцию к выбранному фото и обновить окно.</summary>
    private void ApplyOperation(IImageOperation operation)
    {
        ImageEditor? editor = CurrentEditor();
        if (editor is null)
        {
            MessageBox.Show("Сначала выберите фото в списке слева.", "Нет выбранного фото",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        try
        {
            editor.Apply(operation);
            _status.Text = $"{operation.Name}: готово.";
        }
        catch (Exception ex) when (ex is ArgumentException or InvalidOperationException or NotSupportedException)
        {
            MessageBox.Show(ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
        UpdateState();
    }

    private void OnBrightness(object? sender, EventArgs e)
    {
        int? delta = InputDialog.AskInt("Яркость", "Изменение яркости (−255…255):", -255, 255, 20);
        if (delta is not null)
            ApplyOperation(new BrightnessFilter(delta.Value));
    }

    private void OnRotate(object? sender, EventArgs e)
    {
        var angle = (RotationAngle)(int)(_angle.SelectedItem ?? 90);
        ApplyOperation(new RotateOperation(angle));
    }

    private void OnCrop(object? sender, EventArgs e)
    {
        Photo? photo = CurrentPhoto();
        if (photo is null)
        {
            ApplyOperationStub();
            return;
        }

        int? x = InputDialog.AskInt("Обрезка", $"X левого верхнего угла (0…{photo.Width - 1}):", 0, photo.Width - 1, 0);
        if (x is null) return;
        int? y = InputDialog.AskInt("Обрезка", $"Y левого верхнего угла (0…{photo.Height - 1}):", 0, photo.Height - 1, 0);
        if (y is null) return;
        int? w = InputDialog.AskInt("Обрезка", $"Ширина области (1…{photo.Width - x.Value}):", 1, photo.Width - x.Value, photo.Width - x.Value);
        if (w is null) return;
        int? h = InputDialog.AskInt("Обрезка", $"Высота области (1…{photo.Height - y.Value}):", 1, photo.Height - y.Value, photo.Height - y.Value);
        if (h is null) return;

        ApplyOperation(new CropOperation(new Rect(x.Value, y.Value, w.Value, h.Value)));
    }

    private void OnText(object? sender, EventArgs e)
    {
        string? text = InputDialog.AskText("Надпись", "Текст:");
        if (text is null) return;
        int? x = InputDialog.AskInt("Надпись", "X положения текста:", 0, 100000, 10);
        if (x is null) return;
        int? y = InputDialog.AskInt("Надпись", "Y положения текста:", 0, 100000, 10);
        if (y is null) return;
        int? size = InputDialog.AskInt("Надпись", "Размер шрифта:", 6, 200, 24);
        if (size is null) return;
        string? colorText = InputDialog.AskText("Надпись", "Цвет #RRGGBB (пусто — белый):");
        if (colorText is null && string.IsNullOrWhiteSpace(colorText))
            colorText = "#FFFFFF";

        try
        {
            Core.Model.Color color = BitmapConverter.ParseColor(colorText!);
            ApplyOperation(new DrawTextOperation(_textRenderer, text, x.Value, y.Value, color, size.Value));
        }
        catch (ArgumentException ex)
        {
            MessageBox.Show(ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }

    private void OnPixel(object? sender, EventArgs e)
    {
        Photo? photo = CurrentPhoto();
        if (photo is null)
        {
            ApplyOperationStub();
            return;
        }

        int? x = InputDialog.AskInt("Пиксель", $"X (0…{photo.Width - 1}):", 0, photo.Width - 1, 0);
        if (x is null) return;
        int? y = InputDialog.AskInt("Пиксель", $"Y (0…{photo.Height - 1}):", 0, photo.Height - 1, 0);
        if (y is null) return;
        string? colorText = InputDialog.AskText("Пиксель", "Цвет #RRGGBB:", "#FF0000");
        if (colorText is null) return;

        try
        {
            Core.Model.Color color = BitmapConverter.ParseColor(colorText);
            ApplyOperation(new SetPixelOperation(x.Value, y.Value, color));
        }
        catch (ArgumentException ex)
        {
            MessageBox.Show(ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }

    private void ApplyOperationStub()
        => MessageBox.Show("Сначала выберите фото в списке слева.", "Нет выбранного фото",
            MessageBoxButtons.OK, MessageBoxIcon.Information);

    // ---------- Переименование и удаление ----------

    private void OnRename(object? sender, EventArgs e)
    {
        IImage? image = CurrentImage();
        if (image is null)
        {
            ShowInfo("Сначала выберите изображение в списке слева.");
            return;
        }

        string oldName = image.Name;
        string? newName = InputDialog.AskText("Переименовать", $"Новое имя для «{oldName}»:", oldName);
        if (newName is null)
            return;

        TryRun(() =>
        {
            _workspace.Rename(oldName, newName);
            // История undo/redo хранится по имени — переносим её на новое имя
            if (_editors.Remove(oldName, out ImageEditor? editor))
                _editors[newName] = editor;
            RefreshImages(newName);
            _status.Text = $"Переименовано: «{oldName}» → «{newName}».";
        });
    }

    private void OnDelete(object? sender, EventArgs e)
    {
        IImage? image = CurrentImage();
        if (image is null)
        {
            ShowInfo("Сначала выберите изображение в списке слева.");
            return;
        }

        DialogResult answer = MessageBox.Show(
            $"Убрать «{image.Name}» из проекта? Файл на диске не удаляется.",
            "Удаление", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
        if (answer != DialogResult.Yes)
            return;

        string name = image.Name;
        TryRun(() =>
        {
            _workspace.Remove(name);   // нельзя, если изображение лежит в коллаже: Workspace бросит исключение
            _editors.Remove(name);
            RefreshImages();
            _status.Text = $"«{name}» удалено из проекта.";
        });
    }

    // ---------- Коллажи ----------

    private void OnNewCollage(object? sender, EventArgs e)
    {
        string? name = InputDialog.AskText("Новый коллаж", "Имя коллажа:", UniqueName("collage"));
        if (name is null) return;
        int? width = InputDialog.AskInt("Новый коллаж", "Ширина холста в пикселях:", 1, 10000, 1200);
        if (width is null) return;
        int? height = InputDialog.AskInt("Новый коллаж", "Высота холста в пикселях:", 1, 10000, 800);
        if (height is null) return;
        int? count = InputDialog.AskInt("Новый коллаж", "Сколько фото будет в коллаже:", 1, 20, 4);
        if (count is null) return;

        ICollageLayout? layout = AskLayout("Новый коллаж", count.Value, null);
        if (layout is null) return;

        TryRun(() =>
        {
            var collage = new Collage(name, width.Value, height.Value, layout);
            _workspace.Add(collage);
            RefreshImages(collage.Name);
            _status.Text = $"Создан коллаж «{collage.Name}». Добавьте фото кнопкой «Добавить в коллаж…».";
        });
    }

    private void OnAddToCollage(object? sender, EventArgs e)
    {
        Collage? collage = CurrentCollage();
        if (collage is null) return;

        if (collage.FreeSlots == 0)
        {
            ShowInfo($"В коллаже «{collage.Name}» все {collage.Layout.SlotCount} мест заняты. " +
                     "Уберите что-нибудь или смените макет на больший.");
            return;
        }

        // Сам коллаж в себя положить нельзя — его в списке и не показываем
        List<IImage> candidates = _workspace.Images.Where(image => image != collage).ToList();
        if (candidates.Count == 0)
        {
            ShowInfo("Добавлять нечего: сначала откройте фото кнопкой «Открыть…».");
            return;
        }

        int? choice = InputDialog.AskChoice("Добавить в коллаж",
            $"Что положить в слот {collage.Items.Count + 1} из {collage.Layout.SlotCount}:",
            candidates.Select(Describe).ToList());
        if (choice is null) return;

        IImage chosen = candidates[choice.Value];
        TryRun(() =>
        {
            collage.Add(chosen);   // проверка циклов (коллаж в самом себе) — внутри Collage.Add
            UpdateState();
        });
    }

    private void OnRemoveFromCollage(object? sender, EventArgs e)
    {
        Collage? collage = CurrentCollage();
        if (collage is null) return;

        if (collage.Items.Count == 0)
        {
            ShowInfo($"Коллаж «{collage.Name}» пуст.");
            return;
        }

        var slots = collage.Items.Select((image, i) => $"слот {i + 1}: {image.Name}").ToList();
        int? choice = InputDialog.AskChoice("Убрать из коллажа", "Какой слот освободить (следующие сдвинутся):", slots);
        if (choice is null) return;

        TryRun(() =>
        {
            collage.RemoveAt(choice.Value);
            UpdateState();
        });
    }

    private void OnChangeLayout(object? sender, EventArgs e)
    {
        Collage? collage = CurrentCollage();
        if (collage is null) return;

        int min = Math.Max(1, collage.Items.Count);
        int? count = InputDialog.AskInt("Сменить макет",
            $"Сколько мест нужно (не меньше {min} — столько уже занято):", min, 20,
            Math.Max(min, collage.Layout.SlotCount));
        if (count is null) return;

        ICollageLayout? layout = AskLayout("Сменить макет", count.Value, collage.Layout.Id);
        if (layout is null) return;

        TryRun(() =>
        {
            collage.ChangeLayout(layout);
            UpdateState();
        });
    }

    private void OnFlatten(object? sender, EventArgs e)
    {
        Collage? collage = CurrentCollage();
        if (collage is null) return;

        string? name = InputDialog.AskText("Склеить в фото", "Имя нового фото:", UniqueName(collage.Name + "_photo"));
        if (name is null) return;

        TryRun(() =>
        {
            Photo photo = Photo.Flatten(collage, name);
            _workspace.Add(photo);
            RefreshImages(photo.Name);
            _status.Text = $"Создано фото «{photo.Name}» из коллажа «{collage.Name}» — теперь его можно редактировать.";
        });
    }

    /// <summary>Выбранный коллаж; если выбран не коллаж — подсказка и null.</summary>
    private Collage? CurrentCollage()
    {
        if (CurrentImage() is Collage collage)
            return collage;

        ShowInfo("Сначала выберите коллаж в списке слева или создайте его кнопкой «Новый коллаж…».");
        return null;
    }

    /// <summary>Предлагает выбрать один из макетов для <paramref name="count"/> фото.</summary>
    private static ICollageLayout? AskLayout(string title, int count, string? currentId)
    {
        IReadOnlyList<ICollageLayout> layouts = LayoutCatalog.ForCount(count);
        int initial = Math.Max(0, layouts.ToList().FindIndex(layout => layout.Id == currentId));

        int? choice = InputDialog.AskChoice(title, $"Макет для {count} фото:",
            layouts.Select(DescribeLayout).ToList(), initial);
        return choice is null ? null : layouts[choice.Value];
    }

    private static string DescribeLayout(ICollageLayout layout) => layout switch
    {
        RowLayout => $"{layout.Id} — все в один ряд",
        FeaturedLayout => $"{layout.Id} — одно большое слева, остальные справа",
        GridLayout => $"{layout.Id} — сетка",
        _ => layout.Id,
    };

    private static string Describe(IImage image) => image is Collage
        ? $"{image.Name} (коллаж {image.Width}×{image.Height})"
        : $"{image.Name} ({image.Width}×{image.Height})";

    /// <summary>Свободное имя вида prefix, prefix2, prefix3…</summary>
    private string UniqueName(string prefix)
    {
        string name = prefix;
        for (int i = 2; _workspace.Find(name) is not null; i++)
            name = $"{prefix}{i}";
        return name;
    }

    /// <summary>Выполняет действие; ожидаемые ошибки модели показывает окном, а не роняет программу.</summary>
    private void TryRun(Action action)
    {
        try
        {
            action();
        }
        catch (Exception ex) when (ex is ArgumentException or InvalidOperationException or KeyNotFoundException)
        {
            MessageBox.Show(CleanMessage(ex), "Не получилось", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }

    // .NET дописывает к ArgumentException « (Parameter 'имя')» — пользователю это не нужно
    private static string CleanMessage(Exception ex) =>
        ex is ArgumentException { ParamName: not null } argument
            ? ex.Message.Replace($" (Parameter '{argument.ParamName}')", "")
            : ex.Message;

    private static void ShowInfo(string text)
        => MessageBox.Show(text, "Фоторедактор", MessageBoxButtons.OK, MessageBoxIcon.Information);

    // ---------- Файловые операции ----------

    private void OnOpen(object? sender, EventArgs e)
    {
        using var dialog = new OpenFileDialog
        {
            Filter = "Изображения|*.png;*.jpg;*.jpeg;*.bmp;*.gif;*.webp",
            Title = "Открыть изображение",
        };
        if (dialog.ShowDialog() != DialogResult.OK)
            return;

        try
        {
            PixelBuffer pixels = _codec.Load(dialog.FileName);
            var photo = new Photo(Path.GetFileNameWithoutExtension(dialog.FileName), pixels);
            _workspace.Add(photo);
            RefreshImages();
            _images.SelectedItem = photo.Name;
            _status.Text = $"Открыто фото «{photo.Name}» ({photo.Width}×{photo.Height}).";
        }
        catch (Exception ex) when (ex is ArgumentException or IOException or InvalidDataException or NotSupportedException)
        {
            MessageBox.Show(ex.Message, "Не удалось открыть файл", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
        UpdateState();
    }

    private void OnExport(object? sender, EventArgs e)
    {
        // Экспортировать можно и фото, и коллаж: оба умеют Render()
        IImage? photo = CurrentImage();
        if (photo is null)
        {
            ShowInfo("Сначала выберите изображение в списке слева.");
            return;
        }

        using var dialog = new SaveFileDialog
        {
            Filter = "PNG|*.png|JPEG|*.jpg|BMP|*.bmp|GIF|*.gif|WebP|*.webp",
            FileName = photo.Name + ".png",
            Title = "Экспорт изображения",
        };
        if (dialog.ShowDialog() != DialogResult.OK)
            return;

        try
        {
            _codec.Save(photo.Render(), dialog.FileName);
            _status.Text = $"Экспортировано в «{dialog.FileName}».";
        }
        catch (Exception ex) when (ex is ArgumentException or IOException or NotSupportedException or UnauthorizedAccessException)
        {
            MessageBox.Show(ex.Message, "Не удалось экспортировать", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }

    private void OnSaveProject(object? sender, EventArgs e)
    {
        try
        {
            _repository.Save(_workspace, _projectFolder);
            _status.Text = $"Проект сохранён в «{_projectFolder}».";
        }
        catch (Exception ex) when (ex is IOException or NotSupportedException or UnauthorizedAccessException)
        {
            MessageBox.Show(ex.Message, "Не удалось сохранить проект", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }

    private Workspace LoadLastProject()
    {
        try
        {
            Workspace loaded = _repository.Load(_projectFolder);
            _status.Text = $"Загружен проект из «{_projectFolder}».";
            return loaded;
        }
        catch (DirectoryNotFoundException)
        {
            return new Workspace(); // первый запуск
        }
        catch (InvalidDataException)
        {
            return new Workspace(); // проект повреждён — начинаем с чистого листа
        }
    }
}
