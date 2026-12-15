using System.Text.Json;
using DeepSpaceSaga.Engine.Content;

namespace DeepSpaceSaga.Client.Tests;

public sealed class Ep0053Us0009Tk0003Tests
{
    [Fact]
    public void SettingsAcceptance()
    {
        var path = Path.Combine(TestPaths.ClientOutput, "Scenarios/AuroraV2/scenario.json");
        var package = ScenarioContent.Load(path, "aurora")!;
        Assert.Equal(2, package.Manifest.StoryVersion);
        Assert.Equal(new RescueRoute("SPC-0002", 125), package.Manifest.Rescue);
        using var scenario = JsonDocument.Parse(File.ReadAllText(path));
        var objects = scenario.RootElement.GetProperty("gameState").GetProperty("spaceObjects");
        Assert.Equal(2, objects.GetArrayLength());
        Assert.Equal(10000, objects[0].GetProperty("positionX").GetDouble());
        Assert.Equal(10000, objects[1].GetProperty("positionX").GetDouble());
        Assert.Equal(30640, objects[0].GetProperty("positionY").GetDouble());
        Assert.Equal(20000, objects[1].GetProperty("positionY").GetDouble());
        Assert.Equal(10640, objects[0].GetProperty("positionY").GetDouble() - objects[1].GetProperty("positionY").GetDouble());
        Assert.Equal(0, objects[1].GetProperty("portFeeCreditsPerDay").GetInt32());
        Assert.Equal("Images/shuttle.png", package.Manifest.Assets!["shuttle"]);
    }
}
