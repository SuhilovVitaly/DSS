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
}
