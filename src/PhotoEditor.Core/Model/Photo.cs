namespace PhotoEditor.Core.Model;

/// <summary>
/// Обычная фотография: имя и пиксели.
/// </summary>
/// <remarks>
/// Фото никогда не делит свой буфер с внешним кодом: на входе делает копию,
/// на выходе (<see cref="Render"/>) тоже отдаёт копию. Поэтому изменить пиксели
/// фото можно только через <see cref="ReplacePixels"/>.
/// </remarks>
public sealed class Photo : IImage
{
    private string _name;
    private PixelBuffer _pixels;

    /// <summary>Создаёт фото из готовых пикселей.</summary>
    /// <param name="name">Имя фото, не пустое.</param>
    /// <param name="pixels">Пиксели. Фото сохраняет их копию.</param>
    /// <exception cref="ArgumentException">Имя пустое.</exception>
    /// <exception cref="ArgumentNullException"><paramref name="pixels"/> равен null.</exception>
    public Photo(string name, PixelBuffer pixels)
    {
        ArgumentNullException.ThrowIfNull(pixels);         // null вместо буфера
        CheckName(name);

        _name = name;
        _pixels = pixels.Clone();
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
    public int Width => _pixels.Width;

    /// <inheritdoc/>
    public int Height => _pixels.Height;

    /// <inheritdoc/>
    public PixelBuffer Render() => _pixels.Clone();

    /// <summary>
    /// Заменяет пиксели фото. Этим методом пользуется <c>PhotoEditor</c> после каждой операции.
    /// </summary>
    /// <param name="pixels">Новые пиксели. Фото сохраняет их копию.</param>
    /// <exception cref="ArgumentNullException"><paramref name="pixels"/> равен null.</exception>
    public void ReplacePixels(PixelBuffer pixels)
    {
        ArgumentNullException.ThrowIfNull(pixels);

        _pixels = pixels.Clone();     //новый _pixels сохраняет копию
    }

    /// <summary>
    /// «Склеивает» любое изображение, например коллаж, в новое обычное фото.
    /// </summary>
    /// <param name="image">Что отрисовать.</param>
    /// <param name="name">Имя нового фото.</param>
    /// <returns>Новое фото, не связанное с исходным изображением.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="image"/> равен null.</exception>
    public static Photo Flatten(IImage image, string name)
    {
        ArgumentNullException.ThrowIfNull(image);
        return new Photo(name, image.Render());
    }

    private static void CheckName(string name)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);   // пустое имя или одни пробелы
    }
}
