namespace PhotoEditor.Core.Model;
/// <summary>
/// Коллаж сеткой
/// </summary>
public sealed class GridLayout : ICollageLayout
{
    private readonly int _rows;
    private readonly int _columns;
    /// <summary>
    /// Конструктор класса GridLayout
    /// </summary>
    /// <param name="rows">Число строк, больше нуля</param>
    /// <param name="column">Число столбцов, больше нуля</param>
    /// /// <exception cref="ArgumentOutOfRangeException">Число меньше либо равно нулю.</exception>
    public GridLayout(int rows, int column)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(rows);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(column);
        _rows = rows;
        _columns = column;
    }
    /// <inheritdoc/>
    public int SlotCount => _rows * _columns;

    /// <inheritdoc/>
    public string Id => $"grid:{_rows}x{_columns}";

    /// <inheritdoc/>
    public IReadOnlyList<Rect> GetSlots(int width, int height)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(width);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(height);
        var slots = new List<Rect>();
        for (int r = 0; r < _rows; r++)
        {
            int top = r * height / _rows;
            int bottom = (r + 1) * height / _rows;
            for (int c = 0; c < _columns; c++)
            {
                int left = c * width / _columns;
                int right = (c + 1) * width / _columns;
                slots.Add(new Rect(left, top, right - left, bottom - top));
            }
        }
        return slots;
    }
}