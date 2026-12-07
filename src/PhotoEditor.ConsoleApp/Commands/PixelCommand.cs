using System.Globalization;
using PhotoEditor.Core.Editing;
using PhotoEditor.Core.Model;

namespace PhotoEditor.ConsoleApp.Commands;

/// <summary>Команда <c>pixel</c>: меняет цвет одного пикселя выбранного фото.</summary>
public sealed class PixelCommand : EditCommand
{
    /// <inheritdoc/>
    public override string Name => "pixel";

    /// <inheritdoc/>
    public override string Usage => "pixel <x> <y> <#RRGGBB>";

    /// <inheritdoc/>
    public override string Summary => "поменять цвет одного пикселя";

    /// <inheritdoc/>
    protected override IImageOperation CreateOperation(AppContext context, IReadOnlyList<string> args)
    {
        int x = Args.RequireInt(args, 0, "x", Usage);
        int y = Args.RequireInt(args, 1, "y", Usage);
        Color color = ParseColor(Args.Require(args, 2, "#RRGGBB", Usage), Usage);
        return new SetPixelOperation(x, y, color);
    }

    /// <summary>Разбирает цвет в формате <c>#RRGGBB</c>, например <c>#FF0000</c> — красный.</summary>
    /// <exception cref="ArgumentException">Строка не похожа на цвет.</exception>
    internal static Color ParseColor(string value, string usage)
    {
        string hex = value.StartsWith('#') ? value[1..] : value;
        if (hex.Length != 6 || !int.TryParse(hex, NumberStyles.HexNumber, CultureInfo.InvariantCulture, out int rgb))
            throw new ArgumentException($"«{value}» — не цвет. Нужно #RRGGBB, например #FF0000. Формат: {usage}");

        return new Color((byte)(rgb >> 16), (byte)(rgb >> 8), (byte)rgb);
    }
}
