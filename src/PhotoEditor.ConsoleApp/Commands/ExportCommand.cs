namespace PhotoEditor.ConsoleApp.Commands;

/// <summary>
/// Команда <c>export</c>: отрисовывает изображение (фото или коллаж) и сохраняет в файл.
/// </summary>
public sealed class ExportCommand : ICommand
{
    /// <inheritdoc/>
    public string Name => "export";

    /// <inheritdoc/>
    public string Usage => "export <имя> <путь>";

    /// <inheritdoc/>
    public string Summary => "сохранить изображение в файл (png, jpg и др.)";

    /// <inheritdoc/>
    public void Execute(AppContext context, IReadOnlyList<string> args)
    {
        string name = Args.Require(args, 0, "имя", Usage);
        string path = Args.Require(args, 1, "путь", Usage);

        Core.Model.IImage image = context.Workspace.Find(name)
            ?? throw new KeyNotFoundException($"Изображение «{name}» не найдено. Посмотреть список: list.");

        context.Codec.Save(image.Render(), path);
        context.Output.WriteLine($"Изображение «{image.Name}» сохранено в «{path}».");
    }
}
