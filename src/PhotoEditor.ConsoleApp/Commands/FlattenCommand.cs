using PhotoEditor.Core.Model;

namespace PhotoEditor.ConsoleApp.Commands;

/// <summary>
/// Команда <c>flatten</c>: «склеивает» коллаж в новое обычное фото, которое уже можно редактировать.
/// </summary>
public sealed class FlattenCommand : ICommand
{
    /// <inheritdoc/>
    public string Name => "flatten";

    /// <inheritdoc/>
    public string Usage => "flatten <коллаж> <новое имя>";

    /// <inheritdoc/>
    public string Summary => "склеить коллаж в новое фото";

    /// <inheritdoc/>
    public void Execute(AppContext context, IReadOnlyList<string> args)
    {
        string sourceName = Args.Require(args, 0, "коллаж", Usage);
        string newName = Args.Require(args, 1, "новое имя", Usage);

        IImage source = context.Workspace.Find(sourceName)
            ?? throw new KeyNotFoundException($"Изображение «{sourceName}» не найдено. Посмотреть список: list.");

        Photo photo = Photo.Flatten(source, newName);
        context.Workspace.Add(photo);

        context.Output.WriteLine(
            $"Создано фото «{photo.Name}» {photo.Width}×{photo.Height} из «{source.Name}». " +
            $"Редактировать: select {photo.Name}.");
    }
}
