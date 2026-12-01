namespace PhotoEditor.Core.Model;

/// <summary>
/// Макет коллажа: решает, как разрезать холст на места (слоты) для фотографий.
/// </summary>
/// <remarks>
/// Паттерн «Стратегия»: коллаж не знает, как раскладывать фото, и поручает это макету.
/// Чтобы добавить новый макет, достаточно написать ещё один класс, реализующий этот интерфейс.
/// </remarks>
public interface ICollageLayout
{
    /// <summary>
    /// Строковый идентификатор макета вместе с параметрами, например <c>"row:3"</c> или <c>"grid:2x2"</c>.
    /// </summary>
    /// <remarks>
    /// По нему макет сохраняется в файл проекта и восстанавливается при загрузке.
    /// </remarks>
    string Id { get; }

    /// <summary>Сколько фото помещается в макет.</summary>
    int SlotCount { get; }

    /// <summary>
    /// Разрезает холст заданного размера на слоты.
    /// </summary>
    /// <param name="width">Ширина холста коллажа, больше нуля.</param>
    /// <param name="height">Высота холста коллажа, больше нуля.</param>
    /// <returns>
    /// Ровно <see cref="SlotCount"/> прямоугольников. Они не пересекаются и не выходят за пределы холста.
    /// </returns>
    /// <exception cref="ArgumentOutOfRangeException">Ширина или высота меньше либо равна нулю.</exception>
    IReadOnlyList<Rect> GetSlots(int width, int height);
}
