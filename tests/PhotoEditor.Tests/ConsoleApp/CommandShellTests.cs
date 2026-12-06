using PhotoEditor.ConsoleApp;
using AppContext = PhotoEditor.ConsoleApp.AppContext;

namespace PhotoEditor.Tests.ConsoleApp;

/// <summary>Тесты оболочки команд: разбор аргументов и поведение при ошибках.</summary>
public sealed class CommandShellTests
{
    [Fact]
    public void SplitArguments_QuotedText_IsOneArgument()
    {
        // Разбор аргументов: text 5 5 12 "привет мир" даёт 4 аргумента после имени команды
        IReadOnlyList<string> tokens = CommandShell.SplitArguments("text 5 5 12 \"привет мир\"");

        Assert.Equal("text", tokens[0]);
        Assert.Equal(4, tokens.Count - 1);
        Assert.Equal("привет мир", tokens[4]);
    }

    [Fact]
    public void SplitArguments_ExtraSpaces_AreIgnored()
    {
        IReadOnlyList<string> tokens = CommandShell.SplitArguments("  open   cat.jpg   кот ");

        Assert.Equal(["open", "cat.jpg", "кот"], tokens);
    }

    [Fact]
    public void SplitArguments_EmptyLine_GivesNoTokens()
    {
        Assert.Empty(CommandShell.SplitArguments("   "));
    }

    [Fact]
    public void SplitArguments_UnclosedQuote_ThrowsFormat()
    {
        Assert.Throws<FormatException>(() => CommandShell.SplitArguments("text 1 1 5 \"незакрытый"));
    }

    [Fact]
    public void ExecuteLine_UnknownCommand_PrintsHelpHint()
    {
        // Неизвестная команда выводит подсказку
        var output = new StringWriter();
        var shell = new CommandShell([new StubCommand()], output);

        shell.ExecuteLine("bogus a b", CreateContext(output));

        Assert.Contains("help", output.ToString());
    }

    [Fact]
    public void ExecuteLine_CommandThrows_PrintsErrorAndContinues()
    {
        var output = new StringWriter();
        var shell = new CommandShell([new FailingCommand()], output);
        AppContext context = CreateContext(output);

        shell.ExecuteLine("fail", context); // не падает
        shell.ExecuteLine("fail", context); // и готова работать дальше

        Assert.Equal(2, output.ToString().Split(Environment.NewLine, StringSplitOptions.RemoveEmptyEntries).Length);
    }

    private static AppContext CreateContext(TextWriter output) => new(
        new Core.Model.Workspace(),
        new StubCodec(),
        new StubTextRenderer(),
        new StubRepository(),
        Path.Combine(Path.GetTempPath(), "unused"),
        output);

    private sealed class StubCommand : ICommand
    {
        public string Name => "stub";
        public string Usage => "stub";
        public string Summary => "заглушка";
        public void Execute(AppContext context, IReadOnlyList<string> args) { }
    }

    private sealed class FailingCommand : ICommand
    {
        public string Name => "fail";
        public string Usage => "fail";
        public string Summary => "всегда падает";
        public void Execute(AppContext context, IReadOnlyList<string> args) =>
            throw new InvalidOperationException("тестовая ошибка");
    }

    private sealed class StubCodec : Core.Abstractions.IImageCodec
    {
        public Core.Model.PixelBuffer Load(string path) => throw new NotSupportedException();
        public void Save(Core.Model.PixelBuffer pixels, string path) => throw new NotSupportedException();
    }

    private sealed class StubTextRenderer : Core.Abstractions.ITextRenderer
    {
        public void DrawText(Core.Model.PixelBuffer target, string text, int x, int y, Core.Model.Color color, float size) { }
    }

    private sealed class StubRepository : Core.Abstractions.IWorkspaceRepository
    {
        public void Save(Core.Model.Workspace workspace, string folder) { }
        public Core.Model.Workspace Load(string folder) => new Core.Model.Workspace();
    }
}
