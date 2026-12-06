using PhotoEditor.Core.Model;

namespace PhotoEditor.Core.Editing;

/// <summary>Меняет цвет одного пикселя.</summary>
public sealed class SetPixelOperation : IImageOperation
{
    private readonly int _x;
    private readonly int _y;
    private readonly Color _color;

    /// <summary>Создаёт операцию замены цвета одного пикселя.</summary>
    /// <param name="x">Номер столбца.</param>
    /// <param name="y">Номер строки.</param>
    /// <param name="color">Новый цвет.</param>
    public SetPixelOperation(int x, int y, Color color)
    {
        _x = x;
        _y = y;
        _color = color;
    }

    /// <inheritdoc/>
    public string Name => $"Пиксель ({_x}, {_y})";

    /// <inheritdoc/>
    public PixelBuffer Apply(PixelBuffer source)
    {
        ArgumentNullException.ThrowIfNull(source);

        var result = source.Clone();
        result.SetPixel(_x, _y, _color);
        return result;
    }
}