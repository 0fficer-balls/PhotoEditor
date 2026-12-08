using PhotoEditor.Core.Model;

namespace PhotoEditor.ConsoleApp.Commands;

/// <summary>
/// Команда <c>info</c>: подробности об одном изображении. Для коллажа — макет и содержимое слотов.
/// </summary>
public sealed class InfoCommand : ICommand
{
    /// <inheritdoc/>
    public string Name => "info";

    /// <inheritdoc/>
    public string Usage => "info <имя>";

    /// <inheritdoc/>
    public string Summary => "подробно об изображении или коллаже";

    /// <inheritdoc/>
    public void Execute(AppContext context, IReadOnlyList<string> args)
    {
        string name = Args.Require(args, 0, "имя", Usage);
        IImage image = context.Workspace.Find(name)
            ?? throw new KeyNotFoundException($"Изображение «{name}» не найдено. Посмотреть список: list.");

        TextWriter output = context.Output;
        output.WriteLine($"«{image.Name}»: {ListCommand.Describe(image)}");

        if (image is Collage collage)
        {
            Color bg = collage.Background;
            output.WriteLine($"  фон: #{bg.R:X2}{bg.G:X2}{bg.B:X2}{bg.A:X2}");
            // Слоты нумеруем с 1, как в команде collage remove
            for (int i = 0; i < collage.Layout.SlotCount; i++)
            {
                string content = i < collage.Items.Count ? collage.Items[i].Name : "(пусто)";
                output.WriteLine($"  слот {i + 1}: {content}");
            }
        }

        var usedIn = new List<string>();
        foreach (IImage other in context.Workspace.Images)
        {
            if (other is Collage owner && owner.Items.Contains(image))
                usedIn.Add(owner.Name);
        }
        if (usedIn.Count > 0)
            output.WriteLine($"  используется в коллажах: {string.Join(", ", usedIn)}");
    }
}
