using PhotoEditor.Core.Editing;
using PhotoEditor.Core.Model;

namespace PhotoEditor.Tests.Editing;

public class BrightnessFilterTests
{
    private static Color ApplyTo(Color color, int delta)
    {
        var source = new PixelBuffer(1, 1);
        source.SetPixel(0, 0, color);
        return new BrightnessFilter(delta).Apply(source).GetPixel(0, 0);
    }

    [Fact]
    public void Positive_delta_makes_brighter()
    {
        Assert.Equal(new Color(130, 80, 230), ApplyTo(new Color(100, 50, 200), 30));
    }

    [Fact]
    public void Negative_delta_makes_darker()
    {
        Assert.Equal(new Color(70, 20, 170), ApplyTo(new Color(100, 50, 200), -30));
    }

    [Fact]
    public void Overflow_is_clamped_to_255()
    {
        Assert.Equal(new Color(255, 255, 255), ApplyTo(new Color(250, 250, 250), 20));
    }

    [Fact]
    public void Underflow_is_clamped_to_0()
    {
        Assert.Equal(new Color(0, 0, 0), ApplyTo(new Color(10, 10, 10), -50));
    }
}