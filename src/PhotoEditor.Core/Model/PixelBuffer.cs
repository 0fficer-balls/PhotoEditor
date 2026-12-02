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
    private readonly Color[,] _pixels; //Пиксели

    /// <summary>
    /// Создаёт буфер заданного размера. Все пиксели изначально прозрачные: <c>Color(0, 0, 0, 0)</c>.
    /// </summary>
    /// <param name="width">Ширина в пикселях, больше нуля.</param>
    /// <param name="height">Высота в пикселях, больше нуля.</param>
    /// <exception cref="ArgumentOutOfRangeException">Ширина или высота меньше либо равна нулю.</exception>
    public PixelBuffer(int width, int height)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(width);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(height);

        _pixels = new Color[width, height];
    }

    private PixelBuffer(Color[,] pixels)
    {
        _pixels = pixels;
    }


    /// <summary>Ширина в пикселях.</summary>
    public int Width => _pixels.GetLength(0);

    /// <summary>Высота в пикселях.</summary>
    public int Height => _pixels.GetLength(1);

    /// <summary>Возвращает цвет пикселя.</summary>
    /// <param name="x">Номер столбца, от 0 до <see cref="Width"/> − 1.</param>
    /// <param name="y">Номер строки, от 0 до <see cref="Height"/> − 1.</param>
    /// <exception cref="ArgumentOutOfRangeException">Координаты за пределами буфера.</exception>
    public Color GetPixel(int x, int y)
    {
        EnsureInBounds(x, y);
        return _pixels[x, y];
    }

    /// <summary>Записывает цвет пикселя.</summary>
    /// <param name="x">Номер столбца, от 0 до <see cref="Width"/> − 1.</param>
    /// <param name="y">Номер строки, от 0 до <see cref="Height"/> − 1.</param>
    /// <param name="color">Новый цвет.</param>
    /// <exception cref="ArgumentOutOfRangeException">Координаты за пределами буфера.</exception>
    public void SetPixel(int x, int y, Color color)
    {
        EnsureInBounds(x, y);
        _pixels[x, y] = color;
    }

    /// <summary>
    /// Создаёт полную независимую копию: изменения в копии не затрагивают оригинал.
    /// </summary>
    public PixelBuffer Clone() => new PixelBuffer((Color[,])_pixels.Clone());
    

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
    public PixelBuffer Resize(int width, int height)
    {
        PixelBuffer buffer = new PixelBuffer(width, height);
        for (int x = 0; x < width; x++)
        {
            for (int y = 0; y < height; y++)
            {
                int srcX = x * Width / width;
                int srcY = y * Height / height;
                buffer._pixels[x, y] = _pixels[srcX, srcY];
            }
        }
        return buffer;
    }


    //Проверка на то, что заданные координаты находятся в пределах фотографии
    private void EnsureInBounds(int x, int y)
    {
        if (x < 0 || x >= Width) throw new ArgumentOutOfRangeException(nameof(x), "x за пределами изображения");
        if (y < 0 || y >= Height) throw new ArgumentOutOfRangeException(nameof(y), "y за пределами изображения");
    }


}
