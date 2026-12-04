using PhotoEditor.Core.Model;
using SixLabors.ImageSharp;
using SixLabors.ImageSharp.PixelFormats;
using ModelColor = PhotoEditor.Core.Model.Color;

namespace PhotoEditor.Infrastructure;

/// <summary>
/// Перевод пикселей между нашим <see cref="PixelBuffer"/> и картинкой ImageSharp.
/// </summary>
/// <remarks>
/// Общий помощник для кодека и рендерера текста, чтобы не дублировать
/// двойной цикл копирования пикселей.
/// </remarks>
internal static class PixelBufferImageConverter
{
    /// <summary>Собирает <see cref="PixelBuffer"/> из картинки ImageSharp.</summary>
    public static PixelBuffer ToPixelBuffer(Image<Rgba32> image)
    {
        var buffer = new PixelBuffer(image.Width, image.Height);
        var pixels = new Rgba32[image.Width * image.Height];
        image.CopyPixelDataTo(pixels); // построчно: индекс = y * width + x

        for (int y = 0; y < image.Height; y++)
            for (int x = 0; x < image.Width; x++)
            {
                Rgba32 p = pixels[y * image.Width + x];
                buffer.SetPixel(x, y, new ModelColor(p.R, p.G, p.B, p.A));
            }
        return buffer;
    }

    /// <summary>Собирает картинку ImageSharp из <see cref="PixelBuffer"/>.</summary>
    public static Image<Rgba32> ToImage(PixelBuffer buffer)
    {
        var pixels = new Rgba32[buffer.Width * buffer.Height];
        for (int y = 0; y < buffer.Height; y++)
            for (int x = 0; x < buffer.Width; x++)
            {
                ModelColor c = buffer.GetPixel(x, y);
                pixels[y * buffer.Width + x] = new Rgba32(c.R, c.G, c.B, c.A);
            }
        return Image.LoadPixelData<Rgba32>(pixels, buffer.Width, buffer.Height);
    }

    /// <summary>Копирует пиксели картинки обратно в существующий буфер.</summary>
    public static void CopyBack(Image<Rgba32> image, PixelBuffer target)
    {
        var pixels = new Rgba32[image.Width * image.Height];
        image.CopyPixelDataTo(pixels);

        for (int y = 0; y < image.Height; y++)
            for (int x = 0; x < image.Width; x++)
            {
                Rgba32 p = pixels[y * image.Width + x];
                target.SetPixel(x, y, new ModelColor(p.R, p.G, p.B, p.A));
            }
    }
}
