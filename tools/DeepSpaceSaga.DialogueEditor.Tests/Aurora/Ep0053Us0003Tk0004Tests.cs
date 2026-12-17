using DialogueEditor;

namespace DeepSpaceSaga.DialogueEditor.Tests;

public sealed class Ep0053Us0003Tk0004Tests
{
    [Fact]
    public void PreviewAcceptance()
    {
        using var fixture = new EditorFixture();
        string path = Path.Combine(fixture.Root, "ScenarioContent.json");
        var doc = System.Text.Json.Nodes.JsonNode.Parse(File.ReadAllText(path))!;
        var other = doc["speakers"]![0]!.DeepClone();
        other["id"] = "bob";
        other["role"] = "Navigator";
        other["name"] = "Bob";
        doc["speakers"]!.AsArray().Add(other);
        File.WriteAllText(path, doc.ToJsonString());
        var workspace = fixture.Open();
        Assert.Equal("Bob", ScenePreview.At(workspace, 0, "01", "ru", "bob").Name);
        var graph = new DialogueGraph(workspace);
        graph.Apply(new(0, "01", "add"));
        graph.Apply(new(0, "01", "target", Value: "02"));
        graph.Apply(new(0, "02", "target", Value: "01"));
        graph.Apply(new(0, "02", "line", Value: "Длинная строка\nВторая строка"));
        var original = workspace.Scenes[0].ToJsonString();
        var two = ScenePreview.At(workspace, 0, "02", "ru");
        var one = ScenePreview.At(workspace, 0, two.Answers.Single().Next!, "ru");
        var again = ScenePreview.At(workspace, 0, one.Answers.Single().Next!, "ru");
        Assert.Equal(two.Background, again.Background);
        Assert.Equal("Длинная строка\nВторая строка", again.Text);
        Assert.Equal("New line", ScenePreview.At(workspace, 0, "02", "en").Text);
        Assert.Equal("Ann", two.Name);
        Assert.NotEmpty(ScenePreview.Image(workspace, "pic"));
        Assert.Equal(original, workspace.Scenes[0].ToJsonString());
    }
}
