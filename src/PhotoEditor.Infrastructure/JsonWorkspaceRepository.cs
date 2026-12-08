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
/// не зависят от формата хранения. Коллажи хранятся как ссылки на имена изображений:
/// при загрузке сначала создаются все изображения, потом коллажи связываются по именам —
/// так работают и вложенные коллажи. История отмены между запусками не сохраняется
/// (зафиксированное решение команды).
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
            else if (image is Collage collage)
            {
                // Коллаж хранит не пиксели, а структуру: размеры, макет и имена изображений в слотах.
                // Свободные слоты (их ещё не заполнили) записываются как null.
                dto.Collages.Add(new CollageDto
                {
                    Name = collage.Name,
                    Width = collage.Width,
                    Height = collage.Height,
                    LayoutId = collage.Layout.Id,
                    Background = FormatColor(collage.Background),
                    Slots = Enumerable.Range(0, collage.Layout.SlotCount)
                        .Select(i => i < collage.Items.Count ? collage.Items[i].Name : null)
                        .ToList(),
                });
            }
            else
            {
                throw new NotSupportedException(
                    $"Неизвестный тип изображения «{image.Name}»: {image.GetType().Name}.");
            }
        }

        string json = JsonSerializer.Serialize(dto, JsonOptions);
        File.WriteAllText(Path.Combine(folder, ProjectFileName), json);
    }

    /// <inheritdoc/>
    /// <exception cref="DirectoryNotFoundException">Папка проекта не найдена.</exception>
    /// <exception cref="InvalidDataException">Файл project.json отсутствует, повреждён или противоречив.</exception>
    /// <exception cref="FormatException">PNG фотографии повреждён или имеет неподдерживаемый формат.</exception>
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

        // Двухпроходная загрузка коллажей: сначала создаём все коллажи пустыми
        // (чтобы они попали в рабочую область), потом наполняем слоты по именам.
        // Благодаря этому коллаж может ссылаться на коллаж, идущий позже в файле.
        var collages = new List<(Collage Model, CollageDto Dto)>();
        foreach (CollageDto c in dto.Collages)
        {
            if (string.IsNullOrWhiteSpace(c.Name) || string.IsNullOrWhiteSpace(c.LayoutId))
                throw new InvalidDataException(
                    $"Файл {ProjectFileName} повреждён: у коллажа пустое имя или макет.");

            ICollageLayout layout;
            try
            {
                layout = LayoutCatalog.Parse(c.LayoutId);
            }
            catch (FormatException ex)
            {
                throw new InvalidDataException($"Файл {ProjectFileName} повреждён: {ex.Message}", ex);
            }

            if (c.Slots.Count > layout.SlotCount)
                throw new InvalidDataException(
                    $"Файл {ProjectFileName} повреждён: у коллажа «{c.Name}» слотов {c.Slots.Count}, " +
                    $"а макет {c.LayoutId} вмещает {layout.SlotCount}.");

            var collage = new Collage(c.Name, c.Width, c.Height, layout) { Background = ParseColor(c.Background) };
            workspace.Add(collage);
            collages.Add((collage, c));
        }

        foreach ((Collage collage, CollageDto c) in collages)
        {
            foreach (string? slotName in c.Slots)
            {
                if (slotName is null)
                    continue;

                IImage item = workspace.Find(slotName)
                    ?? throw new InvalidDataException(
                        $"Файл {ProjectFileName} повреждён: коллаж «{collage.Name}» ссылается " +
                        $"на несуществующее изображение «{slotName}».");
                collage.Add(item);
            }
        }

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

    // Цвет фона коллажа хранится текстом вида #RRGGBBAA: читается человеком
    // и не зависит от того, как сериализатор записал бы структуру Color.
    private static string FormatColor(Color color) => $"#{color.R:X2}{color.G:X2}{color.B:X2}{color.A:X2}";

    private static Color ParseColor(string hex)
    {
        string digits = (hex ?? string.Empty).TrimStart('#');
        if (digits.Length != 8 ||
            !uint.TryParse(digits, System.Globalization.NumberStyles.HexNumber, null, out uint value))
        {
            throw new InvalidDataException(
                $"Файл {ProjectFileName} повреждён: цвет «{hex}» не в формате #RRGGBBAA.");
        }

        return new Color((byte)(value >> 24), (byte)(value >> 16), (byte)(value >> 8), (byte)value);
    }

    // Имя фото — почти любая строка, поэтому недопустимые для файловой системы
    // символы заменяются на подчёркивание. Путь всё равно хранится в project.json.
    private static string SanitizeFileName(string name)
    {
        var invalid = Path.GetInvalidFileNameChars().ToHashSet();
        return new string(name.Select(c => invalid.Contains(c) ? '_' : c).ToArray());
    }
}
