using PhotoEditor.Core.Model;

namespace PhotoEditor.ConsoleApp.Commands;

/// <summary>
/// Команда <c>list</c>: показывает все изображения рабочей области.
/// </summary>
public sealed class ListCommand : ICommand
{
    /// <inheritdoc/>
    public string Name => "list";

    /// <inheritdoc/>
    public string Usage => "list";

    /// <inheritdoc/>
    public string Summary => "показать все изображения";

    /// <inheritdoc/>
    public void Execute(AppContext context, IReadOnlyList<string> args)
    {
        IReadOnlyList<IImage> images = context.Workspace.Images;
        if (images.Count == 0)
        {
            context.Output.WriteLine("Рабочая область пуста. Открыть фото: open <путь> [имя].");
            return;
        }

        foreach (IImage image in images)
        {
            // Звёздочка отмечает выбранное изображение (select)
            string mark = image == context.Selected ? "*" : " ";
            context.Output.WriteLine($"{mark} {image.Name,-20} {Describe(image)}");
        }
    }

    /// <summary>Короткое описание изображения одной строкой: тип и размер.</summary>
    internal static string Describe(IImage image)
    {
        string size = $"{image.Width}×{image.Height}";
        return image switch
        {
            Collage collage => $"коллаж  {size}, макет {collage.Layout.Id}, занято {collage.Items.Count} из {collage.Layout.SlotCount}",
            _ => $"фото    {size}",
        };
    }
}
