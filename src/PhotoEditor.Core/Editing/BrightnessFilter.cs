using PhotoEditor.Core.Model;

namespace PhotoEditor.Core.Editing;

/// <summary>Меняет яркость: прибавляет одно и то же число к каждому каналу цвета.</summary>
public sealed class BrightnessFilter : PixelFilter
{
    private readonly int _delta;

    /// <summary>Создаёт фильтр яркости.</summary>
    /// <param name="delta">Больше нуля — светлее, меньше нуля — темнее.</param>
    public BrightnessFilter(int delta)
    {
        _delta = delta;
    }

    /// <inheritdoc/>
    public override string Name => $"Яркость {_delta}";

    /// <inheritdoc/>
    protected override Color Transform(Color color) =>
        new Color(Clamp(color.R + _delta), Clamp(color.G + _delta), Clamp(color.B + _delta), color.A);

    private static byte Clamp(int value) => (byte)Math.Clamp(value, 0, 255);
}