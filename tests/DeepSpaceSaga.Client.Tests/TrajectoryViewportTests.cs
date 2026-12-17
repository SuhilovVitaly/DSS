using DeepSpaceSaga.Client.UI;
using DeepSpaceSaga.Client.UI.Screens.GameSession;
using DeepSpaceSaga.Contracts;
using DeepSpaceSaga.Motion;
using DeepSpaceSaga.Client;
using SkiaSharp;

namespace DeepSpaceSaga.Client.Tests;

[Collection("InterfaceLog")]
public class TrajectoryViewportTests
{
    private const int Width = 1920, Height = 1080;

    [Theory]
    [InlineData(1)] [InlineData(.1)] [InlineData(.001)]
    [InlineData(.0001)] [InlineData(.00001)] [InlineData(1e-12)]
    public void Slow_straight_player_prediction_reaches_edge_at_every_scale_with_two_points(double ppu)
    {
        var player = new ObjectMotionSnapshot("player", 10000, 10000, .001, 90);
        var camera = new CameraState(player.X, player.Y, ppu);
        List<FutureTrajectoryPoint> points = new();
        new FutureTrajectoryProjector(new LinearMotionPredictor()).ProjectViewportInto(player, points, camera, Width, Height);
        Assert.Equal(2, points.Count);
        var end = camera.WorldToScreen(points[^1].X, points[^1].Y, Width, Height);
        Assert.Equal(Width, end.X, 3); Assert.Equal(Height / 2f, end.Y, 3);
        Assert.Equal(new FutureTrajectoryPoint(player.X, player.Y), points[0]);
    }

    [Theory]
    [InlineData(0)] [InlineData(45)] [InlineData(90)] [InlineData(135)]
    [InlineData(180)] [InlineData(225)] [InlineData(270)] [InlineData(315)]
    public void Ray_hits_actual_viewport_edge_after_pan_in_every_direction(double heading)
    {
        var camera = new CameraState(-8000, 3000, .01);
        var player = new ObjectMotionSnapshot("player", 500, -600, 2, heading);
        List<FutureTrajectoryPoint> points = new();
        new FutureTrajectoryProjector(new LinearMotionPredictor()).ProjectViewportInto(player, points, camera, Width, Height);
        AssertEdge(points[^1], camera);
        var a = points[0]; var b = points[^1]; double angle = heading * Math.PI / 180;
        Assert.True((b.X - a.X) * Math.Sin(angle) - (b.Y - a.Y) * Math.Cos(angle) > 0);
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void OnlyAStationEndsTheNavigationPreview(bool station)
    {
        var ship = new ObjectMotionSnapshot("ship", 0, 0, 1, 90, RenderObjectType: SpaceObjectType.PlayerShip,
            ActiveEngineCommandType: ShipEngineCommandTypes.Orbit, TurnStepDegrees: 1,
            TurnStepRemainingMs: 250, TurnStepIntervalMs: 250, NavigationTargetX: 120,
            NavigationTargetY: 0,
            NavigationAngularInertiaDegPerSec: 4, NavigationLockedCourseDegrees: 90);
        var goal = new ObjectMotionSnapshot("goal", 120, 0, 0, 0,
            RenderObjectType: station ? SpaceObjectType.Station : SpaceObjectType.NpcShip);
        var buffer = new SnapshotBuffer(() => 0);
        buffer.Update(new AuthoritativeSnapshot(1, 0, SimulationSpeed.Speed0, [ship, goal], "ship"));
        var screen = new GameSessionScreen(buffer, new LinearMotionPredictor());
        using var bitmap = new SKBitmap(Width, Height);
        using var canvas = new SKCanvas(bitmap);
        screen.Render(canvas, Width, Height);
        var end = screen.DisplayedPlayerTrajectoryEnd!.Value;
        if (station) Assert.Equal(new FutureTrajectoryPoint(120, 0), end);
        else Assert.True(end.X > 120);
    }

    [Fact]
    public void AuroraCourseSurvivesSelectionChange()
    {
        var ship = new ObjectMotionSnapshot("Rescue", 0, 0, 1, 90, RenderObjectType: SpaceObjectType.PlayerShip);
        var station = new ObjectMotionSnapshot("SPC-0002", 240, 0, 0, 0, RenderObjectType: SpaceObjectType.Station);
        var other = new ObjectMotionSnapshot("other", 0, 240, 0, 0, RenderObjectType: SpaceObjectType.NpcShip);
        var survey = new AuroraSurvey([], new("beacon", -500, 0, SurveySource.FleetBeacon),
            new(station.ObjectId, station.X, station.Y, SurveySource.StationEmission));
        var buffer = new SnapshotBuffer(() => 0);
        buffer.Update(new AuthoritativeSnapshot(1, 0, SimulationSpeed.Speed0, [ship, station, other], ship.ObjectId,
            SelectedObjectId: station.ObjectId, DemoCampaign: new(1, 1) { Survey = survey }));
        var screen = new GameSessionScreen(buffer, new LinearMotionPredictor(), timestampProvider: () => 0);
        using var bitmap = new SKBitmap(Width, Height);
        using var canvas = new SKCanvas(bitmap);
        var port = new FutureTrajectoryPoint(station.X, station.Y);

        screen.Render(canvas, Width, Height);
        Assert.Equal(station.ObjectId, screen.SelectedObjectId);
        Assert.Equal(port, screen.DisplayedPlayerTrajectoryEnd);
        Assert.Equal(port, screen.ExternalPlayerTrajectory[^1]);
        foreach (var target in new[] { ship, other })
        {
            screen.OnMouseDown((float)(Width / 2 + target.X * screen.CameraPixelsPerWorldUnit),
                (float)(Height / 2 + target.Y * screen.CameraPixelsPerWorldUnit));
            screen.Render(canvas, Width, Height);
            Assert.Equal(target.ObjectId, screen.SelectedObjectId);
            Assert.Equal(port, screen.DisplayedPlayerTrajectoryEnd);
            Assert.Equal(port, screen.ExternalPlayerTrajectory[^1]);
        }
        screen.OnDeactivated();
    }

    [Fact]
    public void StationCapsOnlyTheForwardCourseAndKeepsTheTurn()
    {
        List<FutureTrajectoryPoint> points = [new(0, 0), new(10, 10), new(40, 10), new(200, 10)];
        foreach (var (x, y) in new[] { (0, 0), (-30, 10), (30, 20), (300, 10) })
        {
            TrajectoryViewportGeometry.StopAtStation(points, x, y);
            Assert.Equal(4, points.Count);
        }
        TrajectoryViewportGeometry.StopAtStation(points, 30, 10);
        Assert.Equal(new FutureTrajectoryPoint[] { new(0, 0), new(10, 10), new(30, 10) }, points);
    }

    [Fact]
    public void Offscreen_ship_aimed_into_viewport_continues_to_opposite_edge()
    {
        var camera = new CameraState(0, 0, 1);
        List<FutureTrajectoryPoint> points = [new(-2000, 0)];
        TrajectoryViewportGeometry.ExtendToEdge(points, 90, camera, Width, Height);
        Assert.Equal(960, points[^1].X, 7);
        AssertEdge(points[^1], camera);
    }

    [Fact]
    public void Offscreen_ship_aimed_away_does_not_create_a_backward_line()
    {
        var camera = new CameraState(0, 0, 1);
        List<FutureTrajectoryPoint> points = [new(-2000, 0)];
        TrajectoryViewportGeometry.ExtendToEdge(points, 270, camera, Width, Height);
        Assert.Single(points);
    }

    [Fact]
    public void Future_trajectory_projector_does_not_reference_engine()
    {
        var references = typeof(NavigationTrajectoryProjector).Assembly
            .GetReferencedAssemblies()
            .Select(reference => reference.Name);

        Assert.DoesNotContain("DeepSpaceSaga.Engine", references);
    }

    [Theory]
    [InlineData(500)] [InlineData(1e9)]
    public void Locked_navigation_course_reaches_edge_before_or_after_its_waypoint(double targetX)
    {
        var ship = new ObjectMotionSnapshot("ship", 0, 0, 1, 90,
            ActiveEngineCommandType: ShipEngineCommandTypes.Orbit, TurnStepDegrees: 1,
            TurnStepRemainingMs: 250, TurnStepIntervalMs: 250, NavigationTargetX: targetX,
            NavigationTargetY: 0, NavigationAngularInertiaDegPerSec: 4, NavigationLockedCourseDegrees: 90);
        var camera = new CameraState(0, 0, .00001);
        var points = new NavigationTrajectoryProjector().ProjectPlayerInto(ship, new(), camera, Width, Height);
        AssertEdge(points[^1], camera);
        Assert.True(points[^1].X > 0);
        Assert.Equal(0, points[^1].Y, 4);
    }

    [Fact]
    public void Zero_speed_does_not_draw_an_infinite_future_path()
    {
        List<FutureTrajectoryPoint> points = new();
        new FutureTrajectoryProjector(new LinearMotionPredictor()).ProjectViewportInto(
            new("ship", 0, 0, 0, 90), points, new(0, 0, 1), Width, Height);
        Assert.Single(points);
    }

    [Fact]
    public void Actual_screen_keeps_player_path_at_edge_through_animated_zoom_and_resize()
    {
        long clock = 0;
        var buffer = new SnapshotBuffer(() => clock);
        buffer.Update(new AuthoritativeSnapshot(1, 0, SimulationSpeed.Speed0,
            [new("player", 10000, 10000, .001, 90, RenderObjectType: SpaceObjectType.PlayerShip)], "player"));
        var screen = new GameSessionScreen(buffer, new LinearMotionPredictor(), timestampProvider: () => clock,
            mapSettings: new() { ZoomAnimationMs = 120 });
        using var bitmap = new SKBitmap(Width, Height);
        using var canvas = new SKCanvas(bitmap);
        screen.Render(canvas, Width, Height);
        var scale = screen.ScaleButtonRects[4]; screen.OnMouseDown(scale.MidX, scale.MidY);
        for (int i = 0; i < 8; i++)
        {
            clock += System.Diagnostics.Stopwatch.Frequency / 50;
            int w = i == 7 ? 1280 : Width, h = i == 7 ? 720 : Height;
            screen.Render(canvas, w, h);
            var end = Assert.IsType<FutureTrajectoryPoint>(screen.DisplayedPlayerTrajectoryEnd);
            double x = w / 2.0 + (end.X - screen.CameraFocusX) * screen.CameraPixelsPerWorldUnit;
            Assert.Equal(w, x, 5);
        }
    }

    [Fact]
    public void Continuous_turn_keeps_its_real_closed_path_instead_of_a_fake_straight_extension()
    {
        var ship = new ObjectMotionSnapshot("ship", 0, 0, 1, 0,
            ActiveEngineCommandType: ShipEngineCommandTypes.TurnRightUntilCancel,
            TurnStepDegrees: 90, TurnStepRemainingMs: 1000, TurnStepIntervalMs: 1000);
        var projector = new FutureTrajectoryProjector(new LinearMotionPredictor());
        List<FutureTrajectoryPoint> shown = new();
        projector.ProjectViewportInto(ship, shown, new(0, 0, .001), Width, Height);
        Assert.Equal(projector.Project(ship), shown);
    }

    private static void AssertEdge(FutureTrajectoryPoint point, CameraState camera)
    {
        var screen = camera.WorldToScreen(point.X, point.Y, Width, Height);
        Assert.InRange(screen.X, -.001f, Width + .001f); Assert.InRange(screen.Y, -.001f, Height + .001f);
        Assert.True(Math.Abs(screen.X) < .001 || Math.Abs(screen.X - Width) < .001 ||
            Math.Abs(screen.Y) < .001 || Math.Abs(screen.Y - Height) < .001);
    }
}
