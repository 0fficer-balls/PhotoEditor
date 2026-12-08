using System.Drawing.Imaging;
using System.Runtime.InteropServices;
using PhotoEditor.Core.Model;
using ModelColor = PhotoEditor.Core.Model.Color;

namespace PhotoEditor.WinForms;

/// <summary>
/// Конвертация нашего <see cref="PixelBuffer"/> в <see cref="Bitmap"/> для показа на форме.
/// Аналог конвертера внутри ImageSharp-кодека, только целевой формат — System.Drawing.
/// </summary>
internal static class BitmapConverter
{
    /// <summary>Создаёт Bitmap из буфера пикселей (формат 32 бита: B, G, R, A).</summary>
    public static Bitmap ToBitmap(PixelBuffer buffer)
    {
        var bmp = new Bitmap(buffer.Width, buffer.Height, PixelFormat.Format32bppArgb);
        var rect = new Rectangle(0, 0, buffer.Width, buffer.Height);
        BitmapData data = bmp.LockBits(rect, ImageLockMode.WriteOnly, bmp.PixelFormat);

        // Format32bppArgb хранит пиксели в порядке B, G, R, A
        byte[] bytes = new byte[buffer.Width * buffer.Height * 4];
        for (int y = 0; y < buffer.Height; y++)
        {
            for (int x = 0; x < buffer.Width; x++)
            {
                ModelColor c = buffer.GetPixel(x, y);
                int i = (y * buffer.Width + x) * 4;
                bytes[i] = c.B;
                bytes[i + 1] = c.G;
                bytes[i + 2] = c.R;
                bytes[i + 3] = c.A;
            }
        }

        Marshal.Copy(bytes, 0, data.Scan0, bytes.Length);
        bmp.UnlockBits(data);
        return bmp;
    }

    /// <summary>Разбирает цвет вида #RRGGBB. При ошибке — ArgumentException.</summary>
    public static ModelColor ParseColor(string text)
    {
        string hex = text.TrimStart('#');
        if (hex.Length != 6 || !int.TryParse(hex, System.Globalization.NumberStyles.HexNumber, null, out int value))
            throw new ArgumentException($"Цвет «{text}» не понятен. Формат: #RRGGBB, например #FF8800.");

        return new ModelColor((byte)(value >> 16), (byte)(value >> 8), (byte)value);
    }
}
