using DeepSpaceSaga.Client.UI.Screens;
using DeepSpaceSaga.Client.UI.Screens.ScenarioSelect;
using DeepSpaceSaga.Contracts;
using Silk.NET.Input;

namespace DeepSpaceSaga.Client.Tests;

public sealed class ManeuverScenarioTests
{
    [Fact]
    public async Task WorkingPickerStartsAnUndockedShipWithFiveHundredOrbitingTargets()
    {
        var factory = new Program.LocalGameSessionFactory();
        var options = factory.ListScenarios();
        var path = Path.Combine(AppContext.BaseDirectory, "Scenarios", "Default_500", "scenario.json");
        Assert.Equal(PublicDemoProfile.StartPath(AppContext.BaseDirectory, PublicDemoProfile.Enabled), factory.GetTutorialScenarioPath());
        if (PublicDemoProfile.Enabled)
        {
            Assert.Empty(options);
            Assert.False(PublicDemoProfile.IsManeuverScenario(path));
            Assert.Throws<InvalidOperationException>(() => factory.CreateSessionFromScenario(path));
            return;
        }

        Assert.Equal(new[] { "aurora", "default_500", "demo" }, options.Select(o => o.ScenarioId));
        Assert.False(PublicDemoProfile.IsManeuverScenario(options[0].ScenarioPath));
        Assert.False(PublicDemoProfile.IsManeuverScenario(options[2].ScenarioPath));
        var picker = new ScenarioSelectScreen(() => options);
        picker.OnKeyDown(Key.Down);
        Assert.Equal(ScreenEvent.ScenarioSelected, picker.OnKeyDown(Key.Enter));
        Assert.Equal(path, picker.LastSelectedScenarioPath);
        Assert.True(PublicDemoProfile.IsManeuverScenario(path));

        await using var game = factory.CreateSessionFromScenario(picker.LastSelectedScenarioPath!);
        using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(20));
        await using var stream = game.ReadSnapshotsAsync(timeout.Token).GetAsyncEnumerator();
        Assert.True(await stream.MoveNextAsync());
        var world = stream.Current;
        var ship = Assert.Single(world.Objects, o => o.ObjectId == world.PlayerShipObjectId);
        Assert.False(ship.IsDocked);
        Assert.Equal(SimulationSpeed.Speed0, world.CurrentSpeed);
        var targets = world.Objects.Where(o => o.ObjectType == SpaceObjectType.Asteroid && o.Orbit != null);
        Assert.True(targets.Select(o => o.ObjectId).Distinct().Count() >= 500);
        var engine = Assert.Single(world.InstalledModules, m => m.EngineMotion != null);
        Assert.Contains(ShipEngineCommandTypes.FlightOrder, engine.CommandTypeIds);
        await game.SendCommandAsync(new("maneuver", 1, ship.ObjectId, engine.ModuleId,
            ShipEngineCommandTypes.FlightOrder, Flight: new(FlightModes.SetSpeed, SpeedMps: 1000)), timeout.Token);
        while (await stream.MoveNextAsync())
        {
            var snapshot = stream.Current;
            if (snapshot.Flight == null && !snapshot.CommandResults.Any(r => r.CommandId == "maneuver")) continue;
            Assert.Equal("maneuver", snapshot.Flight?.Id);
            Assert.Equal(FlightStatus.Running, snapshot.Flight!.Status);
            return;
        }
        Assert.Fail("No maneuver acknowledgement.");
    }
}
