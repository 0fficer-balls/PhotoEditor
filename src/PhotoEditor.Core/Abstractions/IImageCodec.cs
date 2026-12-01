using PhotoEditor.Core.Model;

namespace PhotoEditor.Core.Abstractions;

/// <summary>
/// Чтение и запись файлов изображений (PNG, JPEG и других).
/// </summary>
/// <remarks>
/// Ядро знает только этот интерфейс и ничего не знает о графической библиотеке.
/// Реализация находится в проекте Infrastructure.
/// </remarks>
public interface IImageCodec
{
    /// <summary>Загружает изображение из файла.</summary>
    /// <param name="path">Путь к файлу. Формат определяется по расширению.</param>
    /// <returns>Пиксели изображения.</returns>
    /// <exception cref="FileNotFoundException">Файла нет.</exception>
    /// <exception cref="NotSupportedException">Формат файла не поддерживается.</exception>
    /// <exception cref="InvalidDataException">Файл повреждён или не является изображением.</exception>
    PixelBuffer Load(string path);

    /// <summary>Сохраняет пиксели в файл. Существующий файл перезаписывается.</summary>
    /// <param name="pixels">Что сохранить.</param>
    /// <param name="path">Путь к файлу. Формат определяется по расширению.</param>
    /// <exception cref="NotSupportedException">Формат файла не поддерживается.</exception>
    void Save(PixelBuffer pixels, string path);
}
