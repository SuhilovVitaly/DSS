using DialogueEditor;

namespace DeepSpaceSaga.DialogueEditor.Tests;

public sealed class Ep0053Us0003Tk0005Tests
{
    [Fact]
    public void SaveAcceptance()
    {
        using var fixture = new EditorFixture();
        var workspace = fixture.Open();
        workspace.Create("Тест");
        new DialogueGraph(workspace).Apply(new(0, "01", "line", Value: "Проверка"));
        var file = Path.Combine(fixture.Root, "ru.json");
        byte[] before = File.ReadAllBytes(file);
        Assert.Throws<IOException>(() => PackageWriter.Save(workspace, i => { if (i == 2) throw new IOException(); }));
        Assert.Equal(before, File.ReadAllBytes(file));
        Assert.Equal(5, fixture.Open().Scenes.Count);
        PackageWriter.Save(workspace);
        var reopened = fixture.Open();
        Assert.Equal(6, reopened.Scenes.Count);
        Assert.Equal("Проверка", reopened.Locales["ru"]["line1"]!.ToString());
        var graph = new DialogueGraph(reopened);
        graph.Apply(new(0, "01", "target", Value: "unknown"));
        Assert.ThrowsAny<Exception>(() => PackageWriter.Save(reopened));
        Assert.Equal(6, fixture.Open().Scenes.Count);
        graph.Apply(new(0, "01", "undo"));
        File.AppendAllText(file, " ");
        Assert.Throws<IOException>(() => PackageWriter.Save(reopened));
        Assert.EndsWith(" ", File.ReadAllText(file));
        var journal = Path.Combine(fixture.Root, ".dialogue-rollback");
        File.WriteAllText(journal, System.Text.Json.JsonSerializer.Serialize(new Dictionary<string, byte[]> { ["ru.json"] = File.ReadAllBytes(file) }));
        File.WriteAllText(file, "{");
        Assert.Equal(6, fixture.Open().Scenes.Count);
        Assert.False(File.Exists(journal));
        var path = Path.Combine(fixture.Root, "ScenarioContent.json");
        var manifest = File.ReadAllText(path);
        File.WriteAllText(path, manifest.Replace("Dialogues/test.json", "../test.json"));
        Assert.ThrowsAny<Exception>(() => fixture.Open());
        try
        {
            var link = Path.Combine(fixture.Root, "link.json");
            File.CreateSymbolicLink(link, file);
            File.WriteAllText(path, manifest.Replace("ru.json", "link.json"));
            Assert.ThrowsAny<Exception>(() => fixture.Open());
        }
        catch (UnauthorizedAccessException) { /* Windows may lack symlink privilege. */ }
        catch (IOException ex) when ((ex.HResult & 65535) == 1314) { }
    }
}
