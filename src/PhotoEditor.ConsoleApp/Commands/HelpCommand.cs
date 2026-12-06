namespace PhotoEditor.ConsoleApp.Commands;

/// <summary>Команда <c>help</c>: печатает список всех команд с форматом вызова.</summary>
public sealed class HelpCommand : ICommand
{
    private readonly IReadOnlyCollection<ICommand> _commands;

    /// <summary>Создаёт команду подсказки.</summary>
    /// <param name="commands">Список команд оболочки (та же коллекция, что передаётся в <see cref="CommandShell"/>).</param>
    public HelpCommand(IReadOnlyCollection<ICommand> commands)
    {
        ArgumentNullException.ThrowIfNull(commands);
        _commands = commands;
    }

    /// <inheritdoc/>
    public string Name => "help";

    /// <inheritdoc/>
    public string Usage => "help";

    /// <inheritdoc/>
    public string Summary => "показать эту подсказку";

    /// <inheritdoc/>
    public void Execute(AppContext context, IReadOnlyList<string> args)
    {
        context.Output.WriteLine("Команды:");
        foreach (ICommand command in _commands.OrderBy(c => c.Name))
            context.Output.WriteLine($"  {command.Usage,-34} {command.Summary}");
    }
}
