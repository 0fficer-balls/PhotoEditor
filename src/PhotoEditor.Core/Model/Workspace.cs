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
    /// <summary>
    /// Все изображения в порядке добавления. Только для чтения: изменять набор можно
    /// только через методы этого класса, чтобы правила нельзя было обойти.
    /// </summary>
    public IReadOnlyList<IImage> Images => throw new NotImplementedException();

    /// <summary>Добавляет изображение.</summary>
    /// <param name="image">Новое изображение.</param>
    /// <exception cref="ArgumentNullException"><paramref name="image"/> равен null.</exception>
    /// <exception cref="ArgumentException">Изображение с таким именем уже есть.</exception>
    public void Add(IImage image) => throw new NotImplementedException();

    /// <summary>Удаляет изображение по имени.</summary>
    /// <param name="name">Имя удаляемого изображения.</param>
    /// <exception cref="KeyNotFoundException">Изображения с таким именем нет.</exception>
    /// <exception cref="InvalidOperationException">
    /// Изображение используется в коллаже. Текст исключения называет этот коллаж.
    /// </exception>
    public void Remove(string name) => throw new NotImplementedException();

    /// <summary>Переименовывает изображение с проверкой уникальности нового имени.</summary>
    /// <param name="oldName">Текущее имя.</param>
    /// <param name="newName">Новое имя, не пустое.</param>
    /// <exception cref="KeyNotFoundException">Изображения с именем <paramref name="oldName"/> нет.</exception>
    /// <exception cref="ArgumentException">Новое имя пустое или уже занято.</exception>
    public void Rename(string oldName, string newName) => throw new NotImplementedException();

    /// <summary>Ищет изображение по имени без учёта регистра.</summary>
    /// <param name="name">Имя для поиска.</param>
    /// <returns>Найденное изображение или <see langword="null"/>, если такого нет.</returns>
    public IImage? Find(string name) => throw new NotImplementedException();
}
