using System.Text.Json;

namespace DeepSpaceSaga.Client.Tests;

public class DemoEp0043Us0005Tk0002Tests
{
    [Fact]
    public void EngineerBriefingUsesStationParameterAndOneAction()
    {
        var scene = DemoContentProbe.Dialogue("dialogue.demo-opening-refuel", Path.Combine(TestPaths.Repository, "src/DeepSpaceSaga.Client"));
        Assert.False(scene.GetProperty("allowManualStart").GetBoolean());
        Assert.False(scene.GetProperty("canAbort").GetBoolean());
        var node = Assert.Single(scene.GetProperty("nodes").EnumerateArray());
        Assert.Equal("Engineer", node.GetProperty("speakerRole").GetString());
        Assert.Equal("Demo.Opening.RefuelBriefing", node.GetProperty("textKey").GetString());
        // Terminal dialogue nodes receive the engine's single Continue acknowledgement.
        Assert.Empty(node.GetProperty("choices").EnumerateArray());
    }
}
