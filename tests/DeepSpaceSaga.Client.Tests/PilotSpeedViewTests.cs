using DeepSpaceSaga.Client.UI.Screens.GameSession;
using DeepSpaceSaga.Contracts;
using DeepSpaceSaga.Motion;
using SkiaSharp;

namespace DeepSpaceSaga.Client.Tests;

public sealed class PilotSpeedViewTests
{
    [Fact]
    public void ForecastUsesActualSpeedAndRecoversWhenTheSameTargetIsReachableAgain()
    {
        var player = new ObjectMotionSnapshot("p", 0, 0, 2, 0, RenderObjectType: SpaceObjectType.PlayerShip);
        var asteroid = new ObjectMotionSnapshot("a", 110, -400, 1, 0, RenderObjectType: SpaceObjectType.Asteroid);
        var flight = new FlightState("track", "p", "m",
            new(FlightModes.Intercept, InterceptKind: FlightRequest.CoastIntercept, PilotSpeed: true), "a", PilotTargetMps: 5000);
        var world = new AuthoritativeSnapshot(1, 0, SimulationSpeed.Speed0, [player, asteroid], "p",
            InstalledModules: [new("m", "engine", "drive", 0, [], EngineMotion: new(6, .4, 4))], Flight: flight);
        var buffer = new SnapshotBuffer(() => 0);
        var screen = new GameSessionScreen(buffer, new LinearMotionPredictor(), timestampProvider: () => 0);
        using var bitmap = new SKBitmap(1280, 720);
        using var canvas = new SKCanvas(bitmap);
        FutureTrajectoryPoint? Render(ulong sequence, double speed)
        {
            buffer.Update(world with { SnapshotSequence = sequence, Objects = [player with { SpeedKmS = speed }, asteroid] });
            screen.Render(canvas, 1280, 720);
            Assert.Empty(screen.ExternalPlayerTrajectory);
            return screen.DisplayedPlayerTrajectoryEnd;
        }
        var initial = Render(1, 2);
        Assert.NotNull(initial);
        // The pilot's 5 km/s preset cannot be used as the speed of this preview.
        var pursuit = PilotNavigation.Step(new(flight with { PilotTargetMps = null }, player with { SpeedKmS = .5 },
            asteroid, .4, .4, 6, 4, 0, NavigationTrajectoryProjector.FutureTrajectoryHorizonMs));
        Assert.True(pursuit.Ship.X > 0);
        Assert.Null(pursuit.State.MeetingMs);
        Assert.Equal(new FutureTrajectoryPoint(pursuit.Ship.X, pursuit.Ship.Y), Render(2, .5));
        Assert.NotEqual(initial, Render(3, 3));
        Assert.Equal(initial, Render(4, 2));
    }

    [Theory]
    [InlineData(FlightFinal.Pass)]
    [InlineData(FlightFinal.Stop)]
    public void RoutePreviewUsesCruisingSpeedAndTheSelectedFinish(string finish)
    {
        var request = new FlightRequest(FlightModes.Route, Points: [new(0, -600)], FinalMode: finish, PilotSpeed: true);
        var frame = new FlightFrame(RoutePlan.Select(new("id", "p", "motor", request), 0),
            new("p", 0, 0, 2, 0), null, .4, .4, 6, 4, 0, 0);
        var route = NavigationTrajectoryProjector.ProjectRoute(frame);
        Assert.Equal(finish == FlightFinal.Pass ? 30000 : 32500, route.Leg!.Value.Ms);
        Assert.Equal(-600, route.Points[^1].Y, 5);
        Assert.Equal(60, route.Leg.Value.Km, 5);
    }
}
