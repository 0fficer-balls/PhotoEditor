using PhotoEditor.Core.Abstractions;
using PhotoEditor.Core.Model;

namespace PhotoEditor.Core.Editing;

/// <summary>Добавляет надпись на изображение.</summary>
/// <remarks>Буквы рисует не сама операция, а переданный ей <see cref="ITextRenderer"/>.</remarks>
public sealed class DrawTextOperation : IImageOperation
{
    private readonly ITextRenderer _renderer;
    private readonly string _text;
    private readonly int _x;
    private readonly int _y;
    private readonly Color _color;
    private readonly float _size;

    /// <summary>Создаёт операцию добавления надписи.</summary>
    /// <param name="renderer">Кто рисует буквы.</param>
    /// <param name="text">Текст надписи, не пустой.</param>
    /// <param name="x">Координата левого края текста.</param>
    /// <param name="y">Координата верхнего края текста.</param>
    /// <param name="color">Цвет текста.</param>
    /// <param name="size">Размер шрифта в пикселях, больше нуля.</param>
    public DrawTextOperation(ITextRenderer renderer, string text, int x, int y, Color color, float size)
    {
        ArgumentNullException.ThrowIfNull(renderer);
        ArgumentException.ThrowIfNullOrEmpty(text);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(size);

        _renderer = renderer;
        _text = text;
        _x = x;
        _y = y;
        _color = color;
        _size = size;
    }

    /// <inheritdoc/>
    public string Name => $"Текст «{_text}»";

    /// <inheritdoc/>
    public PixelBuffer Apply(PixelBuffer source)
    {
        ArgumentNullException.ThrowIfNull(source);

        var result = source.Clone();
        _renderer.DrawText(result, _text, _x, _y, _color, _size);
        return result;
    }
}