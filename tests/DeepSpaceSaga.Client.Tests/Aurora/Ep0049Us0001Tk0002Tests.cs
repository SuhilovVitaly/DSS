using DeepSpaceSaga.Engine.Content;
using DeepSpaceSaga.Contracts;
using System.Text.Json.Nodes;

namespace DeepSpaceSaga.Client.Tests;

public sealed class Ep0049Us0001Tk0002Tests
{
    [Fact]
    public void InterrogationContent()
    {
        var dir = Path.Combine(TestPaths.ClientOutput, "Scenarios/Aurora");
        var package = ScenarioContent.Load(Path.Combine(dir, "scenario.json"), "aurora")!;
        var scene = package.Dialogues.Single(d => d.DialogueId == package.Graph!.Scene("interrogate"));
        Assert.Equal(4, scene.Nodes.Length);
        foreach (var n in scene.Nodes)
        {
            Assert.StartsWith("Aurora.Captive.", n.TextKey); Assert.NotEqual(package.English[n.TextKey], package.Russian[n.TextKey]);
        }
        var end = JsonNode.Parse(File.ReadAllText(Path.Combine(dir, "Dialogues/interrogation.json")))!["dialogues"]![0]!;
        Assert.False(end["allowManualStart"]!.GetValue<bool>());
        Assert.False(end["canAbort"]!.GetValue<bool>());
        Assert.Equal("reveal-outpost", end["nodes"]![3]!["choices"]![0]!["choiceId"]!.GetValue<string>());
    }
}
