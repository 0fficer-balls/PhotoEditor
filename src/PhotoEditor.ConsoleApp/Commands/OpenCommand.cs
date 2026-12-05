using PhotoEditor.Core.Model;

namespace PhotoEditor.ConsoleApp.Commands;

/// <summary>
/// Команда <c>open</c>: загружает файл изображения в рабочую область как новое фото.
/// </summary>
public sealed class OpenCommand : ICommand
{
    /// <inheritdoc/>
    public string Name => "open";

    /// <inheritdoc/>
    public string Usage => "open <путь> [имя]";

    /// <inheritdoc/>
    public string Summary => "открыть файл изображения; имя по умолчанию — имя файла";

    /// <inheritdoc/>
    public void Execute(AppContext context, IReadOnlyList<string> args)
    {
        string path = Args.Require(args, 0, "путь", Usage);
        string name = args.Count > 1
            ? args[1]
            : Path.GetFileNameWithoutExtension(path);

        PixelBuffer pixels = context.Codec.Load(path);
        var photo = new Photo(name, pixels);
        context.Workspace.Add(photo);
        context.Selected = photo;

        context.Output.WriteLine($"Открыто фото «{photo.Name}» ({photo.Width}×{photo.Height}).");
    }
}
