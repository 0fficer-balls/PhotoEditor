using PhotoEditor.Core.Model;

namespace PhotoEditor.Tests.Model;


public class PhotoTests
{
    private static readonly Color Red = new Color(255, 0, 0);
    private static readonly Color Blue = new Color(0, 0, 255);

    private static PixelBuffer Filled(int width, int height,  Color color)
    {
        var buffer = new PixelBuffer(width, height);
        for (int x = 0; x<width; x++)
            for (int y = 0; y<height; y++)
                buffer.SetPixel(x, y, color);
        return buffer;
    }

    [Fact]
    public void Size_come_from_pixels()
    {
        var photo = new Photo("cat", Filled(3, 2, Red));

        Assert.Equal(3, photo.Width);
        Assert.Equal(2, photo.Height);
    }

    [Theory]
    [InlineData("")]
    [InlineData("  ")]
    public void Bad_construct_name(string name)
    {
        Assert.Throws<ArgumentException> (()=> new Photo(name, Filled(2, 2, Red)));
    }

    [Fact]
    public void No_construct_name()
    {
        Assert.Throws<ArgumentNullException>(() => new Photo(null!, Filled(2, 2, Red)));
    }

    [Fact]
    public void Nullpixels_construct()
    {
        string name = "cat";
        Assert.Throws<ArgumentNullException>(() => new Photo(name, null!));
    }

    [Fact]
    public void Void_setter_name()
    {
        string name = "cat";
        var photo = new Photo(name, Filled(2, 2, Red));
        Assert.Throws<ArgumentException>(() => photo.Name = "  ");
        Assert.Equal(name, photo.Name);
    }

    [Fact]
    public void Copy_entrance()
    {
        string name = "bob";
        var buffer = Filled(2, 2, Red);
        var photo = new Photo(name, buffer);
        buffer.SetPixel(0, 0, Blue);
        Assert.Equal(Red, photo.Render().GetPixel(0, 0));
    }

    [Fact]
    public void Copy_exit()
    {
        string name = "bob";
        var photo = new Photo(name, Filled(2, 2, Red));
        var buffer = photo.Render();
        buffer.SetPixel(0, 0, Blue);
        Assert.Equal(Red, photo.Render().GetPixel(0, 0));
    }

    [Fact]
    public void Replace_new_width_height()
    {
        string name = "bob";
        var photo = new Photo(name, Filled(2, 4, Red));
        photo.ReplacePixels(new PixelBuffer(1, 3));
        Assert.Equal(1, photo.Width);
        Assert.Equal(3, photo.Height);
    }

    [Fact]
    public void Replace_construct()
    {
        string name = "bob";
        var photo = new Photo(name, Filled(3, 6, Red));
        PixelBuffer newpixels = Filled(3, 6,  Blue);
        photo.ReplacePixels(newpixels);
        newpixels.SetPixel(0, 0, Red);
        Assert.Equal(Blue, photo.Render().GetPixel(0, 0));
    }

    [Fact]
    public void Flatten_test()
    {
        string name = "bob";
        var cat = new Photo(name, Filled(6, 7, Red));
        var cat2 = Photo.Flatten(cat, "cat2");
        Assert.Equal(6, cat2.Width);
        Assert.Equal(7, cat2.Height);
        for (int x = 0; x < 6; x++)
            for (int y = 0; y < 7; y++)
                Assert.Equal(Red, cat2.Render().GetPixel(x, y));
        Assert.NotSame(cat, cat2);
    }
}