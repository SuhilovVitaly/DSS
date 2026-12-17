using System.Collections.Immutable;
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
