using System.Collections.Immutable;
using System.Diagnostics;
using DeepSpaceSaga.Client.UI.Screens.GameSession;
using DeepSpaceSaga.Contracts;
using DeepSpaceSaga.Motion;
using SkiaSharp;
using Fixture = DeepSpaceSaga.Client.Tests.ManualManeuverInputTests.Fixture;

namespace DeepSpaceSaga.Client.Tests;

public sealed class NavigationDashboardTests
{
    private static AuthoritativeSnapshot Selected(Fixture f)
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
            SelectedObjectId = target.ObjectId,
            Objects = [ship, target],
            InstalledModules = world.InstalledModules.Select(m => m.EngineMotion == null ? m :
                m with { EngineMotion = new(6, .04, 4) }).ToImmutableArray()
        };
    }

    [Theory]
    [InlineData("Russian", 2560, 1440, 1f)]
    [InlineData("English", 1920, 1080, 1f)]
    [InlineData("Russian", 1280, 720, 1f)]
    [InlineData("Russian", 1280, 720, 1.5f)]
    public async Task AllButtonsHaveLiveHintsWithoutIssuingOrders(string language, int width, int height, float scale)
    {
        using var locale = Localization.UseLocaleForTests(language);
        await using var f = new Fixture();
        var world = Selected(f);
        var buffer = f.Session.Buffer;
        buffer.Update(world);
        var s = new GameSessionScreen(buffer, new LinearMotionPredictor(), f.Session, uiScale: scale);
        using var surface = SKSurface.Create(new SKImageInfo(width, height));
        void Render() => s.Render(surface.Canvas, width, height);
        Render();
        var panel = s.NavigationBounds;
        Assert.False(panel.IsEmpty);
        if (width == 2560) Assert.Equal(SKRect.Create(664, 1280, 1232, 152), panel);
        if (width == 1280 && scale == 1) Assert.False(s.MapToolbarRect.Contains(640, 420));
        foreach (var other in new[] { s.MapToolbarRect, s.LastPanelRect, s.LastSpeedPanelRect,
            s.LastMechanicsPanelRect, s.CommandsPanel.BodyRect, s.ObjectInfoPanel.BodyRect })
            Assert.False(panel.IntersectsWith(other), $"{panel} / {other}");

        SKRect[] buttons = [s.StopButton, s.SyncSpeedButton, s.FullSpeedButton, s.HoldSpeedButton,
            s.ApproachToButton, s.InterceptButton, s.RendezvousButton, s.CancelManeuverButton,
            s.TurnLeftButton, s.SyncCourseButton, s.TurnRightButton, s.HoldCourseButton];
        float right = s.SpeedDial.Right;
        foreach (var button in buttons)
        {
            Assert.Equal(button.Width, button.Height);
            Assert.Equal(buttons[0].Size, button.Size);
            Assert.Equal(buttons[0].Bottom, button.Bottom);
            Assert.True(button.Left > right && button.Right < s.CourseDial.Left);
            right = button.Right;
        }
        float gap = (s.ApproachToButton.Right + s.InterceptButton.Left) / 2 * scale;
        s.OnMouseDown(gap, s.InterceptButton.MidY * scale);
        s.OnMouseUp(gap, s.InterceptButton.MidY * scale);
        Assert.Empty(f.Commands);

        string Hover(SKRect rect, string expected)
        {
            Assert.True(panel.Contains(rect));
            s.OnMouseMove(rect.MidX * scale, rect.MidY * scale);
            Render();
            Assert.Equal(Localization.Get("Flight." + expected), s.NavigationHint.Title);
            Assert.DoesNotContain("Flight.", s.NavigationHint.Title + s.NavigationHint.Detail);
            Assert.False(string.IsNullOrWhiteSpace(s.NavigationHint.Detail));
            return s.NavigationHint.Detail;
        }
        Assert.Contains("128", Hover(s.StopButton, "Stop"));
        Assert.Contains("35", Hover(s.SyncSpeedButton, "MatchTargetSpeed"));
        Assert.Contains("70", Hover(s.FullSpeedButton, "FullSpeed"));
        Assert.Contains("53%", Hover(s.HoldSpeedButton, "FreezeSpeed"));
        Assert.Contains("33°", Hover(s.TurnLeftButton, "TurnLeft"));
        Assert.Contains("35°", Hover(s.TurnRightButton, "TurnRight"));
        Assert.Contains("34°", Hover(s.HoldCourseButton, "FreezeCourse"));
        Assert.Contains("112°", Hover(s.ApproachToButton, "ApproachTo"));
        Assert.Contains(language == "Russian" ? "42,8" : "42.8", Hover(s.InterceptButton, "NavigationIntercept"));
        Hover(s.RendezvousButton, "Rendezvous");
        Hover(s.CancelManeuverButton, "Cancel");
        var detail = Hover(s.SyncCourseButton, "TargetCourse");
        Assert.Contains("+78°", detail);
        Assert.Contains(language == "Russian" ? "19,5" : "19.5", detail);
        buffer.Update(world with { SnapshotSequence = world.SnapshotSequence + 1,
            Objects = [world.Objects[0], world.Objects[1] with { Direction = 350 }] });
        Render();
        Assert.Contains("-44°", s.NavigationHint.Detail);
        s.OnMouseMove(panel.MidX * scale, panel.MidY * scale);
        Render();
        Assert.NotEqual(detail, s.NavigationHint.Detail);
        s.OnMouseDown(panel.MidX * scale, panel.MidY * scale);
        s.OnMouseUp(panel.MidX * scale, panel.MidY * scale);
        Assert.Empty(f.Commands);
    }

    [Fact]
    public async Task PlayerCardShowsAuroraAndContactKeepsItsOwnImage()
    {
        await using var f = new Fixture();
        var world = Selected(f);
        var folder = Path.Combine(AppContext.BaseDirectory, "Images", "CelestialObjects", "Spacecraft");
        var atlas = Path.Combine(folder, "shuttle-04-atlas.png");
        f.Session.Buffer.Update(world with
        {
            Objects = [world.Objects[0] with { Image = atlas }, world.Objects[1] with { Image = atlas }]
        });
        var screen = new GameSessionScreen(f.Session.Buffer, new LinearMotionPredictor(), f.Session);
        using var surface = SKSurface.Create(new SKImageInfo(2560, 1440));
        screen.Render(surface.Canvas, 2560, 1440);
        using var panel = surface.Snapshot(SKRectI.Round(screen.NavigationBounds));
        using var pixels = SKBitmap.FromImage(panel);

        void CheckCard(int x, float inset, string file)
        {
            using var sprite = SKBitmap.Decode(file);
            Assert.NotNull(sprite);
            using var expected = new SKBitmap(84, 84);
            using var canvas = new SKCanvas(expected);
            canvas.Clear(pixels.GetPixel(x + 4, 12));
            using var paint = new SKPaint { FilterQuality = SKFilterQuality.Medium, IsAntialias = true };
            canvas.DrawBitmap(sprite, SKRect.Create(inset, inset, 73, 73), paint);
            Assert.Equal(expected.GetPixel(42, 42), pixels.GetPixel(x + 42, 50));
            Assert.Equal(expected.GetPixel(56, 50), pixels.GetPixel(x + 56, 58));
        }

        CheckCard(144, 6, Path.Combine(folder, "shuttle-01-aurora.png"));
        CheckCard(832, 5.5f, atlas);
    }

    [Fact]
    public async Task AmberAtlasShowsActiveInterceptAndSeparateSquareButtons()
    {
        using var locale = Localization.UseLocaleForTests("Russian");
        await using var f = new Fixture();
        var world = Selected(f);
        var request = new FlightRequest(FlightModes.Intercept, InterceptKind: FlightRequest.CoastIntercept, PilotSpeed: true);
        var buffer = f.Session.Buffer;
        buffer.Update(world with { Flight = new("track", f.Player.ObjectId, "motor", request, world.SelectedObjectId) });
        var screen = new GameSessionScreen(buffer, new LinearMotionPredictor(), f.Session);
        using var surface = SKSurface.Create(new SKImageInfo(2560, 1440));
        screen.Render(surface.Canvas, 2560, 1440);
        screen.OnMouseMove(screen.SyncCourseButton.MidX, screen.SyncCourseButton.MidY);
        screen.Render(surface.Canvas, 2560, 1440);
        var bounds = screen.NavigationBounds;
        var intercept = screen.InterceptButton;
        Assert.Equal(42f, intercept.Width);
        using var image = surface.Snapshot();
        using var pixels = SKBitmap.FromImage(image);
        SKColor At(SKRect tile, int dx, int dy) => pixels.GetPixel((int)tile.MidX + dx, (int)tile.MidY + dy);
        // Active order has a gold underline. The neighbouring approach tile is idle.
        Assert.True(At(intercept, 0, 17).Red > 180);
        Assert.True(At(screen.ApproachToButton, 0, 17).Red < 100);
        // Straight vertical thrust vector below the horizontal target vector.
        Assert.True(At(intercept, 7, 8).Red > 180);
        Assert.True(At(intercept, 7, 0).Red > 180);
        Assert.True(At(intercept, -7, 8).Red < 120);
        Assert.Empty(f.Commands);

        if (Environment.GetEnvironmentVariable("DSS_AMBER_RENDER_DIR") is { Length: > 0 } directory)
        {
            Directory.CreateDirectory(directory);
            using var panel = surface.Snapshot(SKRectI.Round(bounds));
            File.WriteAllBytes(Path.Combine(directory, "Panel.png"), panel.Encode(SKEncodedImageFormat.Png, 100).ToArray());
            File.WriteAllBytes(Path.Combine(directory, "Map.png"), image.Encode(SKEncodedImageFormat.Png, 100).ToArray());
        }
    }

    [Fact]
    public async Task ForecastSweepPausesForTwoSecondsBetweenPasses()
    {
        using var locale = Localization.UseLocaleForTests("Russian");
        // Hold motion fixed while advancing the UI clock independently.
        await using var f = new Fixture(new SnapshotBuffer(() => 0));
        var world = Selected(f) with { CurrentSpeed = SimulationSpeed.Speed1 };
        var request = new FlightRequest(FlightModes.Intercept, InterceptKind: FlightRequest.CoastIntercept, PilotSpeed: true);
        var buffer = f.Session.Buffer;
        buffer.Update(world with { Flight = new("track", f.Player.ObjectId, "motor", request, world.SelectedObjectId) });
        long ticks = 0;
        var screen = new GameSessionScreen(buffer, new LinearMotionPredictor(), f.Session, () => ticks);
        using var surface = SKSurface.Create(new SKImageInfo(2560, 1440));
        SKBitmap Frame(int ms)
        {
            ticks = ms * Stopwatch.Frequency / 1000;
            screen.Render(surface.Canvas, 2560, 1440);
            var panel = screen.NavigationBounds;
            using var image = surface.Snapshot(SKRectI.Create((int)panel.Left + 408, (int)panel.Top + 8, 218, 72));
            return SKBitmap.FromImage(image);
        }

        using var first = Frame(500);
        using var later = Frame(1500);
        using var pause = Frame(2000);
        using var middle = Frame(3000);
        using var end = Frame(3999);
        using var restart = Frame(4000);
        using var repeat = Frame(4500);
        Assert.True(screen.NavigationEtaMs > 0);
        Assert.Equal(pause.Pixels, middle.Pixels);
        Assert.Equal(pause.Pixels, end.Pixels);
        Assert.True(restart.GetPixel(2, 4).Blue > pause.GetPixel(2, 4).Blue + 70);
        Assert.Equal(first.Pixels, repeat.Pixels);
        // At quarter and three-quarter time the beam crosses these columns.
        foreach (int y in new[] { 4, 67 })
        {
            Assert.True(first.GetPixel(55, y).Blue > later.GetPixel(55, y).Blue + 100);
            Assert.True(later.GetPixel(162, y).Blue > first.GetPixel(162, y).Blue + 100);
        }
        Assert.Equal(first.GetPixel(55, 1), later.GetPixel(55, 1));
        Assert.Equal(first.GetPixel(162, 70), later.GetPixel(162, 70));
        // The route between the two beam positions has been refreshed.
        static int PathBlue(SKBitmap frame) => Enumerable.Range(2, 68).Max(y => frame.GetPixel(85, y).Blue);
        Assert.True(PathBlue(later) > PathBlue(first) + 30);
        Assert.True(PathBlue(pause) > PathBlue(first) + 30);

        buffer.CurrentSpeed = SimulationSpeed.Speed0;
        using var pausedGame = Frame(5000);
        using var stillPaused = Frame(5500);
        Assert.Equal(pause.Pixels, pausedGame.Pixels);
        Assert.Equal(pause.Pixels, stillPaused.Pixels);
        buffer.CurrentSpeed = SimulationSpeed.Speed1;
        using var resumed = Frame(8500);
        Assert.Equal(first.Pixels, resumed.Pixels);

        buffer.Update(world with { SnapshotSequence = world.SnapshotSequence + 1 });
        using var idle = Frame(9000);
        using var stillIdle = Frame(9500);
        Assert.Null(screen.NavigationEtaMs);
        Assert.Equal(idle.Pixels, stillIdle.Pixels);
        Assert.Empty(f.Commands);
    }

    [Theory]
    [InlineData("ApproachTo")]
    [InlineData("Coast")]
    [InlineData("Match")]
    public async Task ContactForecastExpiresWhenContactIsLost(string kind)
    {
        using var locale = Localization.UseLocaleForTests("Russian");
        await using var f = new Fixture();
        var world = Selected(f);
        var target = world.SelectedObjectId!;
        var request = kind == "ApproachTo"
            ? new FlightRequest(FlightModes.Route, Points: [new(null, null, target)], FinalMode: FlightFinal.Pass, PilotSpeed: true)
            : new FlightRequest(FlightModes.Intercept, InterceptKind: kind == "Match" ? "Match" : FlightRequest.CoastIntercept, PilotSpeed: true);
        var order = new FlightState("track", f.Player.ObjectId, "motor", request, target);
        var buffer = f.Session.Buffer;
        buffer.Update(world with { Flight = order });
        var s = new GameSessionScreen(buffer, new LinearMotionPredictor(), f.Session);
        using var surface = SKSurface.Create(new SKImageInfo(1920, 1080));
        s.Render(surface.Canvas, 1920, 1080);
        Assert.NotNull(s.DisplayedPlayerTrajectoryEnd);
        Assert.True(s.NavigationEtaMs > 0);
        s.OnMouseMove(s.SyncSpeedButton.MidX, s.SyncSpeedButton.MidY);
        buffer.Update(world with { Objects = [world.Objects[0]], SnapshotSequence = world.SnapshotSequence + 1 });
        s.Render(surface.Canvas, 1920, 1080);
        Assert.Null(s.NavigationEtaMs);
        Assert.Equal("Выберите цель", s.NavigationHint.Detail);
        Assert.Empty(f.Commands);
    }
}
