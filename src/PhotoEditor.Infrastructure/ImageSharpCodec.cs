using PhotoEditor.Core.Abstractions;
using PhotoEditor.Core.Model;
using SixLabors.ImageSharp;
using SixLabors.ImageSharp.PixelFormats;

namespace PhotoEditor.Infrastructure;

/// <summary>
/// Чтение и запись файлов изображений через SixLabors.ImageSharp.
/// </summary>
/// <remarks>
/// Паттерн «Адаптер»: переводит картинку ImageSharp в наш <see cref="PixelBuffer"/> и обратно.
/// Ядро (<c>PhotoEditor.Core</c>) ничего не знает про ImageSharp — только про интерфейс
/// <see cref="IImageCodec"/>, поэтому библиотеку можно заменить, не трогая модель.
/// Поддерживаются форматы PNG, JPEG, BMP, GIF и WebP; формат определяется по расширению файла.
/// </remarks>
public sealed class ImageSharpCodec : IImageCodec
{
    private static readonly HashSet<string> SupportedExtensions = new(StringComparer.OrdinalIgnoreCase)
    {
        ".png", ".jpg", ".jpeg", ".bmp", ".gif", ".webp"
    };

    /// <inheritdoc/>
    public PixelBuffer Load(string path)
    {
        ArgumentNullException.ThrowIfNull(path);

        if (!File.Exists(path))
            throw new FileNotFoundException($"Файл «{path}» не найден.", path);

        CheckExtension(path);

        try
        {
            using Image<Rgba32> image = Image.Load<Rgba32>(path);
            return PixelBufferImageConverter.ToPixelBuffer(image);
        }
        catch (UnknownImageFormatException ex)
        {
            throw new InvalidDataException($"Файл «{path}» не является изображением.", ex);
        }
        catch (InvalidImageContentException ex)
        {
            throw new InvalidDataException($"Файл «{path}» повреждён: {ex.Message}", ex);
        }
    }

    /// <inheritdoc/>
    public void Save(PixelBuffer pixels, string path)
    {
        ArgumentNullException.ThrowIfNull(pixels);
        ArgumentNullException.ThrowIfNull(path);

        CheckExtension(path);

        string? directory = Path.GetDirectoryName(Path.GetFullPath(path));
        if (directory is not null)
            Directory.CreateDirectory(directory);

        using Image<Rgba32> image = PixelBufferImageConverter.ToImage(pixels);
        image.Save(path); // кодировщик выбирается по расширению
    }

    private static void CheckExtension(string path)
    {
        string extension = Path.GetExtension(path);
        if (!SupportedExtensions.Contains(extension))
            throw new NotSupportedException(
                $"Формат «{(extension.Length == 0 ? "без расширения" : extension)}» не поддерживается. " +
                $"Поддерживаются: {string.Join(", ", SupportedExtensions)}.");
    }
}
