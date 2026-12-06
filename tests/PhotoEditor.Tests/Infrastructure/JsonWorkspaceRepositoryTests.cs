using PhotoEditor.Core.Model;
using PhotoEditor.Infrastructure;

namespace PhotoEditor.Tests.Infrastructure;

/// <summary>Тесты репозитория: сохранение и загрузка проекта (project.json + PNG).</summary>
public sealed class JsonWorkspaceRepositoryTests : IDisposable
{
    private readonly JsonWorkspaceRepository _repository = new(new ImageSharpCodec());
    private readonly string _folder = Path.Combine(Path.GetTempPath(), "photoeditor-tests-" + Guid.NewGuid().ToString("N"));

    /// <summary>Удаляет временную папку после тестов.</summary>
    public void Dispose()
    {
        if (Directory.Exists(_folder))
            Directory.Delete(_folder, recursive: true);
    }

    [Fact]
    public void SaveLoad_Photos_PixelsAndNamesMatch()
    {
        // Workspace с фото после сохранения и загрузки имеет ту же структуру
        var workspace = new Workspace();
        var pixels = new PixelBuffer(2, 2);
        pixels.SetPixel(0, 0, new Color(10, 20, 30));
        pixels.SetPixel(1, 0, new Color(40, 50, 60));
        pixels.SetPixel(0, 1, new Color(70, 80, 90));
        pixels.SetPixel(1, 1, new Color(100, 110, 120));
        workspace.Add(new Photo("cat", pixels));
        workspace.Add(new Photo("dog", new PixelBuffer(4, 4)));

        _repository.Save(workspace, _folder);
        Workspace loaded = _repository.Load(_folder);

        Assert.Equal(2, loaded.Images.Count);
        IImage? cat = loaded.Find("cat");
        Assert.NotNull(cat);
        Assert.Equal(2, cat.Width);
        Assert.Equal(new Color(70, 80, 90), cat.Render().GetPixel(0, 1));
    }

    [Fact(Skip = "Ждём реализацию Collage и LayoutCatalog от участника 1")]
    public void SaveLoad_NestedCollage_StructureMatch()
    {
        // Workspace с фото и вложенным коллажем после сохранения и загрузки
        // имеет ту же структуру. Будет написан, когда появится Collage.
    }

    [Fact]
    public void Load_BrokenProjectJson_ThrowsInvalidData()
    {
        // Битый project.json — понятное исключение, а не падение
        Directory.CreateDirectory(_folder);
        File.WriteAllText(Path.Combine(_folder, "project.json"), "{ это не json [[[ ");

        InvalidDataException ex = Assert.Throws<InvalidDataException>(() => _repository.Load(_folder));

        Assert.Contains("повреждён", ex.Message);
    }

    [Fact]
    public void Load_MissingFolder_ThrowsDirectoryNotFound()
    {
        Assert.Throws<DirectoryNotFoundException>(() => _repository.Load(_folder));
    }

    [Fact]
    public void Load_FolderWithoutProjectFile_ThrowsInvalidData()
    {
        Directory.CreateDirectory(_folder);

        InvalidDataException ex = Assert.Throws<InvalidDataException>(() => _repository.Load(_folder));

        Assert.Contains("project.json", ex.Message);
    }
}
