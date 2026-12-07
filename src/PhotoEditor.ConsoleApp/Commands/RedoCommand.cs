using PhotoEditor.Core.Editing;

namespace PhotoEditor.ConsoleApp.Commands;

/// <summary>Команда <c>redo</c>: повторяет последнюю отменённую операцию.</summary>
public sealed class RedoCommand : ICommand
{
    /// <inheritdoc/>
    public string Name => "redo";

    /// <inheritdoc/>
    public string Usage => "redo";

    /// <inheritdoc/>
    public string Summary => "повторить отменённую операцию";

    /// <inheritdoc/>
    public void Execute(AppContext context, IReadOnlyList<string> args)
    {
        ImageEditor editor = EditCommand.SelectedEditor(context);
        editor.Redo();
        context.Output.WriteLine($"Повторено: {editor.History[^1]}.");
    }
}
