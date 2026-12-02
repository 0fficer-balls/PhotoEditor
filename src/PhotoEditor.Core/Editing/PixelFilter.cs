using PhotoEditor.Core.Model;

namespace PhotoEditor.Core.Editing;

/// <summary>
/// Фильтр, который меняет каждый пиксель независимо от соседей.
/// </summary>
/// <remarks>
/// Паттерн «Шаблонный метод»: <see cref="Apply"/> обходит все пиксели,
/// а наследник определяет только <see cref="Transform"/>.
/// </remarks>
public abstract class PixelFilter : IImageOperation
{
    /// <inheritdoc/>
    public abstract string Name { get; }

    /// <inheritdoc/>
    public PixelBuffer Apply(PixelBuffer source)
    {
        ArgumentNullException.ThrowIfNull(source);

        var result = new PixelBuffer(source.Width, source.Height);
        for (int y = 0; y < source.Height; y++)
            for (int x = 0; x < source.Width; x++)
                result.SetPixel(x, y, Transform(source.GetPixel(x, y)));
        return result;
    }

    /// <summary>Вычисляет новый цвет одного пикселя.</summary>
    /// <param name="color">Исходный цвет.</param>
    /// <returns>Цвет после фильтра.</returns>
    protected abstract Color Transform(Color color);
}