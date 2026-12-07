using PhotoEditor.Core.Editing;
using PhotoEditor.Core.Model;

namespace PhotoEditor.ConsoleApp.Commands;

/// <summary>Основа команд, которые применяют операцию к выбранному фото.</summary>
/// <remarks>
/// Template Method: <see cref="Execute"/> находит редактор выбранного фото и применяет операцию,
/// а наследник только создаёт операцию из аргументов в <see cref="CreateOperation"/>.
/// </remarks>
public abstract class EditCommand : ICommand
{
    /// <inheritdoc/>
    public abstract string Name { get; }

    /// <inheritdoc/>
    public abstract string Usage { get; }

    /// <inheritdoc/>
    public abstract string Summary { get; }

    /// <inheritdoc/>
    public void Execute(AppContext context, IReadOnlyList<string> args)
    {
        ImageEditor editor = SelectedEditor(context);
        IImageOperation operation = CreateOperation(context, args);

        editor.Apply(operation);

        context.Output.WriteLine($"{operation.Name}: готово. Размер {editor.Photo.Width}×{editor.Photo.Height}.");
    }

    /// <summary>Создаёт операцию из аргументов команды.</summary>
    /// <param name="context">Состояние сессии (например, для рендерера текста).</param>
    /// <param name="args">Аргументы без имени команды.</param>
    /// <returns>Готовая к применению операция.</returns>
    protected abstract IImageOperation CreateOperation(AppContext context, IReadOnlyList<string> args);

    /// <summary>Редактор выбранного фото.</summary>
    /// <exception cref="InvalidOperationException">Ничего не выбрано или выбран коллаж.</exception>
    internal static ImageEditor SelectedEditor(AppContext context)
    {
        IImage selected = context.Selected
            ?? throw new InvalidOperationException("Сначала выберите изображение: select <имя>.");
        return context.GetEditor(selected.Name);
    }
}
