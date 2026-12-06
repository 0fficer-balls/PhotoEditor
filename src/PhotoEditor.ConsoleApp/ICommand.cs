namespace PhotoEditor.ConsoleApp;

/// <summary>
/// Одна команда консольного интерфейса: <c>open</c>, <c>select</c>, <c>export</c> и так далее.
/// </summary>
/// <remarks>
/// Паттерн «Команда» в интерфейсе: каждая команда — отдельный класс,
/// оболочка <see cref="CommandShell"/> находит её по имени и передаёт аргументы.
/// В ЛР4 консоль заменяется графическим интерфейсом целиком, а команды легко
/// привязываются к кнопкам, потому что не зависят от консоли напрямую.
/// </remarks>
public interface ICommand
{
    /// <summary>Имя команды, по которому её вызывают, например <c>"open"</c>.</summary>
    string Name { get; }

    /// <summary>Формат вызова для подсказки, например <c>"open &lt;путь&gt; [имя]"</c>.</summary>
    string Usage { get; }

    /// <summary>Одна строка о том, что делает команда (для <c>help</c>).</summary>
    string Summary { get; }

    /// <summary>Выполняет команду.</summary>
    /// <param name="context">Состояние сессии: рабочая область, сервисы, выбранное изображение.</param>
    /// <param name="args">Аргументы без имени команды.</param>
    /// <remarks>
    /// Ошибки сообщаются исключениями (<see cref="ArgumentException"/>,
    /// <see cref="InvalidOperationException"/> и т. п.) — оболочка их ловит и печатает текст.
    /// </remarks>
    void Execute(AppContext context, IReadOnlyList<string> args);
}
