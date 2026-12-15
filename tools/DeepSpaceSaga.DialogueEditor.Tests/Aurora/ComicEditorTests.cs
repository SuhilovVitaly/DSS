using DialogueEditor;
using System.Text.Json.Nodes;
using SkiaSharp;

namespace DeepSpaceSaga.DialogueEditor.Tests;

public sealed class ComicEditorTests
{
    [Fact]
    public void LayoutUndoExportAndPreview()
    {
        using var fixture = new EditorFixture();
        string path = Path.Combine(fixture.Root, "ScenarioContent.json");
        var doc = JsonNode.Parse(File.ReadAllText(path))!;
        var speakers = doc["speakers"]!.AsArray();
        foreach (var name in new[] { "Bob", "Carl" })
            speakers.Add(new JsonObject { ["id"] = name, ["name"] = name, ["role"] = name, ["portrait"] = "asset:pic" });
        File.WriteAllText(path, doc.ToJsonString());
        var workspace = fixture.Open();
        var graph = new DialogueGraph(workspace);
        void Apply(string op, string value = "") => graph.Apply(new(0, "01", op, Value: value));
        JsonNode Node() => workspace.Scenes[0]["nodes"]![0]!;
        var solo = ScenePreview.At(workspace, 0, "01", "ru");
        Apply("comic", "duo");
        Assert.Equal("Bob", Node()["listenerId"]!.ToString());
        Assert.Throws<InvalidDataException>(() => Apply("listenerId", "ann"));
        Assert.Throws<InvalidDataException>(() => Apply("comic", "bad"));
        Apply("listenerId", "Carl");
        Apply("addReply");
        Apply("reply", "Приём.");
        Assert.Equal("Приём.", ScenePreview.At(workspace, 0, "01", "ru").Reply);
        Assert.Equal("Reply", ScenePreview.At(workspace, 0, "01", "en").Reply);
        var duo = ScenePreview.At(workspace, 0, "01", "ru");
        Assert.NotEqual(solo.Comic, duo.Comic);
        Apply("comic", "illustration");
        Assert.Null(Node()["listenerId"]);
        Assert.Null(Node()["listenerTextKey"]);
        Apply("undo");
        Assert.Equal("Carl", Node()["listenerId"]!.ToString());
        PackageWriter.Save(workspace);
        workspace = fixture.Open();
        Assert.Equal("duo", Node()["comic"]!.ToString());
        Assert.Equal("Carl", Node()["listenerId"]!.ToString());
        Assert.Equal(duo.Comic, ScenePreview.At(workspace, 0, "01", "ru").Comic);
        using var image = SKBitmap.Decode(duo.Comic!);
        Assert.Equal((1400, 800), (image.Width, image.Height));
        Assert.Contains("Собеседник справа", GraphCanvas.Page());
        graph = new DialogueGraph(workspace);
        Apply("comic", "log");
        Apply("line", "Журнал\n12:23\nПринято.");
        Assert.Empty(ScenePreview.At(workspace, 0, "01", "ru").Portrait);
        PackageWriter.Save(workspace);
        Assert.Equal("ShipLog", fixture.Open().Scenes[0]["nodes"]![0]!["speakerRole"]!.ToString());
    }
}
