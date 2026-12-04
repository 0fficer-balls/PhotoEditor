using PhotoEditor.Core.Model;

namespace PhotoEditor.Core.Editing;

/// <summary>Чёрно-белый фильтр.</summary>
public sealed class GrayscaleFilter : PixelFilter
{
    /// <inheritdoc/>
    public override string Name => "Чёрно-белый";

    /// <inheritdoc/>
    protected override Color Transform(Color color)
    {
        byte gray = (byte)Math.Round(0.299 * color.R + 0.587 * color.G + 0.114 * color.B);
        return new Color(gray, gray, gray, color.A);
    }
}