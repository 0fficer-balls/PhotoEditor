namespace PhotoEditor.Core.Model;

/// <summary>
/// Всё, что можно отрисовать в пиксели: фотография или коллаж.
/// </summary>
/// <remarks>
/// Благодаря этому интерфейсу коллаж может содержать и фото, и другие коллажи,
/// не различая их: ему достаточно уметь вызвать <see cref="Render"/>.
/// </remarks>
public interface IImage
{
    /// <summary>Имя изображения, уникальное в пределах <c>Workspace</c>.</summary>
    /// <exception cref="ArgumentException">При записи пустого имени.</exception>
    string Name { get; set; }

    /// <summary>Ширина в пикселях.</summary>
    int Width { get; }

    /// <summary>Высота в пикселях.</summary>
    int Height { get; }

    /// <summary>
    /// Отрисовывает изображение в новый буфер.
    /// </summary>
    /// <returns>
    /// Всегда новая копия: изменения в ней не затрагивают само изображение.
    /// </returns>
    PixelBuffer Render();
}
