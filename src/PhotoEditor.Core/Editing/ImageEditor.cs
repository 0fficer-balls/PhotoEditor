using PhotoEditor.Core.Model;

namespace PhotoEditor.Core.Editing;

/// <summary>Редактор одного фото: применяет операции, отменяет и повторяет их.</summary>
/// <remarks>
/// Перед каждой операцией сохраняет снимок пикселей. Отмена возвращает снимок,
/// а не вычисляет обратную операцию: обрезку вычислением не отменить.
/// </remarks>
public sealed class ImageEditor
{
    private readonly Photo _photo;
    private readonly Stack<PixelBuffer> _undo = new();
    private readonly Stack<PixelBuffer> _redo = new();
    private readonly List<string> _history = new();
    private readonly Stack<string> _redoNames = new();

    /// <summary>Создаёт редактор для фото.</summary>
    /// <param name="photo">Фото, которое будем редактировать.</param>
    public ImageEditor(Photo photo)
    {
        ArgumentNullException.ThrowIfNull(photo);
        _photo = photo;
    }

    /// <summary>Фото, которое редактируется.</summary>
    public Photo Photo => _photo;

    /// <summary>Названия применённых операций, от первой к последней.</summary>
    public IReadOnlyList<string> History => _history;

    /// <summary>Есть ли что отменять.</summary>
    public bool CanUndo => _undo.Count > 0;

    /// <summary>Есть ли что повторять.</summary>
    public bool CanRedo => _redo.Count > 0;

    /// <summary>Применяет операцию к фото и запоминает, как было до неё.</summary>
    /// <param name="operation">Операция.</param>
    public void Apply(IImageOperation operation)
    {
        ArgumentNullException.ThrowIfNull(operation);

        var before = _photo.Render();
        var after = operation.Apply(before);

        _undo.Push(before);
        _photo.ReplacePixels(after);
        _history.Add(operation.Name);
        _redo.Clear();
        _redoNames.Clear();
    }

    /// <summary>Отменяет последнюю операцию.</summary>
    /// <exception cref="InvalidOperationException">Отменять нечего.</exception>
    public void Undo()
    {
        if (!CanUndo)
            throw new InvalidOperationException("Нечего отменять.");

        _redo.Push(_photo.Render());
        _photo.ReplacePixels(_undo.Pop());
        _redoNames.Push(_history[^1]);
        _history.RemoveAt(_history.Count - 1);
    }

    /// <summary>Повторяет последнюю отменённую операцию.</summary>
    /// <exception cref="InvalidOperationException">Повторять нечего.</exception>
    public void Redo()
    {
        if (!CanRedo)
            throw new InvalidOperationException("Нечего повторять.");

        _undo.Push(_photo.Render());
        _photo.ReplacePixels(_redo.Pop());
        _history.Add(_redoNames.Pop());
    }
}