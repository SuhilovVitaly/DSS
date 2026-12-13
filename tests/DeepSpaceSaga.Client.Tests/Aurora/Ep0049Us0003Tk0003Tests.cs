using DeepSpaceSaga.Engine.Content;
using DeepSpaceSaga.Contracts;
using System.Text.Json.Nodes;
using SkiaSharp;

namespace DeepSpaceSaga.Client.Tests;

public sealed class Ep0049Us0003Tk0003Tests
{
    [Fact]
    public void SceneBundle()
    {
        var dir = Path.Combine(TestPaths.ClientOutput, "Scenarios/Aurora");
        var package = ScenarioContent.Load(Path.Combine(dir, "scenario.json"), "aurora")!;
        using var atlas = SKBitmap.Decode(Path.Combine(dir, "Images/sabotage.png"));
        Assert.Equal((3840, 720), (atlas.Width, atlas.Height));
        Assert.Equal(3, Enumerable.Range(0, 3).Select(i => atlas.GetPixel(i * 1280 + 640, 360)).Distinct().Count());
        var d = JsonNode.Parse(File.ReadAllText(Path.Combine(dir, "Dialogues/sabotage.json")))!["dialogues"]![0]!;
        Assert.False(d["canAbort"]!.GetValue<bool>()); Assert.False(d["allowManualStart"]!.GetValue<bool>());
        var nodes = d["nodes"]!.AsArray();
        Assert.Equal(new[] { "captive", "explosion", "escape" }, nodes.Select(n => n!["nodeId"]!.ToString()));
        for (int i = 0; i < 2; i++) Assert.Equal(nodes[i + 1]!["nodeId"]!.ToString(), Assert.Single(nodes[i]!["choices"]!.AsArray())!["nextNodeId"]!.ToString());
        Assert.Empty(nodes[2]!["choices"]!.AsArray());
    }
}
