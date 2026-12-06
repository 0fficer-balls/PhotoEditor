using PhotoEditor.Core.Editing;
using PhotoEditor.Core.Model;

namespace PhotoEditor.Tests.Editing;

public class SepiaFilterTests
{
    private static Color ApplyTo(Color color)
    {
        var source = new PixelBuffer(1, 1);
        source.SetPixel(0, 0, color);
        return new SepiaFilter().Apply(source).GetPixel(0, 0);
    }

    [Fact]
    public void Gray_becomes_warm_brown()
    {
        Assert.Equal(new Color(135, 120, 94), ApplyTo(new Color(100, 100, 100)));
    }

    [Fact]
    public void White_is_clamped_not_overflowed()
    {
        Assert.Equal(new Color(255, 255, 239), ApplyTo(new Color(255, 255, 255)));
    }

    [Fact]
    public void Black_stays_black()
    {
        Assert.Equal(new Color(0, 0, 0), ApplyTo(new Color(0, 0, 0)));
    }

    [Fact]
    public void Transparency_is_kept()
    {
        Assert.Equal(50, ApplyTo(new Color(10, 20, 30, 50)).A);
    }
}