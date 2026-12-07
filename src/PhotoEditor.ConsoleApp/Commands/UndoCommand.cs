using PhotoEditor.Core.Editing;

namespace PhotoEditor.ConsoleApp.Commands;

/// <summary>Команда <c>undo</c>: отменяет последнюю операцию над выбранным фото.</summary>
public sealed class UndoCommand : ICommand
{
    /// <inheritdoc/>
    public string Name => "undo";

    /// <inheritdoc/>
    public string Usage => "undo";

    /// <inheritdoc/>
    public string Summary => "отменить последнюю операцию";

    /// <inheritdoc/>
    public void Execute(AppContext context, IReadOnlyList<string> args)
    {
        ImageEditor editor = EditCommand.SelectedEditor(context);
        if (!editor.CanUndo)
            throw new InvalidOperationException("Отменять нечего.");

        string undone = editor.History[^1];
        editor.Undo();
        context.Output.WriteLine($"Отменено: {undone}.");
    }
}
