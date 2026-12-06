using PhotoEditor.Core.Editing;
using PhotoEditor.Core.Model;

namespace PhotoEditor.Tests.Editing;

public class SetPixelOperationTests
{
    private static readonly Color Red = new(255, 0, 0);

    [Fact]
    public void Changes_the_pixel_in_result()
    {
        var result = new SetPixelOperation(1, 2, Red).Apply(new PixelBuffer(3, 3));

        Assert.Equal(Red, result.GetPixel(1, 2));
    }

    [Fact]
    public void Other_pixels_stay_the_same()
    {
        var result = new SetPixelOperation(1, 2, Red).Apply(new PixelBuffer(3, 3));

        Assert.Equal(new Color(0, 0, 0, 0), result.GetPixel(0, 0));
    }

    [Fact]
    public void Source_is_not_changed()
    {
        var source = new PixelBuffer(3, 3);

        new SetPixelOperation(1, 2, Red).Apply(source);

        Assert.Equal(new Color(0, 0, 0, 0), source.GetPixel(1, 2));
    }

    [Fact]
    public void Pixel_outside_throws()
    {
        var operation = new SetPixelOperation(5, 0, Red);

        Assert.Throws<ArgumentOutOfRangeException>(() => operation.Apply(new PixelBuffer(3, 3)));
    }
}