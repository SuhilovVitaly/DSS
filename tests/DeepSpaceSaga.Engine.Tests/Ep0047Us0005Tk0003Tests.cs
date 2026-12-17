using DeepSpaceSaga.Contracts;
using DeepSpaceSaga.Engine.Content;
using DeepSpaceSaga.Engine.Scenario;
using DeepSpaceSaga.Engine.LocalClient;
namespace DeepSpaceSaga.Engine.Tests;

public sealed class Ep0047Us0005Tk0003Tests
{
    [Fact]
    public async Task RoundTripsShuttleJourney()
    {
        using var engine = RescueFixture.Create();
        engine.LoadScenario(RescueFixture.World(RescueFixture.Ship(engine)));
        engine.ReceiveCommand(new("north", 1, "escape", "rescue-engine", ShipEngineCommandTypes.FlightOrder, Flight: new(FlightModes.Route, Points: [new(0, -12000)], FinalMode: FlightFinal.Stop)));
        engine.CaptureSnapshotForTests();
        var dir = Directory.CreateTempSubdirectory("rescue-journey-");
        using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(15));
        async Task<ScenarioFile> Slot(SimulationEngine source, long time, string name, decimal expected)
        {
            var stopped = source.CaptureSaveStateForTests(time * 300, SimulationSpeed.Speed0, time);
            var paused = RescueFixture.Create();
            paused.LoadScenario(stopped, true);
            await using var connection = new LocalGameSessionConnection(paused, dir.FullName);
            await using var reader = connection.ReadSnapshotsAsync(timeout.Token).GetAsyncEnumerator();
            Assert.True(await reader.MoveNextAsync());
            Assert.Equal(expected, reader.Current.RescueShuttle!.FuelKg);
            Assert.Equal("escape", reader.Current.RescueShuttle.ShipId);
            await connection.SaveAsync(name, timeout.Token);
            return ScenarioLoader.LoadFromFile(Path.Combine(dir.FullName, name + ".json"), true, isSave: true);
        }
        var half = await Slot(engine, 502500, "half", 74.75m);
        using var resumed = RescueFixture.Create();
        resumed.LoadScenario(half, true);
        foreach (var active in new[] { engine, resumed })
        {
            var end = active.CaptureSnapshotForTests(300000000, SimulationSpeed.Speed4, 1000000);
            var pose = end.Objects.Single(o => o.ObjectId == "escape");
            Assert.Equal(-10000, pose.Y, 5);
            Assert.Equal(0, pose.X, 5);
            Assert.Equal(0, end.PlayerCredits);
            Assert.Equal(1, end.DemoCampaign!.Transport!.PassengerCapacity!.FreeCabins);
            Assert.Equal(new RescueShuttleSnapshot("escape", 6, 25, 250, true), end.RescueShuttle);
            Assert.Equal(1000, end.InstalledModules.Sum(m => m.AvailableCapacityKg ?? 0));
            var slot = await Slot(active, 1000000, active == engine ? "whole" : "continued", 25m);
            Assert.False(slot.GameState.SpaceObjects.Single(o => o.ObjectId == "escape").IsDocked);
        }
    }
}
