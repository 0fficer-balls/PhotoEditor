using PhotoEditor.Core.Model;

namespace PhotoEditor.ConsoleApp.Commands;

/// <summary>
/// Команда <c>collage</c> с подкомандами: создать коллаж, добавить или убрать изображение, сменить макет.
/// </summary>
public sealed class CollageCommand : ICommand
{
    private const string NewUsage = "collage new <имя> <ширина> <высота> <макет>";
    private const string AddUsage = "collage add <коллаж> <изображение>";
    private const string RemoveUsage = "collage remove <коллаж> <номер слота>";
    private const string LayoutUsage = "collage layout <коллаж> <макет>";

    /// <inheritdoc/>
    public string Name => "collage";

    /// <inheritdoc/>
    public string Usage => "collage new|add|remove|layout …";

    /// <inheritdoc/>
    public string Summary => "коллажи (collage без аргументов — подробная подсказка)";

    /// <inheritdoc/>
    public void Execute(AppContext context, IReadOnlyList<string> args)
    {
        if (args.Count == 0)
        {
            PrintHelp(context.Output);
            return;
        }

        // Аргументы после подкоманды: collage add trip cat → ["trip", "cat"]
        IReadOnlyList<string> rest = args.Skip(1).ToList();
        switch (args[0].ToLowerInvariant())
        {
            case "new": New(context, rest); break;
            case "add": Add(context, rest); break;
            case "remove": Remove(context, rest); break;
            case "layout": ChangeLayout(context, rest); break;
            default:
                throw new ArgumentException(
                    $"Нет подкоманды «{args[0]}». Есть: new, add, remove, layout. Подсказка: collage");
        }
    }

    private static void New(AppContext context, IReadOnlyList<string> args)
    {
        string name = Args.Require(args, 0, "имя", NewUsage);
        int width = Args.RequireInt(args, 1, "ширина", NewUsage);
        int height = Args.RequireInt(args, 2, "высота", NewUsage);
        string layoutId = Args.Require(args, 3, "макет", NewUsage);

        if (width <= 0 || height <= 0)
            throw new ArgumentException($"Ширина и высота должны быть больше нуля. Формат: {NewUsage}");

        ICollageLayout layout = ParseLayout(layoutId);
        var collage = new Collage(name, width, height, layout);
        context.Workspace.Add(collage);

        context.Output.WriteLine(
            $"Создан коллаж «{collage.Name}» {width}×{height}, макет {layout.Id}, мест: {layout.SlotCount}. " +
            $"Добавить фото: collage add {collage.Name} <изображение>.");
    }

    private static void Add(AppContext context, IReadOnlyList<string> args)
    {
        Collage collage = FindCollage(context, Args.Require(args, 0, "коллаж", AddUsage));
        string imageName = Args.Require(args, 1, "изображение", AddUsage);
        IImage image = context.Workspace.Find(imageName)
            ?? throw new KeyNotFoundException($"Изображение «{imageName}» не найдено. Посмотреть список: list.");

        collage.Add(image);

        context.Output.WriteLine(
            $"«{image.Name}» → слот {collage.Items.Count} коллажа «{collage.Name}». Свободно: {collage.FreeSlots}.");
    }

    private static void Remove(AppContext context, IReadOnlyList<string> args)
    {
        Collage collage = FindCollage(context, Args.Require(args, 0, "коллаж", RemoveUsage));
        int slot = Args.RequireInt(args, 1, "номер слота", RemoveUsage);

        // Пользователь считает слоты с 1 (как в info), коллаж — с 0
        if (slot < 1 || slot > collage.Items.Count)
            throw new ArgumentException(
                $"В коллаже «{collage.Name}» заняты слоты 1–{collage.Items.Count}, а не {slot}. Посмотреть: info {collage.Name}.");

        string removed = collage.Items[slot - 1].Name;
        collage.RemoveAt(slot - 1);

        context.Output.WriteLine($"«{removed}» убрано из коллажа «{collage.Name}»; следующие сдвинулись вперёд.");
    }

    private static void ChangeLayout(AppContext context, IReadOnlyList<string> args)
    {
        Collage collage = FindCollage(context, Args.Require(args, 0, "коллаж", LayoutUsage));
        ICollageLayout layout = ParseLayout(Args.Require(args, 1, "макет", LayoutUsage));

        collage.ChangeLayout(layout);

        context.Output.WriteLine($"У коллажа «{collage.Name}» теперь макет {layout.Id}, мест: {layout.SlotCount}.");
    }

    private static Collage FindCollage(AppContext context, string name)
    {
        IImage image = context.Workspace.Find(name)
            ?? throw new KeyNotFoundException($"Изображение «{name}» не найдено. Посмотреть список: list.");
        return image as Collage
            ?? throw new InvalidOperationException($"«{image.Name}» — фото, а не коллаж.");
    }

    // Parse бросает FormatException на плохую строку и ArgumentOutOfRangeException на row:0;
    // добавляем подсказку, где посмотреть правильные макеты.
    private static ICollageLayout ParseLayout(string id)
    {
        try
        {
            return LayoutCatalog.Parse(id);
        }
        catch (Exception ex) when (ex is FormatException or ArgumentException)
        {
            throw new ArgumentException(
                $"Неверный макет «{id}». Примеры: row:3, grid:2x2, featured:2. Список для n фото: layouts <n>.", ex);
        }
    }

    private static void PrintHelp(TextWriter output)
    {
        output.WriteLine("Коллажи:");
        output.WriteLine($"  {NewUsage}");
        output.WriteLine($"  {AddUsage}");
        output.WriteLine($"  {RemoveUsage}");
        output.WriteLine($"  {LayoutUsage}");
        output.WriteLine("Макеты: row:N, grid:RxC, featured:N. Какие подходят для n фото: layouts <n>.");
    }
}
