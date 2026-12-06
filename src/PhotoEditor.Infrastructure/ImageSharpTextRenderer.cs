using PhotoEditor.Core.Abstractions;
using PhotoEditor.Core.Model;
using SixLabors.Fonts;
using SixLabors.ImageSharp;
using SixLabors.ImageSharp.Drawing.Processing;
using SixLabors.ImageSharp.PixelFormats;
using SixLabors.ImageSharp.Processing;
using ModelColor = PhotoEditor.Core.Model.Color;

namespace PhotoEditor.Infrastructure;

/// <summary>
/// Рисует текст поверх пикселей средствами SixLabors.ImageSharp.Drawing.
/// </summary>
/// <remarks>
/// Реализация интерфейса <see cref="ITextRenderer"/> из ядра: буквы рисует графическая
/// библиотека, а операция надписи (<c>DrawTextOperation</c>, участник 2) лишь делегирует ей вызов.
/// Часть текста, выходящая за край буфера, обрезается — это зафиксированное решение команды.
/// Шрифт берётся из системных: предпочтительно Arial, иначе первый доступный.
/// </remarks>
public sealed class ImageSharpTextRenderer : ITextRenderer
{
    private static readonly string[] PreferredFamilies =
        ["Arial", "Helvetica", "Liberation Sans", "DejaVu Sans", "Segoe UI"];

    /// <inheritdoc/>
    /// <exception cref="ArgumentNullException"><paramref name="target"/> или <paramref name="text"/> равен null.</exception>
    /// <exception cref="ArgumentOutOfRangeException">Размер шрифта меньше либо равен нулю.</exception>
    /// <exception cref="InvalidOperationException">В системе не найдено ни одного шрифта.</exception>
    public void DrawText(PixelBuffer target, string text, int x, int y, ModelColor color, float size)
    {
        ArgumentNullException.ThrowIfNull(target);
        ArgumentNullException.ThrowIfNull(text);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(size);

        if (text.Length == 0)
            return;

        var font = new Font(ResolveFontFamily(), size);
        using Image<Rgba32> image = PixelBufferImageConverter.ToImage(target);

        image.Mutate(context => context.DrawText(
            text,
            font,
            SixLabors.ImageSharp.Color.FromRgba(color.R, color.G, color.B, color.A),
            new PointF(x, y)));

        PixelBufferImageConverter.CopyBack(image, target);
    }

    private static FontFamily ResolveFontFamily()
    {
        var families = SystemFonts.Families as IReadOnlyList<FontFamily> ?? SystemFonts.Families.ToList();
        if (families.Count == 0)
            throw new InvalidOperationException(
                "В системе не найдено ни одного шрифта: нарисовать текст невозможно.");

        foreach (string preferred in PreferredFamilies)
        {
            FontFamily match = families.FirstOrDefault(
                family => string.Equals(family.Name, preferred, StringComparison.OrdinalIgnoreCase));
            if (!string.IsNullOrEmpty(match.Name))
                return match;
        }
        return families[0];
    }
}
