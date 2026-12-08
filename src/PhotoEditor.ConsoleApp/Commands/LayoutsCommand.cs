using PhotoEditor.Core.Model;

namespace PhotoEditor.ConsoleApp.Commands;

/// <summary>
/// Команда <c>layouts</c>: какие макеты коллажа подходят для заданного числа фото.
/// </summary>
public sealed class LayoutsCommand : ICommand
{
    /// <inheritdoc/>
    public string Name => "layouts";

    /// <inheritdoc/>
    public string Usage => "layouts <число фото>";

    /// <inheritdoc/>
    public string Summary => "показать макеты коллажа для n фото";

    /// <inheritdoc/>
    public void Execute(AppContext context, IReadOnlyList<string> args)
    {
        int count = Args.RequireInt(args, 0, "число фото", Usage);
        if (count <= 0)
            throw new ArgumentException($"Число фото должно быть больше нуля. Формат: {Usage}");

        context.Output.WriteLine($"Макеты для {count} фото:");
        foreach (ICollageLayout layout in LayoutCatalog.ForCount(count))
            context.Output.WriteLine($"  {layout.Id,-14} {Describe(layout)}");
    }

    private static string Describe(ICollageLayout layout) => layout switch
    {
        RowLayout => "все в один ряд",
        FeaturedLayout => "одно большое слева, остальные столбиком справа",
        GridLayout => "сетка (строки × столбцы)",
        _ => "",
    };
}
