using PhotoEditor.Core.Model;

namespace PhotoEditor.Tests.Model;

public class ColorTests
{
    [Fact]
    public void Colors_with_same_channels_are_equal()
    {
        var first = new Color(10, 20, 30);
        var second = new Color(10, 20, 30);

        Assert.Equal(first, second);
        Assert.True(first == second);
    }

    [Fact]
    public void Colors_with_different_channels_are_not_equal()
    {
        Assert.NotEqual(new Color(10, 20, 30), new Color(10, 20, 31));
    }

    [Fact]
    public void Alpha_is_opaque_by_default()
    {
        var red = new Color(255, 0, 0);

        Assert.Equal(255, red.A);
    }

    [Fact]
    public void With_creates_changed_copy_and_keeps_original()
    {
        var original = new Color(255, 128, 0);

        var withoutRed = original with { R = 0 };

        Assert.Equal(new Color(0, 128, 0), withoutRed);
        Assert.Equal(255, original.R);
    }
}
