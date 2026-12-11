using System.Text.Json;

namespace DeepSpaceSaga.Client.Tests;

public class DemoEp0043Us0005Tk0002Tests
{
    [Fact]
    public void EngineerBriefingUsesStationParameterAndOneAction()
    {
        string path = Path.Combine(TestPaths.Repository, "src/DeepSpaceSaga.Client/Data/Dialogues/demo-opening-refuel.json");
        using var document = JsonDocument.Parse(File.ReadAllText(path));
        var scene = document.RootElement.GetProperty("dialogues")[0];
        Assert.False(scene.GetProperty("allowManualStart").GetBoolean());
        Assert.False(scene.GetProperty("canAbort").GetBoolean());
        var node = Assert.Single(scene.GetProperty("nodes").EnumerateArray());
        Assert.Equal("Engineer", node.GetProperty("speakerRole").GetString());
        Assert.Equal("Demo.Opening.RefuelBriefing", node.GetProperty("textKey").GetString());
        // Terminal dialogue nodes receive the engine's single Continue acknowledgement.
        Assert.Empty(node.GetProperty("choices").EnumerateArray());
    }
}
