using PhotoEditor.ConsoleApp;
using PhotoEditor.ConsoleApp.Commands;
using PhotoEditor.Core.Abstractions;
using PhotoEditor.Core.Model;
using PhotoEditor.Infrastructure;
using AppContext = PhotoEditor.ConsoleApp.AppContext;

// Папка проекта: аргумент командной строки или ./project рядом с запуском
string projectFolder = args.Length > 0
    ? args[0]
    : Path.Combine(Directory.GetCurrentDirectory(), "project");

IImageCodec codec = new ImageSharpCodec();
IWorkspaceRepository repository = new JsonWorkspaceRepository(codec);
ITextRenderer textRenderer = new ImageSharpTextRenderer();

// При запуске загружаем последний проект; если его нет или он повреждён — начинаем с чистого листа
Workspace workspace = LoadLastProject(repository, projectFolder);

var context = new AppContext(workspace, codec, textRenderer, repository, projectFolder, Console.Out);

var commands = new List<ICommand>();
commands.Add(new HelpCommand(commands));
commands.Add(new OpenCommand());
commands.Add(new SelectCommand());
commands.Add(new ExportCommand());
commands.Add(new SaveCommand());
commands.Add(new ExitCommand());
// Команды участника 1: рабочая область и коллажи
commands.Add(new ListCommand());
commands.Add(new InfoCommand());
commands.Add(new RenameCommand());
commands.Add(new LayoutsCommand());
commands.Add(new CollageCommand());
commands.Add(new FlattenCommand());
// Команды участника 2: редактирование
commands.Add(new FilterCommand());
commands.Add(new CropCommand());
commands.Add(new RotateCommand());
commands.Add(new PixelCommand());
commands.Add(new TextCommand());
commands.Add(new UndoCommand());
commands.Add(new RedoCommand());
commands.Add(new HistoryCommand());

var shell = new CommandShell(commands, Console.Out);

Console.WriteLine("Фоторедактор. Введите help, чтобы увидеть список команд.");
while (!context.ExitRequested)
{
    Console.Write("> ");
    string? line = Console.ReadLine();
    if (line is null) // поток ввода закрыт (Ctrl+D): сохраняемся и выходим в любом случае
    {
        shell.ExecuteLine("exit", context);
        break;
    }

    shell.ExecuteLine(line, context);
}

static Workspace LoadLastProject(IWorkspaceRepository repository, string projectFolder)
{
    try
    {
        Workspace loaded = repository.Load(projectFolder);
        Console.WriteLine($"Загружен проект из «{projectFolder}».");
        return loaded;
    }
    catch (DirectoryNotFoundException)
    {
        return new Workspace(); // первый запуск: проекта ещё нет
    }
    catch (InvalidDataException ex)
    {
        Console.WriteLine($"Не удалось загрузить проект: {ex.Message} Начинаем с пустой рабочей области.");
        return new Workspace();
    }
}
