using PhotoEditor.ConsoleApp;
using PhotoEditor.ConsoleApp.Commands;
using PhotoEditor.Core.Abstractions;
using PhotoEditor.Core.Model;
using AppContext = PhotoEditor.ConsoleApp.AppContext;

namespace PhotoEditor.Tests.ConsoleApp;

/// <summary>Тесты команд участника 1: команды проходят через настоящую оболочку.</summary>
public sealed class ModelCommandsTests
{
    private static readonly Color Black = new(0, 0, 0);
    private static readonly Color White = new(255, 255, 255);
    private static readonly Color Red = new(255, 0, 0);

    private readonly StringWriter _output = new();
    private readonly Workspace _workspace = new();
    private readonly Photo _cat;
    private readonly Photo _dog;
    private readonly AppContext _context;
    private readonly CommandShell _shell;

    // xUnit создаёт новый объект класса для каждого теста: у каждого теста свои cat (чёрный 4×2) и dog (красный 2×2)
    public ModelCommandsTests()
    {
        _cat = new Photo("cat", Filled(4, 2, Black));
        _dog = new Photo("dog", Filled(2, 2, Red));
        _workspace.Add(_cat);
        _workspace.Add(_dog);

        _context = new AppContext(_workspace, new StubCodec(), new StubTextRenderer(), new StubRepository(),
            Path.Combine(Path.GetTempPath(), "unused"), _output);

        _shell = new CommandShell(
            [new ListCommand(), new InfoCommand(), new RenameCommand(), new LayoutsCommand(),
             new CollageCommand(), new FlattenCommand(),
             new SelectCommand(), new FilterCommand(), new UndoCommand()],
            _output);
    }

    private static PixelBuffer Filled(int width, int height, Color color)
    {
        var buffer = new PixelBuffer(width, height);
        for (int x = 0; x < width; x++)
            for (int y = 0; y < height; y++)
                buffer.SetPixel(x, y, color);
        return buffer;
    }

    private void Run(string line) => _shell.ExecuteLine(line, _context);

    private string Output => _output.ToString();

    // ---------- list ----------

    [Fact]
    public void List_shows_all_images_with_sizes()
    {
        Run("list");

        Assert.Contains("cat", Output);
        Assert.Contains("4×2", Output);
        Assert.Contains("dog", Output);
    }

    [Fact]
    public void List_of_empty_workspace_gives_hint()
    {
        _workspace.Remove("cat");
        _workspace.Remove("dog");

        Run("list");

        Assert.Contains("пуста", Output);
    }

    [Fact]
    public void List_marks_collage_and_selected_image()
    {
        Run("collage new trip 10 10 row:2");
        Run("select cat");
        _output.GetStringBuilder().Clear();

        Run("list");

        Assert.Contains("коллаж", Output);
        Assert.Contains("row:2", Output);
        Assert.Contains("* cat", Output);
    }

    // ---------- info ----------

    [Fact]
    public void Info_of_collage_shows_slots()
    {
        Run("collage new trip 10 10 row:3");
        Run("collage add trip cat");
        _output.GetStringBuilder().Clear();

        Run("info trip");

        Assert.Contains("слот 1: cat", Output);
        Assert.Contains("слот 2: (пусто)", Output);
        Assert.Contains("слот 3: (пусто)", Output);
    }

    [Fact]
    public void Info_of_photo_says_where_it_is_used()
    {
        Run("collage new trip 10 10 row:2");
        Run("collage add trip cat");
        _output.GetStringBuilder().Clear();

        Run("info cat");

        Assert.Contains("используется в коллажах: trip", Output);
    }

    [Fact]
    public void Info_of_unknown_image_prints_error()
    {
        Run("info nobody");

        Assert.Contains("Ошибка", Output);
    }

    // ---------- rename ----------

    [Fact]
    public void Rename_changes_name()
    {
        Run("rename cat kitty");

        Assert.Equal("kitty", _cat.Name);
        Assert.Null(_workspace.Find("cat"));
    }

    [Fact]
    public void Rename_to_taken_name_prints_error_and_keeps_name()
    {
        Run("rename cat dog");

        Assert.Contains("Ошибка", Output);
        Assert.Equal("cat", _cat.Name);
    }

    [Fact]
    public void Rename_keeps_undo_history()
    {
        // Регрессия: без context.OnRenamed история правок фото терялась бы после переименования
        Run("select cat");
        Run("filter invert");
        Assert.Equal(White, _cat.Render().GetPixel(0, 0));

        Run("rename CAT kitty");   // другой регистр — тоже должно сработать
        Run("undo");

        Assert.Equal(Black, _cat.Render().GetPixel(0, 0));
    }

    // ---------- layouts ----------

    [Fact]
    public void Layouts_lists_layouts_for_count()
    {
        Run("layouts 4");

        Assert.Contains("row:4", Output);
        Assert.Contains("featured:3", Output);
        Assert.Contains("grid:2x2", Output);
    }

    [Theory]
    [InlineData("layouts 0")]
    [InlineData("layouts abc")]
    [InlineData("layouts")]
    public void Layouts_bad_argument_prints_error(string line)
    {
        Run(line);

        Assert.Contains("Ошибка", Output);
    }

    // ---------- collage new ----------

    [Fact]
    public void Collage_new_creates_collage()
    {
        Run("collage new trip 120 80 grid:2x2");

        var trip = Assert.IsType<Collage>(_workspace.Find("trip"));
        Assert.Equal(120, trip.Width);
        Assert.Equal(80, trip.Height);
        Assert.Equal("grid:2x2", trip.Layout.Id);
    }

    [Theory]
    [InlineData("collage new trip 100 100 circle:3")]   // неизвестный макет
    [InlineData("collage new trip 100 100 row:0")]      // плохое число в макете
    [InlineData("collage new trip 0 100 row:2")]        // плохой размер
    [InlineData("collage new trip abc 100 row:2")]      // не число
    [InlineData("collage new trip 100 100")]            // нет макета
    public void Collage_new_bad_arguments_print_error_and_add_nothing(string line)
    {
        Run(line);

        Assert.Contains("Ошибка", Output);
        Assert.Null(_workspace.Find("trip"));
    }

    [Fact]
    public void Collage_new_with_taken_name_prints_error()
    {
        Run("collage new cat 100 100 row:2");

        Assert.Contains("Ошибка", Output);
        Assert.IsType<Photo>(_workspace.Find("cat"));
    }

    // ---------- collage add / remove / layout ----------

    [Fact]
    public void Collage_add_puts_image_into_next_slot()
    {
        Run("collage new trip 10 10 row:2");

        Run("collage add trip cat");
        Run("collage add trip dog");

        var trip = (Collage)_workspace.Find("trip")!;
        Assert.Same(_cat, trip.Items[0]);
        Assert.Same(_dog, trip.Items[1]);
    }

    [Fact]
    public void Collage_add_to_full_collage_prints_error()
    {
        Run("collage new trip 10 10 row:1");
        Run("collage add trip cat");

        Run("collage add trip dog");

        Assert.Contains("Ошибка", Output);
        Assert.Single(((Collage)_workspace.Find("trip")!).Items);
    }

    [Fact]
    public void Collage_add_into_photo_prints_error()
    {
        Run("collage add cat dog");

        Assert.Contains("не коллаж", Output);
    }

    [Fact]
    public void Collage_add_collage_into_itself_prints_error()
    {
        Run("collage new trip 10 10 row:2");

        Run("collage add trip trip");

        Assert.Contains("Ошибка", Output);
        Assert.Empty(((Collage)_workspace.Find("trip")!).Items);
    }

    [Fact]
    public void Collage_remove_takes_slot_number_from_one()
    {
        Run("collage new trip 10 10 row:2");
        Run("collage add trip cat");
        Run("collage add trip dog");

        Run("collage remove trip 1");

        var trip = (Collage)_workspace.Find("trip")!;
        Assert.Single(trip.Items);
        Assert.Same(_dog, trip.Items[0]);
    }

    [Theory]
    [InlineData("collage remove trip 0")]
    [InlineData("collage remove trip 2")]
    public void Collage_remove_bad_slot_prints_error(string line)
    {
        Run("collage new trip 10 10 row:2");
        Run("collage add trip cat");

        Run(line);

        Assert.Contains("Ошибка", Output);
        Assert.Single(((Collage)_workspace.Find("trip")!).Items);
    }

    [Fact]
    public void Collage_layout_changes_layout()
    {
        Run("collage new trip 10 10 row:2");

        Run("collage layout trip grid:2x2");

        Assert.Equal("grid:2x2", ((Collage)_workspace.Find("trip")!).Layout.Id);
    }

    [Fact]
    public void Collage_without_arguments_prints_help()
    {
        Run("collage");

        Assert.Contains("collage new", Output);
        Assert.Contains("collage add", Output);
    }

    [Fact]
    public void Collage_unknown_subcommand_prints_error()
    {
        Run("collage explode trip");

        Assert.Contains("Нет подкоманды", Output);
    }

    // ---------- flatten ----------

    [Fact]
    public void Flatten_creates_photo_with_collage_pixels()
    {
        Run("collage new trip 4 2 row:2");
        Run("collage add trip cat");
        Run("collage add trip dog");

        Run("flatten trip trip_photo");

        var photo = Assert.IsType<Photo>(_workspace.Find("trip_photo"));
        Assert.Equal(4, photo.Width);
        Assert.Equal(2, photo.Height);
        Assert.Equal(Black, photo.Render().GetPixel(0, 0));   // левая половина — cat
        Assert.Equal(Red, photo.Render().GetPixel(3, 1));     // правая половина — dog
    }

    [Fact]
    public void Flatten_to_taken_name_prints_error()
    {
        Run("collage new trip 4 2 row:2");

        Run("flatten trip cat");

        Assert.Contains("Ошибка", Output);
        Assert.Same(_cat, _workspace.Find("cat"));
    }

    [Fact]
    public void Flatten_unknown_image_prints_error()
    {
        Run("flatten nobody result");

        Assert.Contains("Ошибка", Output);
        Assert.Null(_workspace.Find("result"));
    }

    private sealed class StubTextRenderer : ITextRenderer
    {
        public void DrawText(PixelBuffer target, string text, int x, int y, Color color, float size) { }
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
