namespace PhotoEditor.Infrastructure.Storage;

/// <summary>
/// Коллаж в файле проекта: размеры холста, макет и имена изображений в слотах.
/// </summary>
/// <remarks>
/// Коллаж хранит не пиксели, а ссылки на другие изображения по именам: так при загрузке
/// можно сначала создать все изображения, а потом связать коллажи. Пиксели коллажа
/// вычисляются заново при каждой отрисовке, поэтому сохранять их не нужно.
/// </remarks>
public sealed class CollageDto
{
    /// <summary>Имя коллажа в рабочей области.</summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>Ширина холста коллажа в пикселях.</summary>
    public int Width { get; set; }

    /// <summary>Высота холста коллажа в пикселях.</summary>
    public int Height { get; set; }

    /// <summary>Идентификатор макета, например <c>"grid:2x2"</c>; восстанавливается через <c>LayoutCatalog.Parse</c>.</summary>
    public string LayoutId { get; set; } = string.Empty;

    /// <summary>Цвет фона пустых мест в формате <c>#RRGGBBAA</c>.</summary>
    public string Background { get; set; } = "#FFFFFFFF";

    /// <summary>Имена изображений в слотах по порядку макета; пустой слот — <see langword="null"/>.</summary>
    public List<string?> Slots { get; set; } = [];
}
