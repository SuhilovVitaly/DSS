using System.Collections.Immutable;
using DeepSpaceSaga.Client.UI.Screens.GameSession;
using DeepSpaceSaga.Contracts;
using DeepSpaceSaga.Motion;
using Silk.NET.Input;
using SkiaSharp;
using Fixture = DeepSpaceSaga.Client.Tests.ManualManeuverInputTests.Fixture;

namespace DeepSpaceSaga.Client.Tests;

public sealed class NavigationRegressionTests
{
    private static AuthoritativeSnapshot Scene(Fixture f)
    {
        var world = f.Screen.FrameEvidenceSnapshot!;
        var ship = f.Player with { Direction = 34, SpeedKmS = 3.2 };
        var target = Assert.Single(world.Objects, o => o.ObjectId != ship.ObjectId) with
        {
            X = ship.X + 428 * Math.Sin(61.5 * Math.PI / 180),
            Y = ship.Y - 428 * Math.Cos(61.5 * Math.PI / 180),
            Direction = 112, SpeedKmS = 1.8
        };
        return world with
        {
            Objects = [ship, target], SelectedObjectId = target.ObjectId,
            InstalledModules = world.InstalledModules.Select(m => m.EngineMotion == null ? m :
                m with { EngineMotion = new(6, .04, 4) }).ToImmutableArray()
        };
    }

    private static GameSessionScreen Screen(Fixture f, AuthoritativeSnapshot world, float scale = 1)
    {
        var buffer = new SnapshotBuffer(() => 0);
        buffer.Update(world);
        return new(buffer, new LinearMotionPredictor(), f.Session, uiScale: scale);
    }

    private static void Capture(SKSurface surface, string name)
    {
        if (Environment.GetEnvironmentVariable("DSS_NAVIGATION_RENDER_DIR") is not { Length: > 0 } path) return;
        using var image = surface.Snapshot();
        using var png = image.Encode(SKEncodedImageFormat.Png, 100);
        File.WriteAllBytes(Path.Combine(path, name + ".png"), png.ToArray());
    }

    private static void Click(GameSessionScreen s, float x, float y)
    {
        s.OnMouseDown(x, y);
        s.OnMouseUp(x, y);
    }

    [Theory]
    [InlineData(FlightRequest.CoastIntercept, 238)]
    [InlineData("Match", 274)]
    public async Task PreviewAndActiveContactUseSameThrottle(string kind, int menuY)
    {
        await using var f = new Fixture();
        var scene = Scene(f);
        string motor = GameSessionScreen.CurrentMotor(scene);
        using var surface = SKSurface.Create(new SKImageInfo(1920, 1080));
        async Task<long> Estimate(FlightState order, bool preview)
        {
            var s = Screen(f, scene with { Flight = order });
            void Render() => s.Render(surface.Canvas, 1920, 1080);
            Render();
            if (preview)
            {
                Click(s, 188, 97);
                Render();
                Click(s, 425, menuY);
                Render();
            }
            using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(15));
            while (s.NavigationEtaMs == null)
            {
                await Task.Delay(20, timeout.Token);
                Render();
            }
            Capture(surface, kind + (preview ? "Preview" : "Active"));
            return s.NavigationEtaMs.Value;
        }
        long preview = await Estimate(new("speed", f.Player.ObjectId, motor,
            new(FlightModes.SetSpeed, SpeedMps: 5000), Axes: FlightAxes.Speed), true);
        var order = new FlightState("active", f.Player.ObjectId, motor,
            new(FlightModes.Intercept, InterceptKind: kind, PilotSpeed: true), scene.SelectedObjectId, PilotTargetMps: 5000);
        long active = await Estimate(order, false);
        Assert.Equal(active, preview);
        if (kind == "Match")
        {
            var actual = PilotNavigation.Step(new(order, scene.Objects[0], scene.Objects[1],
                .04, .04, 6, 4, scene.MotionTimeMs, 80000));
            Assert.Equal(FlightStatus.Completed, actual.State.Status);
            Assert.Equal(actual.UsedMs, active);
            Assert.InRange(active, 64600, 64800);
        }
        else Assert.True(active > 80000);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task ExistingEditorRestartsOnlyEditedRoutes(bool edit)
    {
        await using var f = new Fixture();
        var scene = Scene(f);
        var ship = f.Player;
        var request = new FlightRequest(FlightModes.Route, Points: [new(ship.X, ship.Y + 100),
            new(ship.X + 1200, ship.Y - 2000), new(ship.X, ship.Y - 4000)], FinalMode: FlightFinal.Pass, PilotSpeed: true);
        var paused = RoutePlan.Select(new("previous", ship.ObjectId, GameSessionScreen.CurrentMotor(scene), request), 1)
            with { Status = FlightStatus.Paused, Axes = FlightAxes.None, Phase = "Manual" };
        var s = Screen(f, scene with { Flight = paused });
        using var surface = SKSurface.Create(new SKImageInfo(1920, 1080));
        void Render() => s.Render(surface.Canvas, 1920, 1080);
        Render();
        Assert.Null(s.NavigationEtaMs);
        Assert.Contains("navigation-point", s.OffscreenMarkerIds);
        s.OnKeyDown(Key.F);
        Assert.True(s.CameraPixelsPerWorldUnit < 1);
        Render();
        Assert.DoesNotContain("navigation-point", s.OffscreenMarkerIds);
        if (!edit) Capture(surface, "Paused");
        Click(s, 70, 90);
        Render();
        if (!edit) Capture(surface, "Editor");
        var bounds = GameSessionScreen.EditorBounds(1920, 2);
        if (edit)
        {
            Click(s, bounds.Left + 150, bounds.Top + 88);
            Render();
        }
        Click(s, bounds.Left + 80, bounds.Top + 195);
        var sent = Assert.Single(f.Commands).Flight!;
        Assert.Equal(edit ? FlightModes.Route : FlightModes.Resume, sent.Mode);
        if (edit) Assert.Equal(new[] { request.Points[2], request.Points[1] }, sent.Points.ToArray());
        else Assert.Equal(paused.Id, sent.ExpectedId);
    }

    [Fact]
    public async Task CompactMapKeepsPlayerVisibleAndMenuAboveToolbar()
    {
        using var locale = Localization.UseLocaleForTests("Russian");
        await using var f = new Fixture();
        var scene = Scene(f);
        var s = Screen(f, scene, 1.5f);
        using var surface = SKSurface.Create(new SKImageInfo(1280, 720));
        void Render() => s.Render(surface.Canvas, 1280, 720);
        Render();
        Render();
        float x = (float)((f.Player.X - s.CameraFocusX) * s.CameraPixelsPerWorldUnit + 640);
        float y = (float)((f.Player.Y - s.CameraFocusY) * s.CameraPixelsPerWorldUnit + 360);
        Assert.True(s.AvailableMapRect().Contains(x, y));
        Capture(surface, "Compact");
        Click(s, 458, 136);
        Render();
        Click(s, 720, 465);
        Render();
        Capture(surface, "Directions");
        Click(s, 660, 338);
        s.OnKeyDown(Key.Number8);
        s.OnKeyDown(Key.Enter);
        Render();
        Click(s, 480, 165);
        var sent = Assert.Single(f.Commands).Flight!;
        Assert.Equal(FlightModes.OrbitObject, sent.Mode);
        Assert.True(sent.Clockwise);
        Assert.Equal(8, sent.DistanceKm);
    }

    [Fact]
    public void ShortPassEstimateEndsAtWaypointDuringBraking()
    {
        var order = RoutePlan.Select(new("pass", "p", "m",
            new(FlightModes.Route, Points: [new(0, -5)], FinalMode: FlightFinal.Pass, PilotSpeed: true),
            PilotTargetMps: 0), 0);
        var frame = new FlightFrame(order, new("p", 0, 0, 1, 0), null, .04, .04, 6, 4, 0, 0);
        var line = NavigationTrajectoryProjector.ProjectRoute(frame);
        Assert.Equal(FlightStatus.Completed, line.Final.Status);
        Assert.Equal(FlightModes.Route, line.Final.Request.Mode);
        Assert.InRange(line.Leg!.Value.Ms, 505, 506);
        Assert.InRange(line.Leg.Value.Km, .5, .501);
    }

    [Fact]
    public void FirstFrameOfRangeKeepsShipOutOfToolbar()
    {
        using var locale = Localization.UseLocaleForTests("Russian");
        var path = Path.Combine(AppContext.BaseDirectory, "Scenarios", "Default_500", "scenario.json");
        using var e = DeepSpaceSaga.Engine.Content.EngineContentLoader.CreateEngineFromScenarioFile(
            DefaultSystemContentTests.Settings, path, 42);
        var scene = e.CaptureSnapshot();
        var player = Assert.Single(scene.Objects, o => o.ObjectId == scene.PlayerShipObjectId);
        var buffer = new SnapshotBuffer(() => 0);
        buffer.Update(scene);
        var s = new GameSessionScreen(buffer, new LinearMotionPredictor(), uiScale: 1.5f);
        using var surface = SKSurface.Create(new SKImageInfo(1280, 720));
        for (int i = 0; i < 2; i++)
        {
            s.Render(surface.Canvas, 1280, 720);
            float x = (float)((player.X - s.CameraFocusX) * s.CameraPixelsPerWorldUnit + 640);
            float y = (float)((player.Y - s.CameraFocusY) * s.CameraPixelsPerWorldUnit + 360);
            Assert.True(s.AvailableMapRect().Contains(x, y), $"{x} {y} vs {s.AvailableMapRect()}");
        }
        Capture(surface, "Default500");
    }

    [Fact]
    public async Task WaitingOrbitShowsItsReason()
    {
        using var locale = Localization.UseLocaleForTests("Russian");
        await using var f = new Fixture();
        var scene = Scene(f);
        var order = new FlightState("orbit", f.Player.ObjectId, GameSessionScreen.CurrentMotor(scene),
            new(FlightModes.OrbitObject, DistanceKm: 1, Clockwise: true, PilotSpeed: true),
            scene.SelectedObjectId, Phase: "OrbitEntry", Reason: "orbit_impossible");
        var s = Screen(f, scene with { Flight = order });
        using var surface = SKSurface.Create(new SKImageInfo(1920, 1080));
        s.Render(surface.Canvas, 1920, 1080);
        Assert.Equal(Localization.Get("Flight.OrbitSpeed"), s.NavigationHint.Detail);
        Capture(surface, "Orbit");
    }

    [Theory]
    [InlineData(1, FlightModes.AlignTo)]
    [InlineData(2, FlightModes.SetSpeed)]
    public async Task SingleAxisSyncUsesPilotControls(int row, string mode)
    {
        await using var f = new Fixture();
        var s = Screen(f, Scene(f));
        using var surface = SKSurface.Create(new SKImageInfo(1920, 1080));
        s.Render(surface.Canvas, 1920, 1080);
        Click(s, 100, 142);
        s.Render(surface.Canvas, 1920, 1080);
        Click(s, 425, 238 + row * 36);
        var sent = Assert.Single(f.Commands).Flight!;
        Assert.Equal(mode, sent.Mode);
        if (row == 1) Assert.Equal(112, sent.HeadingDeg);
        else Assert.Equal(1800, sent.SpeedMps);
    }
}
