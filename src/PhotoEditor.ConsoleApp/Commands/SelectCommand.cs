namespace PhotoEditor.ConsoleApp.Commands;

/// <summary>
/// Команда <c>select</c>: выбирает изображение, к которому применяются команды редактирования.
/// </summary>
public sealed class SelectCommand : ICommand
{
    /// <inheritdoc/>
    public string Name => "select";

    /// <inheritdoc/>
    public string Usage => "select <имя>";

    /// <inheritdoc/>
    public string Summary => "выбрать изображение для редактирования";

    /// <inheritdoc/>
    public void Execute(AppContext context, IReadOnlyList<string> args)
    {
        string name = Args.Require(args, 0, "имя", Usage);

        context.Selected = context.Workspace.Find(name)
            ?? throw new KeyNotFoundException($"Изображение «{name}» не найдено. Посмотреть список: list.");

        context.Output.WriteLine($"Выбрано «{context.Selected.Name}».");
    }
}
