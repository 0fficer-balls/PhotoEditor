using PhotoEditor.Core.Editing;

namespace PhotoEditor.ConsoleApp.Commands;

/// <summary>Команда <c>filter</c>: применяет фильтр к выбранному фото.</summary>
public sealed class FilterCommand : EditCommand
{
    /// <inheritdoc/>
    public override string Name => "filter";

    /// <inheritdoc/>
    public override string Usage => "filter brightness|gray|invert|sepia [значение]";

    /// <inheritdoc/>
    public override string Summary => "применить фильтр к выбранному фото";

    /// <inheritdoc/>
    protected override IImageOperation CreateOperation(AppContext context, IReadOnlyList<string> args)
    {
        string kind = Args.Require(args, 0, "фильтр", Usage).ToLowerInvariant();

        return kind switch
        {
            "gray" => new GrayscaleFilter(),
            "invert" => new InvertFilter(),
            "sepia" => new SepiaFilter(),
            "brightness" => new BrightnessFilter(Args.RequireInt(args, 1, "значение", Usage)),
            _ => throw new ArgumentException($"Нет фильтра «{kind}». Доступны: brightness, gray, invert, sepia."),
        };
    }
}
