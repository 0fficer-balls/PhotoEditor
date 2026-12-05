namespace PhotoEditor.ConsoleApp.Commands;

/// <summary>
/// Команда <c>exit</c>: сохраняет проект и завершает программу.
/// </summary>
public sealed class ExitCommand : ICommand
{
    /// <inheritdoc/>
    public string Name => "exit";

    /// <inheritdoc/>
    public string Usage => "exit";

    /// <inheritdoc/>
    public string Summary => "сохранить проект и выйти";

    /// <inheritdoc/>
    public void Execute(AppContext context, IReadOnlyList<string> args)
    {
        context.Repository.Save(context.Workspace, context.ProjectFolder);
        context.Output.WriteLine($"Проект сохранён в «{context.ProjectFolder}». До встречи!");
        context.ExitRequested = true;
    }
}
