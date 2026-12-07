using PhotoEditor.Core.Editing;

namespace PhotoEditor.ConsoleApp.Commands;

/// <summary>Команда <c>history</c>: показывает операции, применённые к выбранному фото.</summary>
public sealed class HistoryCommand : ICommand
{
    /// <inheritdoc/>
    public string Name => "history";

    /// <inheritdoc/>
    public string Usage => "history";

    /// <inheritdoc/>
    public string Summary => "история операций выбранного фото";

    /// <inheritdoc/>
    public void Execute(AppContext context, IReadOnlyList<string> args)
    {
        ImageEditor editor = EditCommand.SelectedEditor(context);
        if (editor.History.Count == 0)
        {
            context.Output.WriteLine("История пуста.");
            return;
        }

        for (int i = 0; i < editor.History.Count; i++)
            context.Output.WriteLine($"{i + 1}. {editor.History[i]}");
    }
}
