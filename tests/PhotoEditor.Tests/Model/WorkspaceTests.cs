using PhotoEditor.Core.Model;

namespace PhotoEditor.Tests.Model;

public class WorkspaceTests
{
    private static Photo PhotoNamed(string name) => new Photo(name, new PixelBuffer(1, 1));

    [Fact]
    public void AddPhoto_and_Find()
    {
        var workspace = new Workspace();
        var cat = PhotoNamed("cat");

        workspace.Add(cat);

        Assert.Same(cat, workspace.Find("cat"));
    }

    [Fact]
    public void Find_without_register()
    {
        var workspace = new Workspace();
        var cat = PhotoNamed("cat");

        workspace.Add(cat);

        var CAT = workspace.Find("CAT");
        Assert.Same(cat, CAT);
    }

    [Fact]
    public void Find_null()
    {
        var workspace = new Workspace();
        var cat = PhotoNamed("cat");

        workspace.Add(cat);

        Assert.Null(workspace.Find("car"));
    }

    [Fact]
    public void Same_name()
    {
        var workspace = new Workspace();
        var cat = PhotoNamed("cat");

        workspace.Add(cat);

        var Cat = PhotoNamed("Cat");
        Assert.Throws<ArgumentException>(() => workspace.Add(Cat));
    }

    [Fact]
    public void Images_correct_order()
    {
        var workspace = new Workspace();
        var cat = PhotoNamed("cat");
        var dog = PhotoNamed("dog");

        workspace.Add(cat);
        workspace.Add(dog);

        int count = workspace.Images.Count;

        Assert.Equal(2, count);
        Assert.Same(cat, workspace.Images[0]);
        Assert.Same(dog, workspace.Images[1]);
    }

    [Fact]
    public void Correct_remove()
    {
        var workspace = new Workspace();
        var cat = PhotoNamed("cat");
        var dog = PhotoNamed("dog");

        workspace.Add(cat);
        workspace.Add(dog);

        workspace.Remove("cat");

        int count = workspace.Images.Count;

        Assert.Null(workspace.Find("cat"));
        Assert.Equal(1, count);
    }

    [Fact]
    public void Remove_non_existing()
    {
        var workspace = new Workspace();
        var cat = PhotoNamed("cat");

        workspace.Add(cat);

        Assert.Throws<KeyNotFoundException>(() => workspace.Remove("car"));
    }

    [Fact]
    public void Test_rename()
    {
        var workspace = new Workspace();
        var cat = PhotoNamed("cat");

        workspace.Add(cat);
        workspace.Rename("cat", "dog");

        Assert.Same(cat, workspace.Find("dog"));
        Assert.Null(workspace.Find("cat"));
    }

    [Fact]
    public void Rename_taken_name()
    {
        var workspace = new Workspace();
        var cat = PhotoNamed("cat");
        var dog = PhotoNamed("dog");

        workspace.Add(cat);
        workspace.Add(dog);

        Assert.Throws<ArgumentException>(() => workspace.Rename("cat", "dog"));
        Assert.Equal("cat", cat.Name);
    }

    [Fact]
    public void Rename_register()
    {
        var workspace = new Workspace();
        var cat = PhotoNamed("cat");

        workspace.Add(cat);

        workspace.Rename("cat", "Cat");

        Assert.Equal ("Cat", cat.Name);
    }

    [Fact]
    public void Rename_non_existing()
    {
        var workspace = new Workspace();
        var cat = PhotoNamed("cat");

        workspace.Add(cat);

        Assert.Throws<KeyNotFoundException>(() => workspace.Rename("car", "dog"));
    }

    [Fact]
    public void Rename_into_void()
    {
        var workspace = new Workspace();
        var cat = PhotoNamed("cat");

        workspace.Add(cat);

        Assert.Throws<ArgumentException>(() => workspace.Rename("cat", "   "));
        Assert.Throws<ArgumentException>(() => workspace.Rename("cat", ""));
    }

    [Fact]
    public void Remove_image_used_in_collage_throws()
    {
        var workspace = new Workspace();
        var cat = PhotoNamed("cat");
        var trip = new Collage("trip", 10, 10, new RowLayout(2));
        trip.Add(cat);
        workspace.Add(cat);
        workspace.Add(trip);

        var error = Assert.Throws<InvalidOperationException>(() => workspace.Remove("cat"));

        Assert.Contains("trip", error.Message);   // сообщение называет коллаж
        Assert.Same(cat, workspace.Find("cat"));  // фото осталось на месте
    }

    [Fact]
    public void Remove_image_after_taking_it_out_of_collage()
    {
        var workspace = new Workspace();
        var cat = PhotoNamed("cat");
        var trip = new Collage("trip", 10, 10, new RowLayout(2));
        trip.Add(cat);
        workspace.Add(cat);
        workspace.Add(trip);

        trip.RemoveAt(0);
        workspace.Remove("cat");

        Assert.Null(workspace.Find("cat"));
    }

    [Fact]
    public void Remove_collage_itself_is_allowed()
    {
        var workspace = new Workspace();
        var cat = PhotoNamed("cat");
        var trip = new Collage("trip", 10, 10, new RowLayout(2));
        trip.Add(cat);
        workspace.Add(cat);
        workspace.Add(trip);

        workspace.Remove("trip");

        Assert.Null(workspace.Find("trip"));
        Assert.Same(cat, workspace.Find("cat"));
    }
}