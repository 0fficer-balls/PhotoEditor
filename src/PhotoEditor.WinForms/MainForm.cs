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

    private readonly ListBox _images = new() { Dock = DockStyle.Fill };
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

        var fileButtons = new FlowLayoutPanel { Dock = DockStyle.Fill, AutoSize = true, FlowDirection = FlowDirection.TopDown };
        fileButtons.Controls.Add(MakeButton("Открыть…", OnOpen));
        fileButtons.Controls.Add(MakeButton("Экспорт…", OnExport));
        fileButtons.Controls.Add(MakeButton("Сохранить проект", OnSaveProject));

        left.Controls.Add(_images, 0, 0);
        left.Controls.Add(fileButtons, 0, 1);

        // Правая колонка: панель операций, просмотр, история
        var right = new TableLayoutPanel { Dock = DockStyle.Fill, RowCount = 3 };
        right.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        right.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        right.RowStyles.Add(new RowStyle(SizeType.Absolute, 110));

        var toolbar = new FlowLayoutPanel { Dock = DockStyle.Fill, AutoSize = true };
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

    private Photo? CurrentPhoto()
    {
        if (_images.SelectedItem is not string name)
            return null;
        return _workspace.Find(name) as Photo;
    }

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

    private void RefreshImages()
    {
        _images.Items.Clear();
        foreach (IImage image in _workspace.Images)
            _images.Items.Add(image.Name);

        if (_images.Items.Count > 0 && _images.SelectedIndex < 0)
            _images.SelectedIndex = 0;
    }

    /// <summary>Перерисовать картинку, историю и кнопки под текущее состояние.</summary>
    private void UpdateState()
    {
        Photo? photo = CurrentPhoto();
        ImageEditor? editor = CurrentEditor();

        Bitmap? old = _picture.Image as Bitmap;
        _picture.Image = photo is null ? null : BitmapConverter.ToBitmap(photo.Render());
        old?.Dispose();

        _history.Items.Clear();
        if (editor is not null)
            foreach (string entry in editor.History)
                _history.Items.Add(entry);

        _undoButton.Enabled = editor is { CanUndo: true };
        _redoButton.Enabled = editor is { CanRedo: true };
        _status.Text = photo is null
            ? "Откройте изображение кнопкой «Открыть…» слева."
            : $"{photo.Name}: {photo.Width}×{photo.Height}";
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
        Photo? photo = CurrentPhoto();
        if (photo is null)
        {
            ApplyOperationStub();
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
