namespace PhotoEditor.Infrastructure.Storage;

/// <summary>
/// Формат файла <c>project.json</c>: корень сохранённого проекта.
/// </summary>
/// <remarks>
/// DTO существуют отдельно от классов модели, чтобы модель не зависела от формата хранения:
/// поля здесь — простые сериализуемые типы, понятные System.Text.Json.
/// </remarks>
public sealed class WorkspaceDto
{
    /// <summary>Сохранённые фотографии.</summary>
    public List<PhotoDto> Photos { get; set; } = [];

    /// <summary>Сохранённые коллажи. Заполняется после появления класса <c>Collage</c> у участника 1.</summary>
    public List<CollageDto> Collages { get; set; } = [];
}
