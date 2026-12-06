using PhotoEditor.Core.Abstractions;
using PhotoEditor.Core.Editing;
using PhotoEditor.Core.Model;

namespace PhotoEditor.Tests.Editing;

public class DrawTextOperationTests
{
    // Фейк: ничего не рисует по-настоящему, только запоминает аргументы
    // и ставит одну точку, чтобы было видно, на каком буфере он работал.
    private sealed class FakeTextRenderer : ITextRenderer
    {
        public int Calls;
        public PixelBuffer? Target;
        public string? Text;
        public int X, Y;
        public Color Color;
        public float Size;

        public void DrawText(PixelBuffer target, string text, int x, int y, Color color, float size)
        {
            Calls++;
            Target = target;
            Text = text;
            X = x;
            Y = y;
            Color = color;
            Size = size;
            target.SetPixel(0, 0, color);
        }
    }

    private static readonly Color White = new(255, 255, 255);

    [Fact]
    public void Passes_all_arguments_to_renderer()
    {
        var fake = new FakeTextRenderer();

        new DrawTextOperation(fake, "привет", 5, 7, White, 12f).Apply(new PixelBuffer(10, 10));

        Assert.Equal(1, fake.Calls);
        Assert.Equal("привет", fake.Text);
        Assert.Equal(5, fake.X);
        Assert.Equal(7, fake.Y);
        Assert.Equal(White, fake.Color);
        Assert.Equal(12f, fake.Size);
    }

    [Fact]
    public void Draws_on_copy_and_keeps_source()
    {
        var fake = new FakeTextRenderer();
        var source = new PixelBuffer(10, 10);

        var result = new DrawTextOperation(fake, "привет", 5, 7, White, 12f).Apply(source);

        Assert.NotSame(source, fake.Target);
        Assert.Equal(White, result.GetPixel(0, 0));
        Assert.Equal(new Color(0, 0, 0, 0), source.GetPixel(0, 0));
    }

    [Fact]
    public void Empty_text_throws()
    {
        Assert.Throws<ArgumentException>(() => new DrawTextOperation(new FakeTextRenderer(), "", 0, 0, White, 12f));
    }

    [Fact]
    public void Zero_size_throws()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => new DrawTextOperation(new FakeTextRenderer(), "a", 0, 0, White, 0f));
    }

    [Fact]
    public void Null_renderer_throws()
    {
        Assert.Throws<ArgumentNullException>(() => new DrawTextOperation(null!, "a", 0, 0, White, 12f));
    }
}