namespace PhotoEditor.ConsoleApp;

/// <summary>
/// Оболочка командной строки: находит команду по имени, разбирает аргументы
/// и превращает исключения в понятные сообщения.
/// </summary>
/// <remarks>
/// Программа упасть не должна: любая ожидаемая ошибка (неверные аргументы, нет файла,
/// неизвестный формат) печатается одной строкой, и работа продолжается.
/// </remarks>
public sealed class CommandShell
{
    private readonly Dictionary<string, ICommand> _commands;
    private readonly TextWriter _output;

    /// <summary>Создаёт оболочку.</summary>
    /// <param name="commands">Доступные команды.</param>
    /// <param name="output">Куда печатать результаты и ошибки.</param>
    /// <exception cref="ArgumentNullException">Аргумент равен null.</exception>
    public CommandShell(IEnumerable<ICommand> commands, TextWriter output)
    {
        ArgumentNullException.ThrowIfNull(commands);
        ArgumentNullException.ThrowIfNull(output);

        _output = output;
        _commands = new Dictionary<string, ICommand>(StringComparer.OrdinalIgnoreCase);
        foreach (ICommand command in commands)
            _commands[command.Name] = command;
    }

    /// <summary>Все зарегистрированные команды.</summary>
    public IReadOnlyCollection<ICommand> Commands => _commands.Values;

    /// <summary>Разбирает одну введённую строку и выполняет команду.</summary>
    /// <param name="line">Строка, как её ввёл пользователь, например <c>open cat.jpg кот</c>.</param>
    /// <param name="context">Состояние сессии для команды.</param>
    /// <remarks>
    /// Пустая строка игнорируется. Неизвестная команда подсказывает про <c>help</c>.
    /// Ожидаемые исключения команд ловятся и печатаются; цикл программы продолжается.
    /// </remarks>
    public void ExecuteLine(string line, AppContext context)
    {
        ArgumentNullException.ThrowIfNull(context);

        IReadOnlyList<string> tokens = SplitArguments(line);
        if (tokens.Count == 0)
            return;

        if (!_commands.TryGetValue(tokens[0], out ICommand? command))
        {
            _output.WriteLine($"Неизвестная команда «{tokens[0]}». Введите help, чтобы увидеть список команд.");
            return;
        }

        try
        {
            command.Execute(context, tokens.Skip(1).ToList());
        }
        catch (Exception ex) when (ex is ArgumentException
                                       or InvalidOperationException
                                       or KeyNotFoundException
                                       or NotSupportedException
                                       or IOException
                                       or InvalidDataException
                                       or UnauthorizedAccessException
                                       or FormatException)
        {
            _output.WriteLine($"Ошибка: {ex.Message}");
        }
        catch (NotImplementedException)
        {
            // Заглушка чужого класса (например, Workspace участника 1): команда не сломала программу
            _output.WriteLine("Эта часть ещё не реализована другим участником.");
        }
    }

    /// <summary>
    /// Разбивает строку на аргументы по пробелам; текст в двойных кавычках — один аргумент.
    /// </summary>
    /// <example>
    /// <c>text 5 5 12 "привет мир"</c> даёт пять токенов: имя команды и четыре аргумента.
    /// </example>
    /// <param name="line">Введённая строка.</param>
    /// <returns>Список токенов; пустой для пустой строки.</returns>
    public static IReadOnlyList<string> SplitArguments(string line)
    {
        ArgumentNullException.ThrowIfNull(line);

        var tokens = new List<string>();
        var current = new System.Text.StringBuilder();
        bool inQuotes = false;
        bool hasToken = false;

        foreach (char c in line)
        {
            if (c == '"')
            {
                inQuotes = !inQuotes;
                hasToken = true; // пустые кавычки — тоже аргумент
            }
            else if (char.IsWhiteSpace(c) && !inQuotes)
            {
                if (hasToken)
                {
                    tokens.Add(current.ToString());
                    current.Clear();
                    hasToken = false;
                }
            }
            else
            {
                current.Append(c);
                hasToken = true;
            }
        }

        if (inQuotes)
            throw new FormatException("Незакрытая кавычка в строке аргументов.");

        if (hasToken)
            tokens.Add(current.ToString());

        return tokens;
    }
}
