using PhotoEditor.Core.Editing;
using PhotoEditor.Core.Model;

namespace PhotoEditor.Tests.Editing;

public class CropOperationTests
{
    // Буфер 4×3, где цвет пикселя «помнит» свои координаты: R = x, G = y.
    private static PixelBuffer Make4x3()
    {
        var buffer = new PixelBuffer(4, 3);
        for (int y = 0; y < 3; y++)
            for (int x = 0; x < 4; x++)
                buffer.SetPixel(x, y, new Color((byte)x, (byte)y, 0));
        return buffer;
    }

    [Fact]
    public void Crop_gives_required_size()
    {
        var result = new CropOperation(new Rect(1, 1, 2, 2)).Apply(Make4x3());

        Assert.Equal(2, result.Width);
        Assert.Equal(2, result.Height);
    }

    [Fact]
    public void Crop_takes_pixels_from_the_area()
    {
        var result = new CropOperation(new Rect(1, 1, 2, 2)).Apply(Make4x3());

        Assert.Equal(new Color(1, 1, 0), result.GetPixel(0, 0));
        Assert.Equal(new Color(2, 2, 0), result.GetPixel(1, 1));
    }

    [Fact]
    public void Area_outside_image_throws()
    {
        var crop = new CropOperation(new Rect(3, 0, 2, 2));

        Assert.Throws<ArgumentException>(() => crop.Apply(Make4x3()));
    }

    [Fact]
    public void Zero_size_area_throws()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => new CropOperation(new Rect(0, 0, 0, 5)));
    }

    [Fact]
    public void Name_shows_size()
    {
        Assert.Equal("Обрезка 2×2", new CropOperation(new Rect(1, 1, 2, 2)).Name);
    }
}