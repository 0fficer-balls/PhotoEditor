using PhotoEditor.Core.Editing;

namespace PhotoEditor.ConsoleApp.Commands;

/// <summary>Команда <c>rotate</c>: поворачивает выбранное фото по часовой стрелке.</summary>
public sealed class RotateCommand : EditCommand
{
    /// <inheritdoc/>
    public override string Name => "rotate";

    /// <inheritdoc/>
    public override string Usage => "rotate 90|180|270";

    /// <inheritdoc/>
    public override string Summary => "повернуть выбранное фото по часовой стрелке";

    /// <inheritdoc/>
    protected override IImageOperation CreateOperation(AppContext context, IReadOnlyList<string> args)
    {
        int degrees = Args.RequireInt(args, 0, "угол", Usage);

        RotationAngle angle = degrees switch
        {
            90 => RotationAngle.Deg90,
            180 => RotationAngle.Deg180,
            270 => RotationAngle.Deg270,
            _ => throw new ArgumentException($"Поворот возможен только на 90, 180 или 270. Формат: {Usage}"),
        };
        return new RotateOperation(angle);
    }
}
