using PhotoEditor.Core.Model;

namespace PhotoEditor.Core.Editing;

/// <summary>Сепия: тёплый коричневатый оттенок, как на старых фотографиях.</summary>
public sealed class SepiaFilter : PixelFilter
{
    /// <inheritdoc/>
    public override string Name => "Сепия";

    /// <inheritdoc/>
    protected override Color Transform(Color color)
    {
        double r = 0.393 * color.R + 0.769 * color.G + 0.189 * color.B;
        double g = 0.349 * color.R + 0.686 * color.G + 0.168 * color.B;
        double b = 0.272 * color.R + 0.534 * color.G + 0.131 * color.B;
        return new Color(ToByte(r), ToByte(g), ToByte(b), color.A);
    }

    private static byte ToByte(double value) => (byte)Math.Clamp(Math.Round(value), 0, 255);
}