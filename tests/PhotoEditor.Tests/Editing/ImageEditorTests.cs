using PhotoEditor.Core.Editing;
using PhotoEditor.Core.Model;

namespace PhotoEditor.Tests.Editing;

public class ImageEditorTests
{
    private static readonly Color Black = new(0, 0, 0);
    private static readonly Color White = new(255, 255, 255);

    // Редактор с чёрным фото 1×1.
    private static ImageEditor MakeBlackEditor()
    {
        var pixels = new PixelBuffer(1, 1);
        pixels.SetPixel(0, 0, Black);
        return new ImageEditor(new Photo("test", pixels));
    }

    private static Color PixelOf(ImageEditor editor) => editor.Photo.Render().GetPixel(0, 0);

    // Операция, которая всегда падает. Нужна, чтобы проверить, что редактор при этом не портится.
    private sealed class FailingOperation : IImageOperation
    {
        public string Name => "Сломанная";
        public PixelBuffer Apply(PixelBuffer source) => throw new ArgumentException("не получилось");
    }

    [Fact]
    public void Apply_changes_photo()
    {
        var editor = MakeBlackEditor();

        editor.Apply(new InvertFilter());

        Assert.Equal(White, PixelOf(editor));
    }

    [Fact]
    public void Undo_returns_previous_state()
    {
        var editor = MakeBlackEditor();
        editor.Apply(new InvertFilter());

        editor.Undo();

        Assert.Equal(Black, PixelOf(editor));
    }

    [Fact]
    public void Undo_then_redo_returns_result()
    {
        var editor = MakeBlackEditor();
        editor.Apply(new InvertFilter());
        editor.Undo();

        editor.Redo();

        Assert.Equal(White, PixelOf(editor));
    }

    [Fact]
    public void New_operation_clears_redo()
    {
        var editor = MakeBlackEditor();
        editor.Apply(new InvertFilter());
        editor.Undo();

        editor.Apply(new BrightnessFilter(10));

        Assert.False(editor.CanRedo);
    }

    [Fact]
    public void History_keeps_names_in_order()
    {
        var editor = MakeBlackEditor();

        editor.Apply(new InvertFilter());
        editor.Apply(new BrightnessFilter(-50));

        Assert.Equal(new[] { "Инверсия", "Яркость -50" }, editor.History);
    }

    [Fact]
    public void Undo_removes_name_from_history()
    {
        var editor = MakeBlackEditor();
        editor.Apply(new InvertFilter());

        editor.Undo();

        Assert.Empty(editor.History);
    }

    [Fact]
    public void Undo_with_nothing_throws()
    {
        Assert.Throws<InvalidOperationException>(() => MakeBlackEditor().Undo());
    }

    [Fact]
    public void Redo_with_nothing_throws()
    {
        Assert.Throws<InvalidOperationException>(() => MakeBlackEditor().Redo());
    }

    [Fact]
    public void Failed_operation_changes_nothing()
    {
        var editor = MakeBlackEditor();

        Assert.Throws<ArgumentException>(() => editor.Apply(new FailingOperation()));

        Assert.Equal(Black, PixelOf(editor));
        Assert.False(editor.CanUndo);
        Assert.Empty(editor.History);
    }
}