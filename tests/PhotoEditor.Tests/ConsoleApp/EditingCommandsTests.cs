using PhotoEditor.ConsoleApp;
using PhotoEditor.ConsoleApp.Commands;
using PhotoEditor.Core.Abstractions;
using PhotoEditor.Core.Model;
using AppContext = PhotoEditor.ConsoleApp.AppContext;

namespace PhotoEditor.Tests.ConsoleApp;

/// <summary>Тесты команд редактирования участника 2: команды проходят через настоящую оболочку.</summary>
public sealed class EditingCommandsTests
{
    private static readonly Color Black = new(0, 0, 0);
    private static readonly Color White = new(255, 255, 255);

    private readonly StringWriter _output = new();
    private readonly RecordingTextRenderer _renderer = new();
    private readonly Photo _photo;
    private readonly AppContext _context;
    private readonly CommandShell _shell;

    // xUnit создаёт новый объект класса для каждого теста, поэтому у каждого теста своё чёрное фото 4×3
    public EditingCommandsTests()
    {
        var pixels = new PixelBuffer(4, 3);
        for (int y = 0; y < 3; y++)
            for (int x = 0; x < 4; x++)
                pixels.SetPixel(x, y, Black);
        _photo = new Photo("cat", pixels);

        var workspace = new Workspace();
        workspace.Add(_photo);

        _context = new AppContext(workspace, new StubCodec(), _renderer, new StubRepository(),
            Path.Combine(Path.GetTempPath(), "unused"), _output);
        _context.Selected = _photo;

        _shell = new CommandShell(
            [new FilterCommand(), new CropCommand(), new RotateCommand(), new PixelCommand(),
             new TextCommand(), new UndoCommand(), new RedoCommand(), new HistoryCommand()],
            _output);
    }

    private void Run(string line) => _shell.ExecuteLine(line, _context);

    private Color Corner => _photo.Render().GetPixel(0, 0);

    [Fact]
    public void Filter_invert_changes_photo()
    {
        Run("filter invert");

        Assert.Equal(White, Corner);
    }

    [Fact]
    public void Unknown_filter_prints_error_and_keeps_photo()
    {
        Run("filter blabla");

        Assert.Contains("Нет фильтра", _output.ToString());
        Assert.Equal(Black, Corner);
    }

    [Fact]
    public void Crop_and_rotate_change_size()
    {
        Run("crop 0 0 3 2");
        Run("rotate 90");

        Assert.Equal(2, _photo.Width);
        Assert.Equal(3, _photo.Height);
    }

    [Fact]
    public void Pixel_parses_hex_color()
    {
        Run("pixel 0 0 #FF8000");

        Assert.Equal(new Color(255, 128, 0), Corner);
    }

    [Fact]
    public void Text_passes_quoted_text_to_renderer()
    {
        Run("text 1 2 12 \"привет мир\"");

        Assert.Equal("привет мир", _renderer.Text);
    }

    [Fact]
    public void Undo_and_redo_restore_states()
    {
        Run("filter invert");

        Run("undo");
        Assert.Equal(Black, Corner);

        Run("redo");
        Assert.Equal(White, Corner);
    }

    [Fact]
    public void History_lists_operations_in_order()
    {
        Run("filter invert");
        Run("crop 0 0 2 2");

        Run("history");

        Assert.Contains("1. Инверсия", _output.ToString());
        Assert.Contains("2. Обрезка 2×2", _output.ToString());
    }

    [Fact]
    public void Without_selection_asks_to_select()
    {
        _context.Selected = null;

        Run("filter gray");

        Assert.Contains("select", _output.ToString());
    }

    private sealed class RecordingTextRenderer : ITextRenderer
    {
        public string? Text;

        public void DrawText(PixelBuffer target, string text, int x, int y, Color color, float size) => Text = text;
    }

    private sealed class StubCodec : IImageCodec
    {
        public PixelBuffer Load(string path) => throw new NotSupportedException();
        public void Save(PixelBuffer pixels, string path) { }
    }

    private sealed class StubRepository : IWorkspaceRepository
    {
        public void Save(Workspace workspace, string folder) { }
        public Workspace Load(string folder) => new();
    }
}
