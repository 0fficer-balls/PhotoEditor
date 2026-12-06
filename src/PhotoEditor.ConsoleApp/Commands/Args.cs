namespace PhotoEditor.ConsoleApp.Commands;

/// <summary>Помощник для разбора аргументов команд с понятными сообщениями об ошибках.</summary>
internal static class Args
{
    /// <summary>Проверяет, что аргументов достаточно, и возвращает аргумент с номером <paramref name="index"/>.</summary>
    /// <exception cref="ArgumentException">Аргумента нет: сообщение содержит формат вызова.</exception>
    public static string Require(IReadOnlyList<string> args, int index, string name, string usage)
    {
        if (index >= args.Count)
            throw new ArgumentException($"Не хватает аргумента <{name}>. Формат: {usage}");
        return args[index];
    }

    /// <summary>Разбирает целое число.</summary>
    /// <exception cref="ArgumentException">Не число: сообщение содержит формат вызова.</exception>
    public static int RequireInt(IReadOnlyList<string> args, int index, string name, string usage)
    {
        string value = Require(args, index, name, usage);
        if (!int.TryParse(value, out int result))
            throw new ArgumentException($"«{value}» — не целое число. Формат: {usage}");
        return result;
    }
}
