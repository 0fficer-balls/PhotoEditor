using PhotoEditor.Core.Model;

namespace PhotoEditor.Core.Editing;

/// <summary>Поворот изображения на 90, 180 или 270 градусов по часовой стрелке.</summary>
public sealed class RotateOperation : IImageOperation
{
    private readonly RotationAngle _angle;

    /// <summary>Создаёт поворот на заданный угол.</summary>
    /// <param name="angle">Угол поворота.</param>
    /// <exception cref="ArgumentOutOfRangeException">Угол не 90, 180 или 270.</exception>
    public RotateOperation(RotationAngle angle)
    {
        if (!Enum.IsDefined(angle))
            throw new ArgumentOutOfRangeException(nameof(angle), "Поворот возможен только на 90, 180 или 270 градусов.");
        _angle = angle;
    }

    /// <inheritdoc/>
    public string Name => $"Поворот {(int)_angle}°";

    /// <inheritdoc/>
    public PixelBuffer Apply(PixelBuffer source)
    {
        ArgumentNullException.ThrowIfNull(source);

        int w = source.Width, h = source.Height;
        bool swapSides = _angle != RotationAngle.Deg180;
        var result = swapSides ? new PixelBuffer(h, w) : new PixelBuffer(w, h);

        for (int y = 0; y < h; y++)
            for (int x = 0; x < w; x++)
            {
                var color = source.GetPixel(x, y);
                switch (_angle)
                {
                    case RotationAngle.Deg90:
                        result.SetPixel(h - 1 - y, x, color);
                        break;
                    case RotationAngle.Deg180:
                        result.SetPixel(w - 1 - x, h - 1 - y, color);
                        break;
                    default:
                        result.SetPixel(y, w - 1 - x, color);
                        break;
                }
            }
        return result;
    }
}