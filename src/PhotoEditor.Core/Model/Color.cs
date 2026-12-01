namespace PhotoEditor.Core.Model;

/// <summary>
/// Цвет одного пикселя в формате RGBA.
/// </summary>
/// <remarks>
/// Неизменяемая структура: после создания цвет поменять нельзя, можно только создать новый.
/// Координат здесь нет намеренно: координата пикселя — это его индекс в <see cref="PixelBuffer"/>.
/// </remarks>
/// <param name="R">Красный канал, от 0 до 255.</param>
/// <param name="G">Зелёный канал, от 0 до 255.</param>
/// <param name="B">Синий канал, от 0 до 255.</param>
/// <param name="A">Прозрачность: 0 — полностью прозрачный, 255 — непрозрачный.</param>
public readonly record struct Color(byte R, byte G, byte B, byte A = 255);
