using PhotoEditor.Core.Editing;
using PhotoEditor.Core.Model;

namespace PhotoEditor.ConsoleApp.Commands;

/// <summary>Команда <c>text</c>: добавляет надпись на выбранное фото.</summary>
public sealed class TextCommand : EditCommand
{
    /// <inheritdoc/>
    public override string Name => "text";

    /// <inheritdoc/>
    public override string Usage => "text <x> <y> <размер> \"текст\" [#RRGGBB]";

    /// <inheritdoc/>
    public override string Summary => "добавить надпись (цвет по умолчанию белый)";

    /// <inheritdoc/>
    protected override IImageOperation CreateOperation(AppContext context, IReadOnlyList<string> args)
    {
        int x = Args.RequireInt(args, 0, "x", Usage);
        int y = Args.RequireInt(args, 1, "y", Usage);
        int size = Args.RequireInt(args, 2, "размер", Usage);
        string text = Args.Require(args, 3, "текст", Usage);
        Color color = args.Count > 4
            ? PixelCommand.ParseColor(args[4], Usage)
            : new Color(255, 255, 255);

        return new DrawTextOperation(context.TextRenderer, text, x, y, color, size);
    }
}
