using PhotoEditor.Core.Editing;
using PhotoEditor.Core.Model;

namespace PhotoEditor.Tests.Editing;

public class GrayscaleFilterTests
{
    [Fact]
    public void Every_pixel_becomes_gray()
    {
        var source = new PixelBuffer(3, 3);
        for (int y = 0; y < 3; y++)
            for (int x = 0; x < 3; x++)
                source.SetPixel(x, y, new Color((byte)(x * 100), (byte)(y * 60), 30));

        var result = new GrayscaleFilter().Apply(source);

        for (int y = 0; y < 3; y++)
            for (int x = 0; x < 3; x++)
            {
                var c = result.GetPixel(x, y);
                Assert.Equal(c.R, c.G);
                Assert.Equal(c.G, c.B);
            }
    }

    [Fact]
    public void Pure_red_uses_red_weight()
    {
        var source = new PixelBuffer(1, 1);
        source.SetPixel(0, 0, new Color(255, 0, 0));

        var result = new GrayscaleFilter().Apply(source);

        Assert.Equal(new Color(76, 76, 76), result.GetPixel(0, 0));
    }

    [Fact]
    public void White_stays_white()
    {
        var source = new PixelBuffer(1, 1);
        source.SetPixel(0, 0, new Color(255, 255, 255));

        var result = new GrayscaleFilter().Apply(source);

        Assert.Equal(new Color(255, 255, 255), result.GetPixel(0, 0));
    }

    [Fact]
    public void Transparency_is_kept()
    {
        var source = new PixelBuffer(1, 1);
        source.SetPixel(0, 0, new Color(10, 20, 30, 100));

        var result = new GrayscaleFilter().Apply(source);

        Assert.Equal(100, result.GetPixel(0, 0).A);
    }
}