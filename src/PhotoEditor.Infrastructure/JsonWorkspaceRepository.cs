using System.Text.Json;
using PhotoEditor.Core.Abstractions;
using PhotoEditor.Core.Model;
using PhotoEditor.Infrastructure.Storage;

namespace PhotoEditor.Infrastructure;

/// <summary>
/// Сохраняет и загружает рабочую область как папку проекта:
/// <c>project.json</c> со структурой плюс папка <c>images/</c> с PNG каждого фото.
/// </summary>
/// <remarks>
/// Сериализация идёт через DTO (<see cref="WorkspaceDto"/>), поэтому классы модели
/// не зависят от формата хранения. При загрузке сначала создаются все изображения,
/// потом связываются коллажи по именам — так работают и вложенные коллажи.
/// История отмены между запусками не сохраняется (зафиксированное решение команды).
/// </remarks>
public sealed class JsonWorkspaceRepository : IWorkspaceRepository
{
    private const string ProjectFileName = "project.json";
    private const string ImagesFolderName = "images";

    private static readonly JsonSerializerOptions JsonOptions = new() { WriteIndented = true };

    private readonly IImageCodec _codec;

    /// <summary>Создаёт репозиторий.</summary>
    /// <param name="codec">Кодек, которым пиксели фото пишутся в PNG и читаются обратно.</param>
    /// <exception cref="ArgumentNullException"><paramref name="codec"/> равен null.</exception>
    public JsonWorkspaceRepository(IImageCodec codec)
    {
        ArgumentNullException.ThrowIfNull(codec);
        _codec = codec;
    }

    /// <inheritdoc/>
    /// <exception cref="NotSupportedException">
    /// В рабочей области есть коллаж: их сериализация появится после реализации
    /// класса <c>Collage</c> участником 1.
    /// </exception>
    public void Save(Workspace workspace, string folder)
    {
        ArgumentNullException.ThrowIfNull(workspace);
        ArgumentNullException.ThrowIfNull(folder);

        Directory.CreateDirectory(folder);
        string imagesFolder = Path.Combine(folder, ImagesFolderName);
        Directory.CreateDirectory(imagesFolder);

        var dto = new WorkspaceDto();
        foreach (IImage image in workspace.Images)
        {
            if (image is Photo photo)
            {
                string fileName = SanitizeFileName(photo.Name) + ".png";
                string relativePath = Path.Combine(ImagesFolderName, fileName);
                _codec.Save(photo.Render(), Path.Combine(folder, relativePath));
                dto.Photos.Add(new PhotoDto { Name = photo.Name, File = relativePath });
            }
            else
            {
                throw new NotSupportedException(
                    $"Сохранение коллажа «{image.Name}» пока не поддерживается: " +
                    "ждём реализацию класса Collage от участника 1.");
            }
        }

        string json = JsonSerializer.Serialize(dto, JsonOptions);
        File.WriteAllText(Path.Combine(folder, ProjectFileName), json);
    }

    /// <inheritdoc/>
    /// <exception cref="NotSupportedException">
    /// В проекте есть коллажи: их загрузка появится после реализации
    /// классов <c>Collage</c> и <c>LayoutCatalog</c> участником 1.
    /// </exception>
    public Workspace Load(string folder)
    {
        ArgumentNullException.ThrowIfNull(folder);

        if (!Directory.Exists(folder))
            throw new DirectoryNotFoundException($"Папка проекта «{folder}» не найдена.");

        string projectFile = Path.Combine(folder, ProjectFileName);
        if (!File.Exists(projectFile))
            throw new InvalidDataException($"В папке «{folder}» нет файла {ProjectFileName}: это не проект фоторедактора.");

        WorkspaceDto dto = ReadProjectFile(projectFile);

        var workspace = new Workspace();
        foreach (PhotoDto photo in dto.Photos)
        {
            if (string.IsNullOrWhiteSpace(photo.Name) || string.IsNullOrWhiteSpace(photo.File))
                throw new InvalidDataException($"Файл {ProjectFileName} повреждён: у фотографии пустое имя или путь.");

            PixelBuffer pixels = _codec.Load(Path.Combine(folder, photo.File));
            workspace.Add(new Photo(photo.Name, pixels));
        }

        if (dto.Collages.Count > 0)
            throw new NotSupportedException(
                "В проекте есть коллажи, но их загрузка пока не поддерживается: " +
                "ждём реализацию классов Collage и LayoutCatalog от участника 1.");

        return workspace;
    }

    private static WorkspaceDto ReadProjectFile(string projectFile)
    {
        string json = File.ReadAllText(projectFile);
        try
        {
            return JsonSerializer.Deserialize<WorkspaceDto>(json)
                ?? throw new InvalidDataException($"Файл {ProjectFileName} пуст или не содержит проект.");
        }
        catch (JsonException ex)
        {
            throw new InvalidDataException(
                $"Файл {ProjectFileName} повреждён и не читается: {ex.Message}", ex);
        }
    }

    // Имя фото — почти любая строка, поэтому недопустимые для файловой системы
    // символы заменяются на подчёркивание. Путь всё равно хранится в project.json.
    private static string SanitizeFileName(string name)
    {
        var invalid = Path.GetInvalidFileNameChars().ToHashSet();
        return new string(name.Select(c => invalid.Contains(c) ? '_' : c).ToArray());
    }
}
