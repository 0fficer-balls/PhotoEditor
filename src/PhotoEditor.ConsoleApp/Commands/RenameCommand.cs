using PhotoEditor.Core.Model;

namespace PhotoEditor.ConsoleApp.Commands;

/// <summary>
/// Команда <c>rename</c>: переименовывает изображение, сохраняя его историю правок.
/// </summary>
public sealed class RenameCommand : ICommand
{
    /// <inheritdoc/>
    public string Name => "rename";

    /// <inheritdoc/>
    public string Usage => "rename <старое имя> <новое имя>";

    /// <inheritdoc/>
    public string Summary => "переименовать изображение";

    /// <inheritdoc/>
    public void Execute(AppContext context, IReadOnlyList<string> args)
    {
        string oldName = Args.Require(args, 0, "старое имя", Usage);
        string newName = Args.Require(args, 1, "новое имя", Usage);

        // Берём настоящее имя: пользователь мог ввести его в другом регистре
        IImage image = context.Workspace.Find(oldName)
            ?? throw new KeyNotFoundException($"Изображение «{oldName}» не найдено. Посмотреть список: list.");
        string actualOldName = image.Name;

        context.Workspace.Rename(actualOldName, newName);
        // История undo/redo хранится по имени фото — переносим её на новое имя
        context.OnRenamed(actualOldName, newName);

        context.Output.WriteLine($"Переименовано: «{actualOldName}» → «{newName}».");
    }
}
