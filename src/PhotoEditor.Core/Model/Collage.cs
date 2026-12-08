namespace PhotoEditor.Core.Model;

/// <summary>
/// Коллаж: несколько изображений, разложенных по слотам макета на холсте заданного размера.
/// </summary>
public sealed class Collage : IImage
{
    private readonly List<IImage> _items = new List<IImage>();
    private string _name;
    private ICollageLayout _layout;

    /// <summary>Создаёт пустой коллаж с белым фоном.</summary>
    /// <param name="name">Имя коллажа, не пустое.</param>
    /// <param name="width">Ширина холста в пикселях, больше нуля.</param>
    /// <param name="height">Высота холста в пикселях, больше нуля.</param>
    /// <param name="layout">Макет, по которому раскладываются изображения.</param>
    /// <exception cref="ArgumentException">Имя пустое.</exception>
    /// <exception cref="ArgumentOutOfRangeException">Ширина или высота меньше либо равна нулю.</exception>
    /// <exception cref="ArgumentNullException"><paramref name="layout"/> равен null.</exception>
    public Collage(string name, int width, int height, ICollageLayout layout)
    {
        CheckName(name);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(width);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(height);
        ArgumentNullException.ThrowIfNull(layout);

        _name = name;
        Width = width;
        Height = height;
        _layout = layout;
    }

    /// <inheritdoc/>
    public string Name
    {
        get => _name;
        set
        {
            CheckName(value);
            _name = value;
        }
    }

    /// <inheritdoc/>
    public int Width { get; }

    /// <inheritdoc/>
    public int Height { get; }

    /// <summary>Текущий макет. Меняется только через <see cref="ChangeLayout"/>.</summary>
    public ICollageLayout Layout => _layout;

    /// <summary>Цвет пустых слотов и промежутков. По умолчанию непрозрачный белый.</summary>
    public Color Background { get; set; } = new Color(255, 255, 255);

    /// <summary>
    /// Изображения по порядку слотов: первое попадает в слот 0, второе — в слот 1 и так далее.
    /// Только для чтения: менять набор можно через <see cref="Add"/> и <see cref="RemoveAt"/>.
    /// </summary>
    public IReadOnlyList<IImage> Items => _items.AsReadOnly();

    /// <summary>Сколько слотов макета ещё свободно.</summary>
    public int FreeSlots => _layout.SlotCount - _items.Count;

    /// <summary>Кладёт изображение в следующий свободный слот.</summary>
    /// <param name="image">Фото или другой коллаж.</param>
    /// <exception cref="ArgumentNullException"><paramref name="image"/> равен null.</exception>
    /// <exception cref="ArgumentException">
    /// Получился бы цикл: это сам коллаж или коллаж, который уже содержит этот.
    /// </exception>
    /// <exception cref="InvalidOperationException">Все слоты макета заняты.</exception>
    public void Add(IImage image)
    {
        ArgumentNullException.ThrowIfNull(image);

        if (image == this || (image is Collage inner && inner.Contains(this)))
            throw new ArgumentException(
                $"Нельзя добавить «{image.Name}» в коллаж «{Name}»: коллаж оказался бы внутри самого себя.",
                nameof(image));

        if (FreeSlots == 0)
            throw new InvalidOperationException(
                $"В коллаже «{Name}» нет свободных мест: макет {_layout.Id} рассчитан на {_layout.SlotCount}.");

        _items.Add(image);
    }

    /// <summary>Убирает изображение из слота; следующие сдвигаются на одно место вперёд.</summary>
    /// <param name="index">Номер слота, от 0 до <c>Items.Count</c> − 1.</param>
    /// <exception cref="ArgumentOutOfRangeException">Такого номера нет.</exception>
    public void RemoveAt(int index)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(index);
        ArgumentOutOfRangeException.ThrowIfGreaterThanOrEqual(index, _items.Count);

        _items.RemoveAt(index);
    }

    /// <summary>Меняет макет, сохраняя уже добавленные изображения.</summary>
    /// <param name="layout">Новый макет.</param>
    /// <exception cref="ArgumentNullException"><paramref name="layout"/> равен null.</exception>
    /// <exception cref="ArgumentException">В новом макете меньше мест, чем изображений в коллаже.</exception>
    public void ChangeLayout(ICollageLayout layout)
    {
        ArgumentNullException.ThrowIfNull(layout);

        if (layout.SlotCount < _items.Count)
            throw new ArgumentException(
                $"Макет {layout.Id} слишком мал: мест в нём {layout.SlotCount}, а изображений в коллаже уже {_items.Count}.",
                nameof(layout));

        _layout = layout;
    }

    /// <summary>
    /// Проверяет, есть ли изображение в коллаже — напрямую или внутри вложенных коллажей.
    /// </summary>
    /// <param name="image">Что искать. Сравнивается сам объект, а не имя.</param>
    /// <returns><see langword="true"/>, если изображение используется где-то внутри.</returns>
    public bool Contains(IImage image)
    {
        foreach (IImage item in _items)
        {
            if (item == image)
                return true;
            if (item is Collage inner && inner.Contains(image))
                return true;
        }
        return false;
    }

    /// <inheritdoc/>
    /// <remarks>
    /// Каждое изображение растягивается до размера своего слота (пропорции не сохраняются).
    /// Пиксели копируются как есть, без смешивания прозрачности с фоном. Если холст настолько
    /// мал, что слот получился нулевого размера, этот слот пропускается.
    /// </remarks>
    public PixelBuffer Render()
    {
        var canvas = new PixelBuffer(Width, Height);
        for (int x = 0; x < Width; x++)
            for (int y = 0; y < Height; y++)
                canvas.SetPixel(x, y, Background);

        IReadOnlyList<Rect> slots = _layout.GetSlots(Width, Height);
        for (int i = 0; i < _items.Count; i++)
        {
            Rect slot = slots[i];
            if (slot.Width == 0 || slot.Height == 0)
                continue;

            PixelBuffer picture = _items[i].Render().Resize(slot.Width, slot.Height);
            DrawAt(canvas, picture, slot.X, slot.Y);
        }
        return canvas;
    }

    private static void DrawAt(PixelBuffer canvas, PixelBuffer picture, int left, int top)
    {
        for (int x = 0; x < picture.Width; x++)
            for (int y = 0; y < picture.Height; y++)
                canvas.SetPixel(left + x, top + y, picture.GetPixel(x, y));
    }

    private static void CheckName(string name)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
    }
}
