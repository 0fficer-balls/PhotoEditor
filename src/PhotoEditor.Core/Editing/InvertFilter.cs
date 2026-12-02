using PhotoEditor.Core.Model;

namespace PhotoEditor.Core.Editing;

/// <summary>
/// Негатив: каждый канал цвета становится 255 минус его значение. Прозрачность не меняется.
/// </summary>
public sealed class InvertFilter : PixelFilter
{
    /// <inheritdoc/>
    public override string Name => "Инверсия";

    /// <inheritdoc/>
    protected override Color Transform(Color color) =>
        new Color((byte)(255 - color.R), (byte)(255 - color.G), (byte)(255 - color.B), color.A);
}