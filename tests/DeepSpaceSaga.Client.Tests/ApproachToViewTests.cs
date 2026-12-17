using DeepSpaceSaga.Client.UI.Screens.GameSession;
using DeepSpaceSaga.Contracts;
using DeepSpaceSaga.Engine.Content;
using DeepSpaceSaga.Motion;
using SkiaSharp;

namespace DeepSpaceSaga.Client.Tests;

public sealed class ApproachToViewTests
{
    [Fact]
    public void ManeuverRangeExecutesThePreviewFromTheFirstTurnToTheExit()
    {
        if (PublicDemoProfile.Enabled) return;
        var path = Path.Combine(AppContext.BaseDirectory, "Scenarios", "Default_500", "scenario.json");
        using var engine = EngineContentLoader.CreateEngineFromScenarioFile(DefaultSystemContentTests.Settings, path, 42);
        var world = engine.CaptureSnapshotForTests();
        var motor = Assert.Single(world.InstalledModules, m => m.EngineMotion != null);
        var limits = motor.EngineMotion!;
        var ship = Assert.Single(world.Objects, o => o.ObjectId == world.PlayerShipObjectId);
        var target = Assert.Single(world.Objects, o => o.ObjectId == "AST-0020");
        var request = new FlightRequest(FlightModes.Route, Points: [new(target.X, target.Y)],
            FinalMode: FlightFinal.Pass, HeadingDeg: target.Direction, PilotSpeed: true);
        var state = RoutePlan.Select(new("pass", ship.ObjectId, motor.ModuleId, request), 0);
        var frame = new FlightFrame(state, ship, null, limits.AccelerationKmS2, limits.AccelerationKmS2,
            limits.MaxSpeedKmS, limits.TurnRateDegPerSec, 0, 0);
        var preview = PilotNavigation.PlanApproachTo(frame)!;
        engine.ReceiveCommand(new("pass", 1, ship.ObjectId, motor.ModuleId, ShipEngineCommandTypes.FlightOrder, Flight: request));
        var started = engine.CaptureSnapshotForTests();
        Assert.Equal(FlightStatus.Running, started.Flight?.Status);
        for (long ms = 250; ms < preview.DurationMs + 1000; ms += 500)
        {
            var snapshot = engine.CaptureSnapshotForTests(ms * 300, SimulationSpeed.Speed1, ms);
            var actual = Assert.Single(snapshot.Objects, o => o.ObjectId == ship.ObjectId);
            var expected = ApproachLineCaptureMath.PredictPose(preview, ms);
            Assert.True(Math.Abs(actual.X - expected.X) + Math.Abs(actual.Y - expected.Y) < .001 &&
                Math.Abs(ArrivalPlan.Delta(expected.Direction, actual.Direction)) < .001,
                $"At {ms} ms expected {expected}, got {(actual.X, actual.Y, actual.Direction)}, {snapshot.Flight}");
        }
    }

    private static void Click(GameSessionScreen screen, float x, float y)
    {
        screen.OnMouseDown(x, y);
        screen.OnMouseUp(x, y);
    }

    [Fact]
    public async Task SingleClickStartsThePassAndKeepsTheCapturedPoseAfterTheTargetMoves()
    {
        await using var f = new ManualManeuverInputTests.Fixture();
        var world = f.Screen.FrameEvidenceSnapshot!;
        var other = Assert.Single(world.Objects, o => o.ObjectId != world.PlayerShipObjectId);
        var ship = f.Player;
        var buffer = f.Session.Buffer;
        var selected = world with
        {
            SelectedObjectId = other.ObjectId,
            Objects = [ship, other with { X = 10100, Y = 9550, Direction = 0 }]
        };
        buffer.Update(selected);
        var screen = new GameSessionScreen(buffer, new LinearMotionPredictor(), f.Session);
        using var surface = SKSurface.Create(new SKImageInfo(1920, 1200));
        void Render() => screen.Render(surface.Canvas, 1920, 1200);
        Render();
        var button = screen.ApproachToButton;
        Assert.False(button.IsEmpty);
        Assert.True(button.Top > screen.SyncSpeedButton.Bottom);
        buffer.Update(selected with
        {
            SnapshotSequence = world.SnapshotSequence + 1,
            Objects = [ship, other with { X = 10200, Y = 9600, Direction = 90, SpeedKmS = 1.5 }]
        });
        Render();
        Assert.Empty(f.Commands);
        Click(screen, button.MidX, button.MidY);
        var command = Assert.Single(f.Commands);
        Assert.Null(command.TargetObjectId);
        Assert.True(PilotNavigation.IsApproachTo(command.Flight!));
        Assert.Equal(new FlightPoint(10200, 9600), Assert.Single(command.Flight!.Points));
        Assert.Equal(90, command.Flight.HeadingDeg);
        f.Emit();
        Render();
        Assert.Equal(FlightStatus.Running, screen.FrameEvidenceSnapshot!.Flight!.Status);
        Assert.Equal(SimulationSpeed.Speed0, screen.FrameEvidenceSnapshot.CurrentSpeed);
        var exit = screen.DisplayedPlayerTrajectoryEnd!.Value;
        Assert.Equal(10260, exit.X, 5);
        Assert.Equal(9600, exit.Y, 5);
        // The old in-flight estimate at the top centre must no longer intercept map input.
        double beforeZoom = screen.CameraPixelsPerWorldUnit;
        screen.OnMouseWheel(960, 32, -1);
        Assert.True(screen.CameraPixelsPerWorldUnit < beforeZoom);
        f.Emit(1000);
        Assert.True(f.Player.Direction > 0);
        f.Emit(60000);
        Assert.Equal(FlightStatus.Completed, screen.FrameEvidenceSnapshot!.Flight!.Status);
        Assert.Equal(3, f.Player.SpeedKmS, 6);
        Assert.Equal(90, f.Player.Direction, 6);
        Assert.Equal(9600, f.Player.Y, 5);
        Assert.True(f.Player.X > 10200);
    }

    [Theory]
    [InlineData(4500, 3.6)]
    [InlineData(1500, 2.4)]
    public async Task ApproachClickKeepsSpeedDialTargetAndCurrentThrust(double targetMps, double expectedKmS)
    {
        await using var f = new ManualManeuverInputTests.Fixture();
        await f.Session.SendFlightAsync(f.Player.ObjectId, f.Screen.PlayerEngineModuleId,
            new(FlightModes.SetSpeed, SpeedMps: targetMps), out _);
        f.Emit();
        f.Emit(500);
        var world = f.Screen.FrameEvidenceSnapshot!;
        var contact = Assert.Single(world.Objects, o => o.ObjectId != world.PlayerShipObjectId);
        var buffer = f.Session.Buffer;
        buffer.Update(world with { SelectedObjectId = contact.ObjectId });
        var screen = new GameSessionScreen(buffer, new LinearMotionPredictor(), f.Session);
        using var surface = SKSurface.Create(new SKImageInfo(1920, 1200));
        screen.Render(surface.Canvas, 1920, 1200);
        Click(screen, screen.ApproachToButton.MidX, screen.ApproachToButton.MidY);
        f.Emit();
        f.Emit(1000);
        screen.Render(surface.Canvas, 1920, 1200);
        var pass = screen.FrameEvidenceSnapshot!.Flight!;
        Assert.True(PilotNavigation.IsApproachTo(pass.Request));
        Assert.Equal(targetMps, pass.PilotTargetMps);
        Assert.Equal(targetMps / 5000, screen.TargetSpeedFraction, 6);
        Assert.Equal(expectedKmS, f.Player.SpeedKmS, 6);
    }

    [Theory]
    [InlineData("self")]
    [InlineData("lost")]
    [InlineData("none")]
    [InlineData("unknown")]
    public async Task SingleClickRequiresAnObservedTarget(string reason)
    {
        await using var f = new ManualManeuverInputTests.Fixture();
        var world = f.Screen.FrameEvidenceSnapshot!;
        var target = Assert.Single(world.Objects, o => o.ObjectId != world.PlayerShipObjectId);
        var ship = f.Player;
        var buffer = f.Session.Buffer;
        buffer.Update(world with
        {
            SelectedObjectId = reason switch { "none" => null, "self" => ship.ObjectId, _ => target.ObjectId },
            Objects = [ship, reason == "unknown" ? target with { RenderObjectType = SpaceObjectType.UnknownSpaceObject } : target]
        });
        var screen = new GameSessionScreen(buffer, new LinearMotionPredictor(), f.Session);
        using var surface = SKSurface.Create(new SKImageInfo(1920, 1200));
        screen.Render(surface.Canvas, 1920, 1200);
        if (reason == "lost") buffer.Update(world with { SnapshotSequence = world.SnapshotSequence + 1, Objects = [ship] });
        Click(screen, screen.ApproachToButton.MidX, screen.ApproachToButton.MidY);
        Assert.Empty(f.Commands);
    }

    [Fact]
    public void SmoothPredictionMarksTheCrossingAndUsesCurrentSpeedForTheExit()
    {
        var request = new FlightRequest(FlightModes.Route, Points: [new(-275, 258)], FinalMode: FlightFinal.Pass,
            PilotSpeed: true, HeadingDeg: 270);
        Assert.Empty(GameSessionScreen.Numbered(request));
        Assert.Single(GameSessionScreen.Numbered(request with { HeadingDeg = null }));
        var order = RoutePlan.Select(new("pass", "p", "m", request, PilotTargetMps: 6000), 0);
        var frame = new FlightFrame(order, new("p", 0, 0, .7, 7), null, .04, .04, 6, 4, 0, 0);
        var line = NavigationTrajectoryProjector.ProjectRoute(frame);
        Assert.NotNull(line.Leg);
        Assert.True(line.Points.Count > 30);
        Assert.Equal(-275, line.Points[^2].X, 5);
        Assert.Equal(258, line.Points[^2].Y, 5);
        Assert.Equal(-289, line.Points[^1].X, 5);
        Assert.Equal(258, line.Points[^1].Y, 5);
        var step = PilotNavigation.Step(frame with { State = order with { PilotTargetMps = null }, DeltaMs = 10000 });
        var remaining = NavigationTrajectoryProjector.ProjectRoute(frame with { Ship = step.Ship, State = step.State });
        Assert.Equal(new FutureTrajectoryPoint(step.Ship.X, step.Ship.Y), remaining.Points[0]);
        Assert.Equal(line.Points[^1], remaining.Points[^1]);
        Assert.True(remaining.Points.Count < line.Points.Count);
        Assert.Equal(line.Leg.Value.Ms - 10000, remaining.Leg!.Value.Ms);
        var faster = NavigationTrajectoryProjector.ProjectRoute(frame with { Ship = frame.Ship with { SpeedKmS = 2 } });
        Assert.Equal(-315, faster.Points[^1].X, 5);
        Assert.NotEqual(line.Leg, faster.Leg);
    }
}
