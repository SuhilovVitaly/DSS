using System.Text.Json.Nodes;

namespace DeepSpaceSaga.Client.Tests;

public sealed class Ep0048Us0003Tk0002RouteValuesTests
{
    [Fact]
    public void VerifyRouteValues()
    {
        JsonNode Read(string rel) => JsonNode.Parse(File.ReadAllText(Path.Combine(TestPaths.ClientOutput, rel)))!;
        var rescue = Read("Scenarios/Aurora/ScenarioContent.json")["rescue"]!;
        var all = Read("Scenarios/Aurora/scenario.json")["gameState"]!["spaceObjects"]!.AsArray();
        var station = all.Single(o => o!["objectId"]!.GetValue<string>() == rescue["stationId"]!.GetValue<string>())!;
        double y = all[0]!["positionY"]!.GetValue<double>() - all[0]!["speedMps"]!.GetValue<double>() * 2.5 / 100;
        Assert.Equal(19982.5, y);
        double distance = (y - station["positionY"]!.GetValue<double>()) / 10;
        Assert.Equal(1200, distance);
        var commands = Read("Data/Commands/NavigationComputer/commands.json").AsObject().First().Value!.AsArray();
        double radius = commands.Single(c => c!["typeId"]!.GetValue<string>() == "navigation.dock")!["rangeKm"]!.GetValue<double>();
        var engine = Read("Data/Modules/Engine/modules-engine.json")["moduleImplementations"]!.AsArray().Single(m => m!["typeId"]!.GetValue<string>() == "module.engine.rescue")!;
        Assert.Equal(1000, distance - radius);
        double used = (distance - radius) / engine["fuelEfficiencyKmPerKg"]!.GetValue<double>();
        Assert.Equal(100, used); Assert.Equal(25, rescue["fuelKg"]!.GetValue<double>() - used);
    }
}
