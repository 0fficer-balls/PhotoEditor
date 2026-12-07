using PhotoEditor.Core.Editing;
using PhotoEditor.Core.Model;

namespace PhotoEditor.ConsoleApp.Commands;

/// <summary>Команда <c>crop</c>: обрезает выбранное фото до прямоугольной области.</summary>
public sealed class CropCommand : EditCommand
{
    /// <inheritdoc/>
    public override string Name => "crop";

    /// <inheritdoc/>
    public override string Usage => "crop <x> <y> <ширина> <высота>";

    /// <inheritdoc/>
    public override string Summary => "обрезать выбранное фото";

    /// <inheritdoc/>
    protected override IImageOperation CreateOperation(AppContext context, IReadOnlyList<string> args)
    {
        int x = Args.RequireInt(args, 0, "x", Usage);
        int y = Args.RequireInt(args, 1, "y", Usage);
        int width = Args.RequireInt(args, 2, "ширина", Usage);
        int height = Args.RequireInt(args, 3, "высота", Usage);
        return new CropOperation(new Rect(x, y, width, height));
    }
}
