namespace PhotoEditor.ConsoleApp;

/// <summary>
/// Состояние сессии фоторедактора: рабочая область, выбранное изображение и сервисы.
/// </summary>
/// <remarks>
/// Команды получают этот объект и работают через него, поэтому сами не знают,
/// откуда берутся кодек, репозиторий и рендерер текста.
/// </remarks>
public sealed class AppContext
{
    private readonly Dictionary<string, Core.Editing.ImageEditor> _editors = new(StringComparer.OrdinalIgnoreCase);

    /// <summary>Создаёт состояние сессии.</summary>
    /// <param name="workspace">Рабочая область с изображениями.</param>
    /// <param name="codec">Чтение и запись файлов изображений.</param>
    /// <param name="textRenderer">Рисование текста (нужен команде надписи).</param>
    /// <param name="repository">Сохранение и загрузка проекта.</param>
    /// <param name="projectFolder">Папка текущего проекта.</param>
    /// <param name="output">Куда команды печатают результаты.</param>
    public AppContext(
        Core.Model.Workspace workspace,
        Core.Abstractions.IImageCodec codec,
        Core.Abstractions.ITextRenderer textRenderer,
        Core.Abstractions.IWorkspaceRepository repository,
        string projectFolder,
        TextWriter output)
    {
        ArgumentNullException.ThrowIfNull(workspace);
        ArgumentNullException.ThrowIfNull(codec);
        ArgumentNullException.ThrowIfNull(textRenderer);
        ArgumentNullException.ThrowIfNull(repository);
        ArgumentException.ThrowIfNullOrWhiteSpace(projectFolder);
        ArgumentNullException.ThrowIfNull(output);

        Workspace = workspace;
        Codec = codec;
        TextRenderer = textRenderer;
        Repository = repository;
        ProjectFolder = projectFolder;
        Output = output;
    }

    /// <summary>Рабочая область: все открытые изображения.</summary>
    public Core.Model.Workspace Workspace { get; }

    /// <summary>Кодек файлов изображений.</summary>
    public Core.Abstractions.IImageCodec Codec { get; }

    /// <summary>Рендерер текста.</summary>
    public Core.Abstractions.ITextRenderer TextRenderer { get; }

    /// <summary>Репозиторий проекта.</summary>
    public Core.Abstractions.IWorkspaceRepository Repository { get; }

    /// <summary>Папка, в которую сохраняется проект по <c>save</c> и <c>exit</c>.</summary>
    public string ProjectFolder { get; }

    /// <summary>Куда команды печатают результаты.</summary>
    public TextWriter Output { get; }

    /// <summary>Выбранное изображение, к которому применяются команды редактирования.</summary>
    public Core.Model.IImage? Selected { get; set; }

    /// <summary>Выставляется командой <c>exit</c>: оболочка завершает цикл ввода.</summary>
    public bool ExitRequested { get; set; }

    /// <summary>
    /// Возвращает редактор для фото по имени: по одному <see cref="Core.Editing.ImageEditor"/>
    /// на фото, чтобы история undo/redo жила между командами.
    /// </summary>
    /// <remarks>
    /// Класс называется <c>ImageEditor</c>, а не <c>PhotoEditor</c> (как было на схеме):
    /// имя <c>PhotoEditor</c> совпадает с namespace всего проекта и давало ошибку CS0118
    /// в тестах и консоли. Переименовано участником 2 в PR #8.
    /// </remarks>
    /// <param name="name">Имя фото в рабочей области, без учёта регистра.</param>
    /// <returns>Редактор этого фото.</returns>
    /// <exception cref="KeyNotFoundException">Изображения с таким именем нет.</exception>
    /// <exception cref="InvalidOperationException">Изображение есть, но это не фото (например, коллаж).</exception>
    public Core.Editing.ImageEditor GetEditor(string name)
    {
        ArgumentNullException.ThrowIfNull(name);

        if (Workspace.Find(name) is not Core.Model.Photo photo)
            throw Workspace.Find(name) is null
                ? new KeyNotFoundException($"Изображение «{name}» не найдено.")
                : new InvalidOperationException(
                    $"«{name}» — не фото. Коллаж нельзя редактировать напрямую: сначала flatten.");

        if (!_editors.TryGetValue(photo.Name, out Core.Editing.ImageEditor? editor))
        {
            editor = new Core.Editing.ImageEditor(photo);
            _editors[photo.Name] = editor;
        }
        return editor;
    }

    /// <summary>
    /// Вызывается после переименования изображения, чтобы редактор переехал на новый ключ.
    /// </summary>
    /// <param name="oldName">Прежнее имя.</param>
    /// <param name="newName">Новое имя.</param>
    public void OnRenamed(string oldName, string newName)
    {
        if (_editors.Remove(oldName, out Core.Editing.ImageEditor? editor))
            _editors[newName] = editor;
    }
}
