using PhotoEditor.Core.Model;

namespace PhotoEditor.Tests.Model;

public class LayoutTests
{
    private static bool Overlaps(Rect a, Rect b)
    {
        return a.X < b.X + b.Width && b.X < a.X + a.Width && a.Y < b.Y + b.Height && b.Y < a.Y + a.Height;
    }
    [Fact]
    public void Test_row()
    {
        var layout = new RowLayout(3);

        var slots = layout.GetSlots(1000, 500);

        Assert.Equal(new Rect(0, 0, 333, 500), slots[0]);
        Assert.Equal(new Rect(333, 0, 333, 500), slots[1]);
        Assert.Equal(new Rect(666, 0, 334, 500), slots[2]);
    }

    [Fact]
    public void Test_grid()
    {
        var layout = new GridLayout(2, 3);

        var slots = layout.GetSlots(900, 600);

        Assert.Equal(new Rect(300, 300, 300, 300), slots[4]);
    }

    [Fact]
    public void Test_featured()
    {
        var layout = new FeaturedLayout(3);

        var slots = layout.GetSlots(900, 600);

        Assert.Equal(new Rect(0, 0, 600, 600), slots[0]);
        Assert.Equal(new Rect(600, 0, 300, 200), slots[1]);
        Assert.Equal(new Rect(600, 200, 300, 200), slots[2]);
        Assert.Equal(new Rect(600, 400, 300, 200), slots[3]);
    }

    [Fact]
    public void Test_id()
    {
        var Rowlayout = new RowLayout(3);
        var Gridlayout = new GridLayout(2, 3);
        var Featuredlayout = new FeaturedLayout(3);

        Assert.Equal("row:3", Rowlayout.Id);
        Assert.Equal("grid:2x3", Gridlayout.Id);
        Assert.Equal("featured:3", Featuredlayout.Id);
    }

    [Fact]
    public void Test_slotcount()
    {
        var Rowlayout = new RowLayout(3);
        var Gridlayout = new GridLayout(2, 3);
        var Featuredlayout = new FeaturedLayout(3);

        Assert.Equal(3, Rowlayout.SlotCount);
        Assert.Equal(6, Gridlayout.SlotCount);
        Assert.Equal(4, Featuredlayout.SlotCount);
    }

    [Theory]
    [InlineData(0, 1)]
    [InlineData(-1, 1)]
    [InlineData(1, 0)]
    [InlineData(1, -1)]
    public void GetSlots_bad_size_throws(int width, int height)
    {
        var Rowlayout = new RowLayout(3);
        var Gridlayout = new GridLayout(2, 3);
        var Featuredlayout = new FeaturedLayout(3);

        Assert.Throws<ArgumentOutOfRangeException>(() => Rowlayout.GetSlots(width, height));
        Assert.Throws<ArgumentOutOfRangeException>(() => Gridlayout.GetSlots(width, height));
        Assert.Throws<ArgumentOutOfRangeException>(() => Featuredlayout.GetSlots(width, height));
    }

    [Fact]
    public void Bad_arguments_constructor()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => new RowLayout(0));
        Assert.Throws<ArgumentOutOfRangeException>(() => new RowLayout(-1));
        Assert.Throws<ArgumentOutOfRangeException>(() => new FeaturedLayout(0));
        Assert.Throws<ArgumentOutOfRangeException>(() => new FeaturedLayout(-1));
        Assert.Throws<ArgumentOutOfRangeException>(() => new GridLayout(0, 1));
        Assert.Throws<ArgumentOutOfRangeException>(() => new GridLayout(1, 0));
        Assert.Throws<ArgumentOutOfRangeException>(() => new GridLayout(-1, 1));
        Assert.Throws<ArgumentOutOfRangeException>(() => new GridLayout(1, -1));
    }

    [Fact]
    public void All_layouts_follow_the_contract()
    {
        var layouts = new ICollageLayout[]
        {
        new RowLayout(1), new RowLayout(3), new RowLayout(7),
        new GridLayout(2, 2), new GridLayout(3, 4),
        new FeaturedLayout(1), new FeaturedLayout(5),
        };

        foreach (var layout in layouts)
        {
            int area = 0;
            var slots = layout.GetSlots(1000, 701);
            Assert.Equal(layout.SlotCount, slots.Count);
            foreach (Rect slot in slots)
            {
                Assert.True(slot.X >= 0, $"{layout.Id}: слот вылез влево");
                Assert.True(slot.Y >= 0, $"{layout.Id}: слот вылез вниз");
                Assert.True(slot.X + slot.Width <= 1000, $"{layout.Id}: слот вылез вправо");
                Assert.True(slot.Y + slot.Height <= 701, $"{layout.Id}: слот вылез вверх");
                area += slot.Width * slot.Height;
            }

            Assert.Equal(1000 * 701, area);

            for (int i = 0; i < slots.Count; i++)
            {
                for (int j = i + 1; j < slots.Count; j++)
                {
                    Assert.False(Overlaps(slots[i], slots[j]), $"{layout.Id}: слоты {i} и {j} пересекаются");
                }
            }
        }
    }
}
