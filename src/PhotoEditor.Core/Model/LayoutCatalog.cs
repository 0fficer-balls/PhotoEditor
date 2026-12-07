namespace PhotoEditor.Core.Model;
/// <summary>
/// Справочник макетов
/// </summary>
public static class LayoutCatalog
{
    /// <summary>
    /// Метод, создает подходящие макеты
    /// </summary>
    /// <param name="count">количество фото</param>
    /// <returns>список макетов</returns>
    /// <exception cref="ArgumentOutOfRangeException"> count меньше либо равно нулю</exception>
    public static IReadOnlyList<ICollageLayout> ForCount(int count)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(count);
        var layouts = new List<ICollageLayout>();

        layouts.Add(new RowLayout(count));
        if (count >= 2)
            layouts.Add(new FeaturedLayout(count - 1));

        for (int rows = 2; rows <= count; rows++)
        {
            if (count % rows == 0)
            {
                int columns = count / rows;
                if (columns >= 2)
                    layouts.Add(new GridLayout(rows, columns));
            }
        }

        return layouts;
    }

    /// <summary>
    /// Определение макета по id
    /// </summary>
    /// <param name="id">id</param>
    /// <returns>макет</returns>
    /// <exception cref="FormatException">Неизвестный макет</exception>
    public static ICollageLayout Parse(string id)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(id);
        string[] parts = id.Split(':');

        if (parts.Length != 2)
            throw new FormatException($"Неверный формат макета: {id}");

        switch (parts[0])
        {
            case "row":
                return new RowLayout(ParseNumber(parts[1], id));
            case "featured":
                return new FeaturedLayout(ParseNumber(parts[1], id));
            case "grid":
                string[] grid = parts[1].Split("x");
                if (grid.Length != 2)
                    throw new FormatException($"Неверный формат макета: {id}");
                return new GridLayout(ParseNumber(grid[0], id), ParseNumber(grid[1], id));
            default:
                throw new FormatException($"Неизвестный макет: {id}");
        }
    }

    private static int ParseNumber(string text, string id)
    {
        if (!int.TryParse(text, out int number))
            throw new FormatException($"Неверное число в макете: {id}");
        return number;
    }
}
