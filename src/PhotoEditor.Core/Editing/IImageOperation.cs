using PhotoEditor.Core.Model;

namespace PhotoEditor.Core.Editing;

/// <summary>
/// Одна операция редактирования: обрезка, поворот, фильтр, надпись и так далее.
/// </summary>
/// <remarks>
/// Паттерн «Команда»: операция — это объект, который хранит свои параметры
/// (например, область обрезки) и умеет применить себя к пикселям.
/// Поэтому операции можно складывать в историю, показывать списком и тестировать по отдельности.
/// </remarks>
public interface IImageOperation
{
    /// <summary>
    /// Название операции для истории, например <c>"Обрезка 100×80"</c> или <c>"Чёрно-белый"</c>.
    /// </summary>
    string Name { get; }

    /// <summary>
    /// Применяет операцию к пикселям.
    /// </summary>
    /// <param name="source">Исходные пиксели. Операция их не изменяет.</param>
    /// <returns>Новый буфер с результатом. Его размер может отличаться от исходного.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="source"/> равен null.</exception>
    /// <exception cref="ArgumentException">
    /// Операцию нельзя применить к этому изображению, например область обрезки выходит за его границы.
    /// </exception>
    PixelBuffer Apply(PixelBuffer source);
}
