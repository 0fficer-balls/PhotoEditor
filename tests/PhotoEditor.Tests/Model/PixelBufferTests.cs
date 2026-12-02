using PhotoEditor.Core.Model;

namespace PhotoEditor.Tests.Model;

public class PixelBufferTests
{
    [Fact]
    public void New_buffer_has_required_size()
    {
        var buffer = new PixelBuffer(3, 2);

        Assert.Equal(3, buffer.Width);
        Assert.Equal(2, buffer.Height);
    }

    [Fact]
    public void New_buffer_is_transparent()
    {
        var buffer = new PixelBuffer(2, 2);

        Assert.Equal(new Color(0, 0, 0, 0), buffer.GetPixel(1, 1));
    }

    [Theory]
    [InlineData(-1, 0)]
    [InlineData(0, -1)]
    [InlineData(3, 0)]
    [InlineData(0, 2)]
    public void Bad_size_of_PixelBuffer(int width, int height)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => new PixelBuffer(width, height));
    }

    [Fact]
    public void SetPixel_Equal_GetPixel()
    {
        var buffer = new PixelBuffer(4, 5);
        var color = new Color(2, 3, 4, 5);
        buffer.SetPixel(2, 2, color);

        Assert.Equal(color, buffer.GetPixel(2, 2));
    }

    [Theory]
    [InlineData(-1, 0)]
    [InlineData(0, -1)]
    [InlineData(3, 0)]
    [InlineData(0, 2)]
    public void Get_pixel_outside_throws(int x, int y)
    {
        var buffer = new PixelBuffer(3, 2);

        Assert.Throws<ArgumentOutOfRangeException>(()  => buffer.GetPixel(x, y));
    }

    [Theory]
    [InlineData(-1, 0)]
    [InlineData(0, -1)]
    [InlineData(3, 0)]
    [InlineData(0, 2)]
    public void Set_pixel_outside_throws(int x, int y)
    {
        var buffer = new PixelBuffer(3, 2);

        Assert.Throws<ArgumentOutOfRangeException>(() => buffer.SetPixel(x, y, new Color(0, 0, 0, 0)));
    }

    [Fact]
    public void Clone_is_independent()
    {
        var buffer = new PixelBuffer(2, 2);

        Color red = new Color(255, 0, 0);
        Color blue = new Color(0, 0, 255);

        buffer.SetPixel(0, 0, red);

        var copy = buffer.Clone();
        copy.SetPixel(0, 0, blue);

        Assert.Equal(red, buffer.GetPixel(0, 0));  
    }

    [Fact]
    public void Resize_check_size_dont_change_original()
    {
        var buffer = new PixelBuffer(2, 2);

        var resized = buffer.Resize(1, 1);

        Assert.Equal(1, resized.Width);
        Assert.Equal(1, resized.Height);

        Assert.Equal(2, buffer.Width);
        Assert.Equal(2, buffer.Height);
    }

    [Fact]
    public void Resize_wider_repeats_pixels()
    {
        var red = new Color(255, 0, 0);
        var blue = new Color(0, 0, 255);
        var buffer = new PixelBuffer(2, 1);
        buffer.SetPixel(0, 0, red);
        buffer.SetPixel(1, 0, blue);

        var result = buffer.Resize(4, 1);

        Assert.Equal(red, result.GetPixel(0, 0));
        Assert.Equal(red, result.GetPixel(1, 0));
        Assert.Equal(blue, result.GetPixel(2, 0));
        Assert.Equal(blue, result.GetPixel(3, 0));
    }

    [Fact]
    public void Resize_compress()
    {
        var red = new Color(255, 0, 0);
        var blue = new Color(0, 0, 255);
        var green = new Color(0, 128, 0);
        var yellow = new Color(255, 255, 0);

        var buffer = new PixelBuffer(4, 1);

        buffer.SetPixel(0,0, red);
        buffer.SetPixel(1, 0, blue);
        buffer.SetPixel(2, 0, green);
        buffer.SetPixel(3, 0, yellow);

        var result = buffer.Resize(2, 1);

        Assert.Equal(red, result.GetPixel(0, 0));
        Assert.Equal(green, result.GetPixel(1, 0));
    }
}