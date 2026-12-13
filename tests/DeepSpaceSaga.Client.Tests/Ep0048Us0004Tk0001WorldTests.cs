using System.Text.Json;
using System.Text.Json.Nodes;
namespace DeepSpaceSaga.Client.Tests;

public sealed class Ep0048Us0004Tk0001WorldTests
{
    [Fact]
    public void VerifyWorld()
    {
        JsonNode Read(string path) => JsonNode.Parse(File.ReadAllText(Path.Combine(TestPaths.ClientOutput, "Scenarios/Aurora", path)))!;
        var world = Read("scenario.json");
        Assert.Equal("aurora", world["scenarioMetadata"]!["scenarioId"]!.GetValue<string>());
        var objects = world["gameState"]!["spaceObjects"]!.AsArray();
        Assert.Equal(2, objects.Count);
        var station = objects.Single(o => o!["objectType"]!.GetValue<string>() == "Station")!;
        var ship = objects[0]!;
        Assert.Equal("SPC-0002", station["objectId"]!.GetValue<string>());
        Assert.Equal("SPC-0001", ship["objectId"]!.GetValue<string>());
        double Field(JsonNode n, string id) => n[id]!.GetValue<double>();
        Assert.Equal(0, Field(station, "speedMps"));
        Assert.Equal(0, Field(ship, "directionDegrees"));
        Assert.Equal(10000, Field(ship, "positionX"));
        Assert.Equal(Field(ship, "positionX"), Field(station, "positionX"));
        Assert.Equal(1200, (Field(ship, "positionY") - Field(station, "positionY")) / 10 - 2.5 * Field(ship, "speedMps") / 1000, 6);
        Assert.True(station["isKnown"]!.GetValue<bool>());
    }
}
