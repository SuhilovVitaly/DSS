using System.Text.Json;
using DeepSpaceSaga.Engine.Content;

namespace DeepSpaceSaga.Client.Tests;

public sealed class Ep0053Us0004Tk0003Tests
{
    [Fact]
    public void IntroAcceptance()
    {
        var root = Path.Combine(TestPaths.ClientOutput, "Scenarios/AuroraV2");
        var scene = Assert.Single(DialogueContentLoader.Load(Path.Combine(root, "Dialogues/passage.json")));
        DialogueContentLoader.ValidateFrames(scene);
        Assert.Equal(new[] { "bridge", "survey", "beacon", "transit" }, scene.Nodes.Select(n => n.NodeId));
        Assert.Equal(2, scene.Nodes[2].Choices.Length);
        Assert.All(scene.Nodes[2].Choices, c => Assert.Equal("transit", c.NextNodeId));
        Assert.True(Assert.Single(scene.Nodes[3].Choices).EndsScene);
        foreach (var (language, duration) in new[] { ("English", "Forty"), ("Russian", "сорок") })
        {
            using var locale = JsonDocument.Parse(File.ReadAllText(Path.Combine(root, "Locale", language + ".json")));
            Assert.Contains(duration, locale.RootElement.GetProperty(scene.Nodes[1].TextKey).GetString());
        }
    }
}
