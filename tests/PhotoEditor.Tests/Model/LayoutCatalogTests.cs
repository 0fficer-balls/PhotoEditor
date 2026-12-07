using PhotoEditor.Core.Model;

namespace PhotoEditor.Tests.Model;

public class LayoutCatalogTests
{
    [Fact]
    public void ForCount_returns_expected_layouts()
    {
        Assert.Equal(new[] { "row:1" }, Ids(1));
        Assert.Equal(new[] { "row:4", "featured:3", "grid:2x2" }, Ids(4));
        Assert.Equal(new[] { "row:6", "featured:5", "grid:2x3", "grid:3x2" }, Ids(6));
    }

    [Fact]
    public void ForCount_layouts_have_exactly_count_slots()
    {
        for (int n = 1; n <= 9; n++)
        {
            foreach (var layout in LayoutCatalog.ForCount(n))
            {
                Assert.True(layout.SlotCount == n, $"{layout.Id}: слотов {layout.SlotCount}, а фото {n}");
            }
        }
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void ForCount_not_positive_throws(int count)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => LayoutCatalog.ForCount(count));
    }

    [Fact]
    public void Parse_of_id_gives_same_layout()
    {
        for (int n = 1; n <= 9; n++)
        {
            foreach (var layout in LayoutCatalog.ForCount(n))
            {
                ICollageLayout parsed = LayoutCatalog.Parse(layout.Id);

                Assert.Equal(layout.Id, parsed.Id);
                Assert.Equal(layout.GetType(), parsed.GetType());
            }
        }
    }

    [Theory]
    [InlineData("grid")]
    [InlineData("grid:2")]
    [InlineData("grid:2x")]
    [InlineData("grid:2x3x4")]
    [InlineData("row:abc")]
    [InlineData("row:")]
    [InlineData("circle:3")]
    [InlineData("a:b:c")]
    public void Parse_bad_string_throws_format(string id)
    {
        Assert.Throws<FormatException>(() => LayoutCatalog.Parse(id));
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void Parse_empty_string_throws_argument(string id)
    {
        Assert.Throws<ArgumentException>(() => LayoutCatalog.Parse(id));
    }

    [Fact]
    public void Parse_null_throws()
    {
        Assert.Throws<ArgumentNullException>(() => LayoutCatalog.Parse(null!));
    }

    [Theory]
    [InlineData("row:0")]
    [InlineData("featured:-1")]
    [InlineData("grid:0x2")]
    public void Parse_correct_format_but_bad_number_throws_out_of_range(string id)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => LayoutCatalog.Parse(id));
    }

    private static IEnumerable<string> Ids(int count) => LayoutCatalog.ForCount(count).Select(l => l.Id);
}
