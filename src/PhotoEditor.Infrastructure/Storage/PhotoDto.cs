namespace PhotoEditor.Infrastructure.Storage;

/// <summary>
/// Фотография в файле проекта: имя и относительный путь к PNG с пикселями.
/// </summary>
public sealed class PhotoDto
{
    /// <summary>Имя фото в рабочей области.</summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>Путь к PNG относительно папки проекта, например <c>images/cat.png</c>.</summary>
    public string File { get; set; } = string.Empty;
}
