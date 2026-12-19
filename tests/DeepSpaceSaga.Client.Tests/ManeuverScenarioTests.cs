using DeepSpaceSaga.Client.UI.Screens;
using DeepSpaceSaga.Client.UI.Screens.GameSession;
using DeepSpaceSaga.Client.UI.Screens.ScenarioSelect;
using DeepSpaceSaga.Contracts;
using DeepSpaceSaga.Engine.Content;
using DeepSpaceSaga.Motion;
using Silk.NET.Input;
using SkiaSharp;

namespace DeepSpaceSaga.Client.Tests;

public sealed class ManeuverScenarioTests
{
    private static ObjectMotionSnapshot[] RangeTargets(AuthoritativeSnapshot world) =>
        world.Objects.Where(o => o.ObjectType == SpaceObjectType.Asteroid &&
            o.ObjectId.StartsWith("AST-", StringComparison.Ordinal)).ToArray();

    [Fact]
    public void TargetMotionDependsOnWorldSeedAndSurvivesSaveLoad()
    {
        if (PublicDemoProfile.Enabled) return;
        var path = Path.Combine(AppContext.BaseDirectory, "Scenarios", "Default_500", "scenario.json");
        static (string Id, double Heading, double Speed)[] Motion(AuthoritativeSnapshot world) =>
            RangeTargets(world).OrderBy(o => o.ObjectId, StringComparer.Ordinal)
                .Select(o => (o.ObjectId, o.Direction, o.SpeedKmS)).ToArray();

        using var first = EngineContentLoader.CreateEngineFromScenarioFile(DefaultSystemContentTests.Settings, path, 42);
        using var repeat = EngineContentLoader.CreateEngineFromScenarioFile(DefaultSystemContentTests.Settings, path, 42);
        using var other = EngineContentLoader.CreateEngineFromScenarioFile(DefaultSystemContentTests.Settings, path, 43);
        var expected = Motion(first.CaptureSnapshot());
        Assert.Equal(20, expected.Length);
        Assert.Equal(expected, Motion(repeat.CaptureSnapshot()));
        var different = Motion(other.CaptureSnapshot());
        Assert.NotEqual(expected.Select(o => o.Heading), different.Select(o => o.Heading));
        Assert.NotEqual(expected.Select(o => o.Speed), different.Select(o => o.Speed));
        other.LoadScenario(first.CaptureSaveState(), isSave: true);
        Assert.Equal(expected, Motion(other.CaptureSnapshot()));
    }

    [Fact]
    public async Task AllRangeAsteroidsAreContactsAndSlowestAcceptsRendezvous()
    {
        if (PublicDemoProfile.Enabled) return;
        var factory = new Program.LocalGameSessionFactory();
        var scenario = Assert.Single(factory.ListScenarios(), item => item.ScenarioId == "default_500");
        await using var game = factory.CreateSessionFromScenario(scenario.ScenarioPath);
        using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(20));
        await using var stream = game.ReadSnapshotsAsync(timeout.Token).GetAsyncEnumerator();
        Assert.True(await stream.MoveNextAsync());
        var world = stream.Current;
        // Generated belts add other asteroids. Check every original scenario ID individually.
        for (int i = 1; i <= 20; i++)
        {
            string id = $"AST-{i:0000}";
            var target = GameSessionScreen.ObservedContact(world, id);
            Assert.True(target?.ObjectType == SpaceObjectType.Asteroid, id);
        }

        var engine = Assert.Single(world.InstalledModules, m => m.EngineMotion != null);
        var targetId = RangeTargets(world).MinBy(o => o.SpeedKmS)!.ObjectId;
        await game.SendCommandAsync(new("intercept-range", 1, world.PlayerShipObjectId!, engine.ModuleId,
            ShipEngineCommandTypes.FlightOrder, TargetObjectId: targetId, Flight: new(FlightModes.Intercept, InterceptKind: "Match")), timeout.Token);
        while (await stream.MoveNextAsync())
        {
            var snapshot = stream.Current;
            if (snapshot.Flight == null && !snapshot.CommandResults.Any(r => r.CommandId == "intercept-range")) continue;
            Assert.Equal("intercept-range", snapshot.Flight?.Id);
            Assert.Equal(targetId, snapshot.Flight!.TargetId);
            Assert.True(snapshot.Flight.Status == FlightStatus.Running, snapshot.Flight.Reason);
            return;
        }
        Assert.Fail("No intercept acknowledgement.");
    }

    [Fact]
    public async Task WorkingPickerStartsAnUndockedShipWithTwentyVisibleMovingTargets()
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
        var targets = RangeTargets(world);
        Assert.Equal(20, targets.Length);
        Assert.All(targets, o =>
        {
            Assert.Null(o.Orbit);
            Assert.InRange(o.SpeedKmS / ship.MaxSpeedKmS!.Value, 0.1, 0.9);
            Assert.InRange(o.Direction, 0, Math.BitDecrement(360d));
        });
        Assert.Equal(20, targets.Select(o => o.Direction).Distinct().Count());
        Assert.Equal(20, targets.Select(o => o.SpeedKmS).Distinct().Count());
        foreach (var (width, height) in new[] { (1280, 720), (1920, 1080) })
        {
            var buffer = new SnapshotBuffer();
            buffer.Update(world);
            var screen = new GameSessionScreen(buffer, new LinearMotionPredictor());
            using var bitmap = new SKBitmap(width, height);
            using var canvas = new SKCanvas(bitmap);
            screen.Render(canvas, width, height);
            foreach (var target in targets)
            {
                float x = (float)(width / 2 + (target.X - screen.CameraFocusX) * screen.CameraPixelsPerWorldUnit);
                float y = (float)(height / 2 + (target.Y - screen.CameraFocusY) * screen.CameraPixelsPerWorldUnit);
                Assert.InRange(x, 10, width - 10);
                Assert.InRange(y, 10, height - 10);
                Assert.False(screen.CommandsPanel.BodyRect.Contains(x, y) || screen.ObjectInfoPanel.BodyRect.Contains(x, y) ||
                    screen.MapToolbarRect.Contains(x, y) || screen.LastGameTimeRect.Contains(x, y) ||
                    screen.SpeedStripRect.Contains(x, y), $"{target.ObjectId} hidden at {x}, {y} on {width}x{height}");
            }
        }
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
