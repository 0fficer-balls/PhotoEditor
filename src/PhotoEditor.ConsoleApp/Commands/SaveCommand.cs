namespace PhotoEditor.ConsoleApp.Commands;

/// <summary>
/// Команда <c>save</c>: сохраняет весь проект (рабочую область) в папку проекта.
/// </summary>
public sealed class SaveCommand : ICommand
{
    /// <inheritdoc/>
    public string Name => "save";

    /// <inheritdoc/>
    public string Usage => "save";

    /// <inheritdoc/>
    public string Summary => "сохранить проект (project.json + PNG фото)";

    /// <inheritdoc/>
    public void Execute(AppContext context, IReadOnlyList<string> args)
    {
        context.Repository.Save(context.Workspace, context.ProjectFolder);
        context.Output.WriteLine($"Проект сохранён в «{context.ProjectFolder}».");
    }
}
