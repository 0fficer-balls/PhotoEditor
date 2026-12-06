using PhotoEditor.Core.Editing;
using PhotoEditor.Core.Model;

namespace PhotoEditor.Tests.Editing;

public class RotateOperationTests
{
    // Буфер 3×2, цвет помнит координаты: R = x + 10, G = y + 10.
    private static PixelBuffer Make3x2()
    {
        var buffer = new PixelBuffer(3, 2);
        for (int y = 0; y < 2; y++)
            for (int x = 0; x < 3; x++)
                buffer.SetPixel(x, y, new Color((byte)(x + 10), (byte)(y + 10), 0));
        return buffer;
    }

    private static readonly Color TopLeft = new(10, 10, 0);

    [Fact]
    public void Rotate_90_swaps_width_and_height()
    {
        var result = new RotateOperation(RotationAngle.Deg90).Apply(Make3x2());

        Assert.Equal(2, result.Width);
        Assert.Equal(3, result.Height);
    }

    [Fact]
    public void Rotate_90_moves_top_left_to_top_right()
    {
        var result = new RotateOperation(RotationAngle.Deg90).Apply(Make3x2());

        Assert.Equal(TopLeft, result.GetPixel(1, 0));
    }

    [Fact]
    public void Rotate_180_moves_top_left_to_bottom_right()
    {
        var result = new RotateOperation(RotationAngle.Deg180).Apply(Make3x2());

        Assert.Equal(3, result.Width);
        Assert.Equal(TopLeft, result.GetPixel(2, 1));
    }

    [Fact]
    public void Rotate_270_moves_top_left_to_bottom_left()
    {
        var result = new RotateOperation(RotationAngle.Deg270).Apply(Make3x2());

        Assert.Equal(TopLeft, result.GetPixel(0, 2));
    }

    [Fact]
    public void Four_rotations_by_90_return_original()
    {
        var source = Make3x2();
        var rotate = new RotateOperation(RotationAngle.Deg90);

        var result = rotate.Apply(rotate.Apply(rotate.Apply(rotate.Apply(source))));

        Assert.Equal(source.Width, result.Width);
        Assert.Equal(source.Height, result.Height);
        for (int y = 0; y < source.Height; y++)
            for (int x = 0; x < source.Width; x++)
                Assert.Equal(source.GetPixel(x, y), result.GetPixel(x, y));
    }

    [Fact]
    public void Wrong_angle_throws()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => new RotateOperation((RotationAngle)45));
    }

    [Fact]
    public void Name_shows_degrees()
    {
        Assert.Equal("Поворот 90°", new RotateOperation(RotationAngle.Deg90).Name);
    }
}