using DeepSpaceSaga.Contracts;
using DeepSpaceSaga.Engine.Content;
using DeepSpaceSaga.Engine.Scenario;
namespace DeepSpaceSaga.Engine.Tests;

internal static class RescueFixture
{
    internal static SimulationEngine Create() => new(EngineContentLoader.LoadRegistryFromSettingsFile(TestPaths.Repository + "/src/DeepSpaceSaga.Client/Settings.json", out _, out _));
    internal static SpaceObjectData Ship(SimulationEngine engine, long fuel = 125) => engine.CreateRescueShuttle("escape", new("sole", "Captain", Role: "Captain"), 0, 0, 0, fuel);
    internal static ScenarioFile World(SpaceObjectData ship) => new(new("rescue", "Rescue"), new(0, "Speed0", ship.ObjectId, null, [ship, new("port", "Station", "Permanent", "Port", 0, -12000, 0, 0, "Stationary", null, null, null, true)], MasterSeed: 87));
}



public sealed class Ep0047Us0001Tk0002Tests
{
    [Fact]
    public void SoloCaptainFlies()
    {
        using var engine = RescueFixture.Create();
        var ship = RescueFixture.Ship(engine);
        foreach (double speed in new[] { 1001d, 1e40, double.NaN, -1 })
            Assert.Throws<ScenarioException>(() => engine.LoadScenario(RescueFixture.World(ship with { SpeedMps = speed })));
        engine.LoadScenario(RescueFixture.World(ship));
        engine.ReceiveCommand(new PlayerCommand("go", 1, ship.ObjectId, "rescue-engine", ShipEngineCommandTypes.FlightOrder, Flight: new(FlightModes.Route, Points: [new(0, -12000)], FinalMode: FlightFinal.Stop)));
        var start = engine.CaptureSnapshotForTests();
        Assert.Equal(-12000, start.Flight!.Y); Assert.Equal(FlightStatus.Running, start.Flight.Status);
        var row = engine.CaptureSnapshotForTests(300000, SimulationSpeed.Speed1, 1000).Objects.Single(o => o.ObjectId == ship.ObjectId);
        Assert.Equal(-10, row.Y, 6);
        Assert.Null(row.Image);
        engine.ReceiveCommand(new PlayerCommand("right", 2, ship.ObjectId, "rescue-engine", ShipEngineCommandTypes.TurnRightStep));
        engine.CaptureSnapshotForTests(300000, SimulationSpeed.Speed1, 1000);
        Assert.True(engine.CaptureSnapshotForTests(600000, SimulationSpeed.Speed1, 2000).Objects.Single(o => o.ObjectId == ship.ObjectId).Direction > 0);
        var c = ship.Crew!.Single();
        foreach (var fuel in new long[] { -1, 151 }) Assert.Throws<ScenarioException>(() => engine.CreateRescueShuttle("s", c, 0, 0, 0, fuel));
        Assert.Throws<ScenarioException>(() => engine.CreateRescueShuttle("s", c, 0, double.NaN, 0, 125));
        Assert.Throws<ScenarioException>(() => engine.CreateRescueShuttle("", c, 0, 0, 0, 125));
        Assert.Throws<ScenarioException>(() => engine.CreateRescueShuttle("s", c with { Role = "Engineer" }, 0, 0, 0, 125));
        Assert.Throws<ScenarioException>(() => engine.LoadScenario(RescueFixture.World(ship with { Modules = [] })));
        Assert.Equal(ship.ObjectId, engine.PlayerShipObjectId);
    }
}
