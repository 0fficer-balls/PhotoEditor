using PhotoEditor.Core.Model;

namespace PhotoEditor.Core.Editing;

/// <summary>Обрезка: оставляет только прямоугольную область изображения.</summary>
public sealed class CropOperation : IImageOperation
{
    private readonly Rect _area;

    /// <summary>Создаёт обрезку по заданной области.</summary>
    /// <param name="area">Какую часть изображения оставить.</param>
    /// <exception cref="ArgumentOutOfRangeException">Ширина или высота области меньше либо равна нулю.</exception>
    public CropOperation(Rect area)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(area.Width, nameof(area));
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(area.Height, nameof(area));
        _area = area;
    }

    /// <inheritdoc/>
    public string Name => $"Обрезка {_area.Width}×{_area.Height}";

    /// <inheritdoc/>
    public PixelBuffer Apply(PixelBuffer source)
    {
        ArgumentNullException.ThrowIfNull(source);

        bool fits = _area.X >= 0 && _area.Y >= 0
            && _area.X + _area.Width <= source.Width
            && _area.Y + _area.Height <= source.Height;
        if (!fits)
            throw new ArgumentException(
                $"Область обрезки выходит за границы изображения {source.Width}×{source.Height}.", nameof(source));

        var result = new PixelBuffer(_area.Width, _area.Height);
        for (int y = 0; y < _area.Height; y++)
            for (int x = 0; x < _area.Width; x++)
                result.SetPixel(x, y, source.GetPixel(_area.X + x, _area.Y + y));
        return result;
    }
}