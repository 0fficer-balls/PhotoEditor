using PhotoEditor.Core.Model;

namespace PhotoEditor.Core.Abstractions;

/// <summary>
/// Рисование текста поверх пикселей.
/// </summary>
/// <remarks>
/// Нужен операции добавления надписи. Рисовать буквы вручную слишком сложно,
/// поэтому это делает графическая библиотека в проекте Infrastructure, а ядро знает только интерфейс.
/// </remarks>
public interface ITextRenderer
{
    /// <summary>
    /// Рисует текст прямо в переданный буфер.
    /// </summary>
    /// <remarks>
    /// В отличие от операций, этот метод изменяет <paramref name="target"/>.
    /// Если исходные пиксели нужно сохранить, вызывающий передаёт копию.
    /// Часть текста, которая не помещается в буфер, обрезается.
    /// </remarks>
    /// <param name="target">Буфер, на котором рисуется текст.</param>
    /// <param name="text">Текст надписи.</param>
    /// <param name="x">Координата левого края текста.</param>
    /// <param name="y">Координата верхнего края текста.</param>
    /// <param name="color">Цвет текста.</param>
    /// <param name="size">Размер шрифта в пикселях, больше нуля.</param>
    void DrawText(PixelBuffer target, string text, int x, int y, Color color, float size);
}
