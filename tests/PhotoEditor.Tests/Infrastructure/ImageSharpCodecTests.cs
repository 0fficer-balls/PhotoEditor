using PhotoEditor.Core.Model;
using PhotoEditor.Infrastructure;

namespace PhotoEditor.Tests.Infrastructure;

/// <summary>Тесты кодека: сохранение/загрузка файлов изображений через ImageSharp.</summary>
public sealed class ImageSharpCodecTests : IDisposable
{
    private readonly ImageSharpCodec _codec = new();
    private readonly string _folder = Path.Combine(Path.GetTempPath(), "photoeditor-tests-" + Guid.NewGuid().ToString("N"));

    /// <summary>Удаляет временную папку после тестов.</summary>
    public void Dispose()
    {
        if (Directory.Exists(_folder))
            Directory.Delete(_folder, recursive: true);
    }

    [Fact]
    public void SaveLoad_Png_PixelsMatch()
    {
        // Сохранить PNG и загрузить — пиксели совпадают
        var source = new PixelBuffer(3, 2);
        source.SetPixel(0, 0, new Color(255, 0, 0));
        source.SetPixel(1, 0, new Color(0, 255, 0));
        source.SetPixel(2, 0, new Color(0, 0, 255));
        source.SetPixel(0, 1, new Color(31, 122, 109));
        source.SetPixel(1, 1, new Color(180, 98, 26));
        source.SetPixel(2, 1, new Color(75, 85, 168));

        string path = Path.Combine(_folder, "roundtrip.png");
        _codec.Save(source, path);
        PixelBuffer loaded = _codec.Load(path);

        Assert.Equal(source.Width, loaded.Width);
        Assert.Equal(source.Height, loaded.Height);
        for (int x = 0; x < source.Width; x++)
            for (int y = 0; y < source.Height; y++)
                Assert.Equal(source.GetPixel(x, y), loaded.GetPixel(x, y));
    }

    [Fact]
    public void Save_UnknownExtension_ThrowsNotSupported()
    {
        // Неизвестное расширение — понятное исключение
        var buffer = new PixelBuffer(1, 1);

        NotSupportedException ex = Assert.Throws<NotSupportedException>(
            () => _codec.Save(buffer, Path.Combine(_folder, "image.xyz")));

        Assert.Contains("не поддерживается", ex.Message);
    }

    [Fact]
    public void Load_UnknownExtension_ThrowsNotSupported()
    {
        string path = Path.Combine(_folder, "data.xyz");
        Directory.CreateDirectory(_folder);
        File.WriteAllText(path, "not an image");

        NotSupportedException ex = Assert.Throws<NotSupportedException>(() => _codec.Load(path));

        Assert.Contains("не поддерживается", ex.Message);
    }

    [Fact]
    public void Load_CorruptedFile_ThrowsInvalidData()
    {
        // Битый файл с расширением PNG — понятное исключение, а не чужое внутреннее
        string path = Path.Combine(_folder, "broken.png");
        Directory.CreateDirectory(_folder);
        File.WriteAllText(path, "это вообще не картинка");

        Assert.Throws<InvalidDataException>(() => _codec.Load(path));
    }

    [Fact]
    public void Load_MissingFile_ThrowsFileNotFound()
    {
        Assert.Throws<FileNotFoundException>(
            () => _codec.Load(Path.Combine(_folder, "missing.png")));
    }
}
