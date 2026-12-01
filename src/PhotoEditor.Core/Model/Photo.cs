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
    /// <summary>Создаёт фото из готовых пикселей.</summary>
    /// <param name="name">Имя фото, не пустое.</param>
    /// <param name="pixels">Пиксели. Фото сохраняет их копию.</param>
    /// <exception cref="ArgumentException">Имя пустое.</exception>
    /// <exception cref="ArgumentNullException"><paramref name="pixels"/> равен null.</exception>
    public Photo(string name, PixelBuffer pixels)
    {
        throw new NotImplementedException();
    }

    /// <inheritdoc/>
    public string Name
    {
        get => throw new NotImplementedException();
        set => throw new NotImplementedException();
    }

    /// <inheritdoc/>
    public int Width => throw new NotImplementedException();

    /// <inheritdoc/>
    public int Height => throw new NotImplementedException();

    /// <inheritdoc/>
    public PixelBuffer Render() => throw new NotImplementedException();

    /// <summary>
    /// Заменяет пиксели фото. Этим методом пользуется <c>PhotoEditor</c> после каждой операции.
    /// </summary>
    /// <param name="pixels">Новые пиксели. Фото сохраняет их копию.</param>
    /// <exception cref="ArgumentNullException"><paramref name="pixels"/> равен null.</exception>
    public void ReplacePixels(PixelBuffer pixels) => throw new NotImplementedException();

    /// <summary>
    /// «Склеивает» любое изображение, например коллаж, в новое обычное фото.
    /// </summary>
    /// <param name="image">Что отрисовать.</param>
    /// <param name="name">Имя нового фото.</param>
    /// <returns>Новое фото, не связанное с исходным изображением.</returns>
    public static Photo Flatten(IImage image, string name) => throw new NotImplementedException();
}
