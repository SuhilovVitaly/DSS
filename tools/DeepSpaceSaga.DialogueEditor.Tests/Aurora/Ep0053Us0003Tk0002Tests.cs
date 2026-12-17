using DialogueEditor;

namespace DeepSpaceSaga.DialogueEditor.Tests;

public sealed class Ep0053Us0003Tk0002Tests
{
    [Fact]
    public void GraphAcceptance()
    {
        using var fixture = new EditorFixture();
        var workspace = fixture.Open();
        var graph = new DialogueGraph(workspace);
        var scene = workspace.Scenes[0];
        foreach (string from in new[] { "01", "02", "03" })
        {
            var to = graph.Apply(new(0, from, "add"));
            graph.Apply(new(0, from, "target", Value: to));
        }
        graph.Apply(new(0, "02", "target", Value: "01"));
        var before = scene.ToJsonString();
        graph.Apply(new(0, "02", "delete"));
        Assert.True(DialogueGraph.Dangling(scene, "02"));
        Assert.Equal("02", graph.Apply(new(0, "01", "undo")));
        Assert.Equal(before, scene.ToJsonString());
        Assert.Contains("stroke-dasharray", GraphCanvas.Page());
    }

    [Fact]
    public void UndoPreservesNewSceneTranslations()
    {
        using var fixture = new EditorFixture();
        var workspace = fixture.Open();
        var graph = new DialogueGraph(workspace);
        var original = workspace.Locales["ru"].ToJsonString();
        graph.Apply(new(0, "01", "line", Value: "changed"));
        graph.Apply(new(0, "01", "append"));
        graph.Apply(new(0, "01", "undo"));
        graph.Apply(new(0, "01", "undo"));
        Assert.Equal(original, workspace.Locales["ru"].ToJsonString());
        graph.Apply(new(0, "01", "line", Value: "changed"));
        var scene = workspace.Create("Another scene");
        var key = scene["nodes"]![0]!["textKey"]!.ToString();
        graph.Apply(new(0, "01", "undo"));
        foreach (var locale in workspace.Locales.Values) Assert.Equal("Another scene", locale[key]!.ToString());
        PackageWriter.Save(workspace);
        Assert.Equal(workspace.Scenes.Count, fixture.Open().Scenes.Count);
    }
}
