using DialogueEditor;

namespace DeepSpaceSaga.DialogueEditor.Tests;

public sealed class Ep0053Us0003Tk0003Tests
{
    [Fact]
    public void InspectorAcceptance()
    {
        using var fixture = new EditorFixture();
        var workspace = fixture.Open();
        var graph = new DialogueGraph(workspace);
        var node = workspace.Scenes[0]["nodes"]![0]!;
        graph.Apply(new(0, "01", "speakerId", Value: "ann"));
        Assert.Null(node["speakerRole"]);
        graph.Apply(new(0, "01", "speakerRole", Value: "Captain"));
        Assert.Null(node["speakerId"]);
        graph.Apply(new(0, "01", "answer", Value: "Вперёд"));
        graph.Apply(new(0, "01", "append"));
        graph.Apply(new(0, "01", "up", 1));
        Assert.Equal("end", node["choices"]![1]!["choiceId"]!.ToString());
        Assert.Equal("Вперёд", workspace.Locales["ru"]["exit1"]!.ToString());
        Assert.Equal("Exit", workspace.Locales["en"]["exit1"]!.ToString());
        Assert.Contains("Сюжет", GraphCanvas.Page());
    }
}
