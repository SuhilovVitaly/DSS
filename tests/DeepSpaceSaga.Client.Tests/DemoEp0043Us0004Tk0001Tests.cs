using System.Text.Json;

namespace DeepSpaceSaga.Client.Tests;

public class DemoEp0043Us0004Tk0001Tests
{
    [Fact]
    public void InterrogationAlternatesCaptainAndPrisoner()
    {
        string path = Path.Combine(TestPaths.Repository, "src/DeepSpaceSaga.Client/Data/Dialogues/demo-opening-interrogation.json");
        using var document = JsonDocument.Parse(File.ReadAllText(path));
        var scene = document.RootElement.GetProperty("dialogues")[0];
        Assert.False(scene.GetProperty("canAbort").GetBoolean());
        Assert.False(scene.GetProperty("allowManualStart").GetBoolean());
        var nodes = scene.GetProperty("nodes").EnumerateArray().ToArray();
        Assert.Equal(new[] { "Captain", "Prisoner", "Captain", "Prisoner" }, nodes.Select(n => n.GetProperty("speakerRole").GetString()));
        string? next = scene.GetProperty("entryNodeId").GetString();
        foreach (var node in nodes)
        {
            Assert.Equal(next, node.GetProperty("nodeId").GetString());
            var choice = Assert.Single(node.GetProperty("choices").EnumerateArray());
            next = choice.TryGetProperty("nextNodeId", out var target) ? target.GetString() : null;
            Assert.Equal(next is null ? "reveal-outpost" : "continue", choice.GetProperty("choiceId").GetString());
        }
        Assert.Null(next);
    }
}
