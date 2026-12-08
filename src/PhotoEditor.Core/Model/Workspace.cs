using System.Diagnostics.CodeAnalysis;

namespace PhotoEditor.Core.Model;

/// <summary>
/// Все изображения, открытые в программе: фото и коллажи.
/// </summary>
/// <remarks>
/// Следит за двумя правилами: имена не повторяются (без учёта регистра),
/// и нельзя удалить изображение, которое используется в каком-либо коллаже.
/// Именно этот объект сохраняется при выходе из программы и загружается при запуске.
/// </remarks>
public sealed class Workspace
{
    private readonly List<IImage> photos = new List<IImage>();
    /// <summary>
    /// Все изображения в порядке добавления. Только для чтения: изменять набор можно
    /// только через методы этого класса, чтобы правила нельзя было обойти.
    /// </summary>
    public IReadOnlyList<IImage> Images => photos;

    /// <summary>Добавляет изображение.</summary>
    /// <param name="image">Новое изображение.</param>
    /// <exception cref="ArgumentNullException"><paramref name="image"/> равен null.</exception>
    /// <exception cref="ArgumentException">Изображение с таким именем уже есть.</exception>
    public void Add(IImage image) 
    {
        ArgumentNullException.ThrowIfNull(image);
        if (Find(image.Name) != null) throw new ArgumentException($"Изображение с именем {image.Name} уже есть");
        photos.Add(image);
    }

    /// <summary>Удаляет изображение по имени.</summary>
    /// <param name="name">Имя удаляемого изображения.</param>
    /// <exception cref="KeyNotFoundException">Изображения с таким именем нет.</exception>
    /// <exception cref="InvalidOperationException">
    /// Изображение используется в коллаже. Текст исключения называет этот коллаж.
    /// </exception>
    public void Remove(string name) 
    {
        IImage? image = Find(name);
        if (image == null) throw new KeyNotFoundException($"Изображения с именем {name} нет");
        foreach (IImage other in photos)
        {
            if (other is Collage collage && collage.Items.Contains(image))
                throw new InvalidOperationException(
                    $"Нельзя удалить «{image.Name}»: оно используется в коллаже «{collage.Name}».");
        }
        photos.Remove(image);
    }

    /// <summary>Переименовывает изображение с проверкой уникальности нового имени.</summary>
    /// <param name="oldName">Текущее имя.</param>
    /// <param name="newName">Новое имя, не пустое.</param>
    /// <exception cref="KeyNotFoundException">Изображения с именем <paramref name="oldName"/> нет.</exception>
    /// <exception cref="ArgumentException">Новое имя пустое или уже занято.</exception>
    public void Rename(string oldName, string newName) 
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(newName);
        IImage? oldNameImage = Find(oldName);
        IImage? newNameImage = Find(newName);
        if (oldNameImage == null) throw new KeyNotFoundException($"Изображения с именем {oldName} нет");
        if (newNameImage != null && newNameImage != oldNameImage) throw new ArgumentException($"Изображение с именем {newName} уже занято");
        oldNameImage.Name = newName;
    }

    /// <summary>Ищет изображение по имени без учёта регистра.</summary>
    /// <param name="name">Имя для поиска.</param>
    /// <returns>Найденное изображение или <see langword="null"/>, если такого нет.</returns>
    public IImage? Find(string name) 
    {
        foreach (IImage image in photos)
        { 
            if (string.Equals(image.Name, name, StringComparison.OrdinalIgnoreCase)) return image;
        }
        return null;
    } 
}
