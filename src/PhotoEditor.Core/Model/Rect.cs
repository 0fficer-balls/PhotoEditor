namespace PhotoEditor.Core.Model;

/// <summary>
/// Прямоугольная область на изображении: слот коллажа или область обрезки.
/// </summary>
/// <remarks>
/// Отсчёт ведётся от левого верхнего угла изображения: X растёт вправо, Y растёт вниз.
/// </remarks>
/// <param name="X">Координата левого края.</param>
/// <param name="Y">Координата верхнего края.</param>
/// <param name="Width">Ширина в пикселях.</param>
/// <param name="Height">Высота в пикселях.</param>
public readonly record struct Rect(int X, int Y, int Width, int Height);
