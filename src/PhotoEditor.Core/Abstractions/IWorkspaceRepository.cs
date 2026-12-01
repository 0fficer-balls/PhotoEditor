using PhotoEditor.Core.Model;

namespace PhotoEditor.Core.Abstractions;

/// <summary>
/// Сохранение и загрузка всего состояния программы.
/// </summary>
/// <remarks>
/// Позволяет закрыть программу и при следующем запуске продолжить с того же места.
/// Реализация находится в проекте Infrastructure.
/// </remarks>
public interface IWorkspaceRepository
{
    /// <summary>Сохраняет все изображения и коллажи в папку проекта.</summary>
    /// <param name="workspace">Что сохранить.</param>
    /// <param name="folder">Папка проекта. Создаётся, если её нет.</param>
    void Save(Workspace workspace, string folder);

    /// <summary>Загружает состояние из папки проекта.</summary>
    /// <param name="folder">Папка проекта.</param>
    /// <returns>Восстановленный набор изображений.</returns>
    /// <exception cref="DirectoryNotFoundException">Папки нет.</exception>
    /// <exception cref="InvalidDataException">Файлы проекта повреждены.</exception>
    Workspace Load(string folder);
}
