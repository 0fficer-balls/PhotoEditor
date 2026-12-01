namespace PhotoEditor.Core.Model;

/// <summary>
/// Пиксели изображения: прямоугольная сетка цветов размером <see cref="Width"/> × <see cref="Height"/>.
/// </summary>
/// <remarks>
/// Координата (0, 0) — левый верхний угол. X растёт вправо, Y растёт вниз.
/// Все методы, которые меняют размер или делают копию, возвращают новый буфер и не трогают текущий.
/// </remarks>
public sealed class PixelBuffer
{
    /// <summary>
    /// Создаёт буфер заданного размера. Все пиксели изначально прозрачные: <c>Color(0, 0, 0, 0)</c>.
    /// </summary>
    /// <param name="width">Ширина в пикселях, больше нуля.</param>
    /// <param name="height">Высота в пикселях, больше нуля.</param>
    /// <exception cref="ArgumentOutOfRangeException">Ширина или высота меньше либо равна нулю.</exception>
    public PixelBuffer(int width, int height)
    {
        throw new NotImplementedException();
    }

    /// <summary>Ширина в пикселях.</summary>
    public int Width => throw new NotImplementedException();

    /// <summary>Высота в пикселях.</summary>
    public int Height => throw new NotImplementedException();

    /// <summary>Возвращает цвет пикселя.</summary>
    /// <param name="x">Номер столбца, от 0 до <see cref="Width"/> − 1.</param>
    /// <param name="y">Номер строки, от 0 до <see cref="Height"/> − 1.</param>
    /// <exception cref="ArgumentOutOfRangeException">Координаты за пределами буфера.</exception>
    public Color GetPixel(int x, int y) => throw new NotImplementedException();

    /// <summary>Записывает цвет пикселя.</summary>
    /// <param name="x">Номер столбца, от 0 до <see cref="Width"/> − 1.</param>
    /// <param name="y">Номер строки, от 0 до <see cref="Height"/> − 1.</param>
    /// <param name="color">Новый цвет.</param>
    /// <exception cref="ArgumentOutOfRangeException">Координаты за пределами буфера.</exception>
    public void SetPixel(int x, int y, Color color) => throw new NotImplementedException();

    /// <summary>
    /// Создаёт полную независимую копию: изменения в копии не затрагивают оригинал.
    /// </summary>
    public PixelBuffer Clone() => throw new NotImplementedException();

    /// <summary>
    /// Создаёт новый буфер другого размера методом ближайшего соседа.
    /// </summary>
    /// <remarks>
    /// Для каждого пикселя нового буфера берётся ближайший по положению пиксель исходного.
    /// Исходный буфер не меняется.
    /// </remarks>
    /// <param name="width">Новая ширина, больше нуля.</param>
    /// <param name="height">Новая высота, больше нуля.</param>
    /// <exception cref="ArgumentOutOfRangeException">Ширина или высота меньше либо равна нулю.</exception>
    public PixelBuffer Resize(int width, int height) => throw new NotImplementedException();
}
