namespace PhotoEditor.Core.Model;
/// <summary>
/// Коллаж: одно большое и несколько маленьких фотографии
/// </summary>
public sealed class FeaturedLayout : ICollageLayout
{
    private readonly int _smallCount;

    /// <summary>
    /// Конструктор класса FeaturedLayout
    /// </summary>
    /// <param name="smallCount">Число маленьких фото, больше нуля</param>
    /// /// <exception cref="ArgumentOutOfRangeException">Число меньше либо равно нулю.</exception>
    public FeaturedLayout(int smallCount)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(smallCount);
        _smallCount = smallCount;
    }

    ///<inheritdoc/>
    public int SlotCount => _smallCount + 1;

    ///<inheritdoc/>
    public string Id => $"featured:{_smallCount}";

    ///<inheritdoc/>
    public IReadOnlyList<Rect> GetSlots(int width,  int height)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(width);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(height);
        var slots = new List<Rect>();
        int split = 2 * width / 3;                      // граница между большим и маленькими
        slots.Add(new Rect(0, 0, split, height));       // большой слот

        for (int i = 0; i < _smallCount; i++)
        {
            int top = i * height / _smallCount;
            int bottom = (i+1) * height / _smallCount;
            slots.Add(new Rect(split, top, width - split, bottom - top));
        }
        return slots;
    }
}
