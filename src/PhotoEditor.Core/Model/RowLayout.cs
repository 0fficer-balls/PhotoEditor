namespace PhotoEditor.Core.Model;

/// <summary>
/// Все фото в один ряд: холст делится по ширине на равные части.
/// </summary>
public sealed class RowLayout : ICollageLayout
{
    private readonly int _count;

    /// <summary>Создаёт макет на заданное число фото.</summary>
    /// <param name="count">Число фото, больше нуля.</param>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="count"/> меньше либо равен нулю.</exception>
    public RowLayout(int count)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(count);
        _count = count;
    }

    /// <inheritdoc/>
    public string Id => $"row:{_count}";

    /// <inheritdoc/>
    public int SlotCount => _count;

    /// <inheritdoc/>
    public IReadOnlyList<Rect> GetSlots(int width, int height)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(width);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(height);
        var slots = new List<Rect>();
        for (int i = 0; i < _count; i++)
        {
            int left = i * width/_count;
            int right = (i+1) * width/_count;
            slots.Add(new Rect(left, 0, right -  left, height));
        }
        return slots;
    }
}