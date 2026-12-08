using PhotoEditor.Core.Model;

namespace PhotoEditor.Tests.Model;

public class CollageTests
{
    private static readonly Color Red = new Color(255, 0, 0);
    private static readonly Color Blue = new Color(0, 0, 255);
    private static readonly Color Green = new Color(0, 255, 0);
    private static readonly Color Yellow = new Color(255, 255, 0);
    private static readonly Color White = new Color(255, 255, 255);

    private static PixelBuffer Filled(int width, int height, Color color)
    {
        var buffer = new PixelBuffer(width, height);
        for (int x = 0; x < width; x++)
            for (int y = 0; y < height; y++)
                buffer.SetPixel(x, y, color);
        return buffer;
    }

    private static Photo Solid(string name, Color color) => new Photo(name, Filled(2, 2, color));

    // Проверяет, что весь прямоугольник area в буфере залит одним цветом.
    private static void AssertArea(PixelBuffer buffer, Rect area, Color expected)
    {
        for (int x = area.X; x < area.X + area.Width; x++)
            for (int y = area.Y; y < area.Y + area.Height; y++)
                Assert.True(buffer.GetPixel(x, y) == expected,
                    $"пиксель ({x}, {y}): ожидали {expected}, а там {buffer.GetPixel(x, y)}");
    }

    //создание

    [Fact]
    public void New_collage_is_empty_with_white_background()
    {
        var collage = new Collage("trip", 40, 20, new RowLayout(2));

        Assert.Equal("trip", collage.Name);
        Assert.Equal(40, collage.Width);
        Assert.Equal(20, collage.Height);
        Assert.Equal("row:2", collage.Layout.Id);
        Assert.Equal(White, collage.Background);
        Assert.Empty(collage.Items);
        Assert.Equal(2, collage.FreeSlots);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void Empty_name_throws(string name)
    {
        Assert.Throws<ArgumentException>(() => new Collage(name, 10, 10, new RowLayout(1)));
    }

    [Theory]
    [InlineData(0, 10)]
    [InlineData(10, 0)]
    [InlineData(-1, 10)]
    public void Bad_size_throws(int width, int height)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => new Collage("trip", width, height, new RowLayout(1)));
    }

    [Fact]
    public void Null_layout_throws()
    {
        Assert.Throws<ArgumentNullException>(() => new Collage("trip", 10, 10, null!));
    }

    [Fact]
    public void Setting_empty_name_throws()
    {
        var collage = new Collage("trip", 10, 10, new RowLayout(1));

        Assert.Throws<ArgumentException>(() => collage.Name = "");
        Assert.Equal("trip", collage.Name);
    }

    //отрисовка

    [Fact]
    public void Empty_collage_renders_background()
    {
        var collage = new Collage("trip", 6, 4, new RowLayout(2)) { Background = Yellow };

        PixelBuffer result = collage.Render();

        Assert.Equal(6, result.Width);
        Assert.Equal(4, result.Height);
        AssertArea(result, new Rect(0, 0, 6, 4), Yellow);
    }

    [Fact]
    public void Row_puts_photos_into_their_slots()
    {
        var collage = new Collage("trip", 6, 4, new RowLayout(2));
        collage.Add(Solid("a", Red));
        collage.Add(Solid("b", Blue));

        PixelBuffer result = collage.Render();

        AssertArea(result, new Rect(0, 0, 3, 4), Red);
        AssertArea(result, new Rect(3, 0, 3, 4), Blue);
    }

    [Fact]
    public void Grid_puts_photos_into_their_slots()
    {
        var collage = new Collage("trip", 8, 6, new GridLayout(2, 2));
        collage.Add(Solid("a", Red));
        collage.Add(Solid("b", Blue));
        collage.Add(Solid("c", Green));
        collage.Add(Solid("d", Yellow));

        PixelBuffer result = collage.Render();

        AssertArea(result, new Rect(0, 0, 4, 3), Red);     // слот 0: верх-лево
        AssertArea(result, new Rect(4, 0, 4, 3), Blue);    // слот 1: верх-право
        AssertArea(result, new Rect(0, 3, 4, 3), Green);   // слот 2: низ-лево
        AssertArea(result, new Rect(4, 3, 4, 3), Yellow);  // слот 3: низ-право
    }

    [Fact]
    public void Empty_slots_stay_background()
    {
        var collage = new Collage("trip", 9, 3, new RowLayout(3));
        collage.Add(Solid("a", Red));

        PixelBuffer result = collage.Render();

        AssertArea(result, new Rect(0, 0, 3, 3), Red);
        AssertArea(result, new Rect(3, 0, 6, 3), White);
    }

    [Fact]
    public void Photo_is_stretched_to_slot_size()
    {
        // Фото 1×1 должно растянуться на весь слот 5×4.
        var tiny = new Photo("dot", Filled(1, 1, Red));
        var collage = new Collage("trip", 5, 4, new RowLayout(1));
        collage.Add(tiny);

        AssertArea(collage.Render(), new Rect(0, 0, 5, 4), Red);
    }

    [Fact]
    public void Collage_inside_collage_is_drawn()
    {
        var inner = new Collage("inner", 4, 2, new RowLayout(2));
        inner.Add(Solid("a", Red));
        inner.Add(Solid("b", Blue));

        var outer = new Collage("outer", 8, 2, new RowLayout(2));
        outer.Add(inner);
        outer.Add(Solid("c", Green));

        PixelBuffer result = outer.Render();

        AssertArea(result, new Rect(0, 0, 2, 2), Red);    // левая половина внутреннего
        AssertArea(result, new Rect(2, 0, 2, 2), Blue);   // правая половина внутреннего
        AssertArea(result, new Rect(4, 0, 4, 2), Green);
    }

    [Fact]
    public void Collage_shows_changes_of_its_photos()
    {
        var photo = Solid("a", Red);
        var collage = new Collage("trip", 4, 4, new RowLayout(1));
        collage.Add(photo);

        photo.ReplacePixels(Filled(2, 2, Blue));

        AssertArea(collage.Render(), new Rect(0, 0, 4, 4), Blue);
    }

    [Fact]
    public void Render_returns_independent_copy()
    {
        var collage = new Collage("trip", 4, 4, new RowLayout(1));
        collage.Add(Solid("a", Red));

        collage.Render().SetPixel(0, 0, Blue);

        Assert.Equal(Red, collage.Render().GetPixel(0, 0));
    }

    [Fact]
    public void Too_small_canvas_skips_empty_slots()
    {
        // Ширина 2 на 3 слота: один слот получается шириной 0.
        var collage = new Collage("trip", 2, 1, new RowLayout(3));
        collage.Add(Solid("a", Red));
        collage.Add(Solid("b", Blue));
        collage.Add(Solid("c", Green));

        PixelBuffer result = collage.Render();

        Assert.Equal(2, result.Width);
        Assert.Equal(1, result.Height);
    }

    //Add

    [Fact]
    public void Add_to_full_collage_throws()
    {
        var collage = new Collage("trip", 10, 10, new RowLayout(1));
        collage.Add(Solid("a", Red));

        Assert.Throws<InvalidOperationException>(() => collage.Add(Solid("b", Blue)));
        Assert.Single(collage.Items);
    }

    [Fact]
    public void Add_null_throws()
    {
        var collage = new Collage("trip", 10, 10, new RowLayout(1));

        Assert.Throws<ArgumentNullException>(() => collage.Add(null!));
    }

    [Fact]
    public void Add_collage_into_itself_throws()
    {
        var collage = new Collage("trip", 10, 10, new RowLayout(2));

        Assert.Throws<ArgumentException>(() => collage.Add(collage));
    }

    [Fact]
    public void Add_parent_into_child_throws()
    {
        var child = new Collage("child", 10, 10, new RowLayout(2));
        var parent = new Collage("parent", 10, 10, new RowLayout(2));
        parent.Add(child);

        Assert.Throws<ArgumentException>(() => child.Add(parent));
    }

    [Fact]
    public void Add_grandparent_into_grandchild_throws()
    {
        var a = new Collage("a", 10, 10, new RowLayout(2));
        var b = new Collage("b", 10, 10, new RowLayout(2));
        var c = new Collage("c", 10, 10, new RowLayout(2));
        b.Add(a);   // a внутри b
        c.Add(b);   // b внутри c

        Assert.Throws<ArgumentException>(() => a.Add(c));   // замкнуло бы круг a → c → b → a
    }

    [Fact]
    public void Same_photo_can_be_added_twice()
    {
        var photo = Solid("a", Red);
        var collage = new Collage("trip", 4, 2, new RowLayout(2));

        collage.Add(photo);
        collage.Add(photo);

        AssertArea(collage.Render(), new Rect(0, 0, 4, 2), Red);
    }

    [Fact]
    public void Items_cannot_be_cast_back_to_list()
    {
        var collage = new Collage("trip", 10, 10, new RowLayout(1));

        Assert.False(collage.Items is List<IImage>);
    }

    //RemoveAt

    [Fact]
    public void RemoveAt_shifts_next_items()
    {
        var a = Solid("a", Red);
        var b = Solid("b", Blue);
        var c = Solid("c", Green);
        var collage = new Collage("trip", 10, 10, new RowLayout(3));
        collage.Add(a);
        collage.Add(b);
        collage.Add(c);

        collage.RemoveAt(1);

        Assert.Equal(2, collage.Items.Count);
        Assert.Same(a, collage.Items[0]);
        Assert.Same(c, collage.Items[1]);
        Assert.Equal(1, collage.FreeSlots);
    }

    [Theory]
    [InlineData(-1)]
    [InlineData(1)]
    public void RemoveAt_bad_index_throws(int index)
    {
        var collage = new Collage("trip", 10, 10, new RowLayout(2));
        collage.Add(Solid("a", Red));

        Assert.Throws<ArgumentOutOfRangeException>(() => collage.RemoveAt(index));
    }

    //ChangeLayout

    [Fact]
    public void ChangeLayout_keeps_items()
    {
        var a = Solid("a", Red);
        var b = Solid("b", Blue);
        var collage = new Collage("trip", 4, 4, new RowLayout(2));
        collage.Add(a);
        collage.Add(b);

        collage.ChangeLayout(new GridLayout(2, 2));

        Assert.Equal("grid:2x2", collage.Layout.Id);
        Assert.Same(a, collage.Items[0]);
        Assert.Same(b, collage.Items[1]);
        Assert.Equal(2, collage.FreeSlots);
        AssertArea(collage.Render(), new Rect(0, 0, 2, 2), Red);   // теперь a — левый верхний квадрат
    }

    [Fact]
    public void ChangeLayout_to_smaller_throws()
    {
        var collage = new Collage("trip", 10, 10, new RowLayout(3));
        collage.Add(Solid("a", Red));
        collage.Add(Solid("b", Blue));

        Assert.Throws<ArgumentException>(() => collage.ChangeLayout(new RowLayout(1)));
        Assert.Equal("row:3", collage.Layout.Id);
    }

    [Fact]
    public void ChangeLayout_null_throws()
    {
        var collage = new Collage("trip", 10, 10, new RowLayout(1));

        Assert.Throws<ArgumentNullException>(() => collage.ChangeLayout(null!));
    }

    //Contains

    [Fact]
    public void Contains_finds_direct_and_nested_images()
    {
        var photo = Solid("a", Red);
        var stranger = Solid("b", Blue);
        var inner = new Collage("inner", 10, 10, new RowLayout(1));
        inner.Add(photo);
        var outer = new Collage("outer", 10, 10, new RowLayout(1));
        outer.Add(inner);

        Assert.True(outer.Contains(inner));
        Assert.True(outer.Contains(photo));
        Assert.False(outer.Contains(stranger));
        Assert.False(outer.Contains(outer));
    }
}
