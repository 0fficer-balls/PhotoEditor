using PhotoEditor.Core.Editing;
using PhotoEditor.Core.Model;

namespace PhotoEditor.Tests.Editing;

public class InvertFilterTests
{
    private static PixelBuffer Make3x3()
    {
        var buffer = new PixelBuffer(3, 3);
        for (int y = 0; y < 3; y++)
            for (int x = 0; x < 3; x++)
                buffer.SetPixel(x, y, new Color((byte)(x * 50), (byte)(y * 80), 200));
        return buffer;
    }

    private static void AssertSamePixels(PixelBuffer expected, PixelBuffer actual)
    {
        Assert.Equal(expected.Width, actual.Width);
        Assert.Equal(expected.Height, actual.Height);
        for (int y = 0; y < expected.Height; y++)
            for (int x = 0; x < expected.Width; x++)
                Assert.Equal(expected.GetPixel(x, y), actual.GetPixel(x, y));
    }

    [Fact]
    public void Apply_does_not_change_source()
    {
        var source = Make3x3();
        var copy = source.Clone();

        new InvertFilter().Apply(source);

        AssertSamePixels(copy, source);
    }

    [Fact]
    public void Double_invert_returns_original()
    {
        var source = Make3x3();
        var filter = new InvertFilter();

        AssertSamePixels(source, filter.Apply(filter.Apply(source)));
    }

    [Fact]
    public void Invert_changes_black_to_white()
    {
        var source = new PixelBuffer(1, 1);
        source.SetPixel(0, 0, new Color(0, 0, 0));

        var result = new InvertFilter().Apply(source);

        Assert.Equal(new Color(255, 255, 255), result.GetPixel(0, 0));
    }

    [Fact]
    public void Apply_null_throws()
    {
        Assert.Throws<ArgumentNullException>(() => new InvertFilter().Apply(null!));
    }
}