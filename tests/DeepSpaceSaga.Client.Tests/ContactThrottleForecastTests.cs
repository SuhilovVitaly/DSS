using DeepSpaceSaga.Client.UI.Screens.GameSession;
using DeepSpaceSaga.Contracts;
using DeepSpaceSaga.Motion;

namespace DeepSpaceSaga.Client.Tests;

public sealed class ContactThrottleForecastTests
{
    private static FlightFrame Contact(string kind, double speed, double preset, double range = 250)
    {
        var flight = new FlightState("track", "p", "engine",
            new(FlightModes.Intercept, InterceptKind: kind, PilotSpeed: true), "rock", PilotTargetMps: preset);
        return new(flight, new("p", 0, 0, speed, 0), new("rock", 0, -10 * range, 1, 0),
            .04, .04, 6, 4, 13740, 0);
    }

    [Theory]
    [InlineData(FlightRequest.CoastIntercept, 0, 4000)]
    [InlineData("Match", 0, 4000)]
    [InlineData(FlightRequest.CoastIntercept, 4, 2000)]
    [InlineData("Match", 4, 2000)]
    public void ForecastFollowsPoweredFlightThenContinuesToActualCompletion(string kind, double speed, double preset)
    {
        var f = Contact(kind, speed, preset);
        var line = NavigationTrajectoryProjector.ProjectContact(f);
        var leg = Assert.IsType<FlightEstimatePlan.Leg>(line.Leg);
        var early = PilotNavigation.Step(f with { DeltaMs = 10000 });
        Assert.Contains(line.Points, p => Math.Abs(p.Y - early.Ship.Y) < .00001);
        Assert.Equal(FlightStatus.Running, PilotNavigation.Step(f with { DeltaMs = leg.Ms - 1 }).State.Status);
        var end = PilotNavigation.Step(f with { DeltaMs = leg.Ms });
        Assert.Equal(FlightStatus.Completed, end.State.Status);
        Assert.InRange(Math.Abs(leg.Km - end.DistanceKm), 0, .001);
        Assert.InRange(ArrivalPlan.Range(end.Ship, line.Points[^1].X, line.Points[^1].Y), 0, .001);
        var target = MeetingPlan.TargetAt(f, leg.Ms);
        Assert.InRange(ArrivalPlan.Range(end.Ship, target.X, target.Y), 0, .100001);
        if (kind == "Match") Assert.True(VelocityPlan.Compatible(end.Ship, target));
        else Assert.Equal(preset / 1000, end.Ship.SpeedKmS);
    }

    [Theory]
    [InlineData(2, 6000, 12)]
    [InlineData(4, 2000, 28)]
    public void InterceptDuringBurnStopsLineAtFirstContactAndLeavesThrottleActive(double speed, double preset, double gap)
    {
        var frame = Contact(FlightRequest.CoastIntercept, speed, preset, gap);
        var line = NavigationTrajectoryProjector.ProjectContact(frame);
        var ms = line.Leg!.Value.Ms;
        Assert.InRange(ms, 9800, 9999);
        Assert.Equal(FlightModes.Intercept, PilotNavigation.Step(frame with { DeltaMs = ms - 1 }).State.Request.Mode);
        var hit = PilotNavigation.Step(frame with { DeltaMs = ms });
        Assert.Equal(FlightModes.SetSpeed, hit.State.Request.Mode);
        Assert.Equal(preset, hit.State.Request.SpeedMps);
        Assert.Equal(hit.Ship.Y, line.Points[^1].Y, 6);
        Assert.Equal(MeetingPlan.TargetAt(frame, ms).Y, line.Final.MeetingY);
    }

    [Theory]
    [InlineData(FlightRequest.CoastIntercept)]
    [InlineData("Match")]
    public void BrakingToRestShowsStoppingPointWithoutInventingContact(string kind)
    {
        var frame = Contact(kind, 4, 0);
        var line = NavigationTrajectoryProjector.ProjectContact(frame);
        Assert.Null(line.Leg);
        Assert.Equal(-2000, line.Points[^1].Y, 5);
        Assert.Equal(FlightStatus.Running, line.Final.Status);
    }

    [Theory]
    [InlineData(FlightRequest.CoastIntercept)]
    [InlineData("Match")]
    public async Task DashboardUsesActiveBurnAndInvalidatesEtaWhenThrottleChanges(string kind)
    {
        await using var fixture = new ManualManeuverInputTests.Fixture();
        var world = fixture.Screen.FrameEvidenceSnapshot!;
        var frame = Contact(kind, .5, 4000);
        var player = fixture.Player with { X = 0, Y = 0, SpeedKmS = .5, Direction = 0, MaxSpeedKmS = 6 };
        var target = Assert.Single(world.Objects, o => o.ObjectId != player.ObjectId) with
        {
            X = 0, Y = frame.Target!.Y, SpeedKmS = 1, Direction = 0
        };
        var flight = frame.State with { ObjectId = player.ObjectId, TargetId = target.ObjectId };
        var snapshot = world with
        {
            SelectedObjectId = target.ObjectId, Flight = flight, Objects = [player, target],
            SimulationTimeMs = frame.MotionTimeMs, CurrentSpeed = SimulationSpeed.Speed0,
            InstalledModules = [.. world.InstalledModules.Select(m => m.EngineMotion == null ? m :
                m with { EngineMotion = new(6, .04, 4) })]
        };
        var buffer = fixture.Session.Buffer;
        buffer.Update(snapshot);
        var screen = new GameSessionScreen(buffer, new LinearMotionPredictor(), fixture.Session);
        using var surface = SkiaSharp.SKSurface.Create(new SkiaSharp.SKImageInfo(1920, 1200));
        using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(15));
        do
        {
            screen.Render(surface.Canvas, 1920, 1200);
            if (screen.NavigationEtaMs == null) await Task.Delay(20, timeout.Token);
        } while (screen.NavigationEtaMs == null);
        Assert.Equal(NavigationTrajectoryProjector.ProjectContact(frame).Leg!.Value.Ms, screen.NavigationEtaMs);
        buffer.Update(snapshot with
        {
            SnapshotSequence = snapshot.SnapshotSequence + 1,
            Flight = flight with { PilotTargetMps = 0 }
        });
        screen.Render(surface.Canvas, 1920, 1200);
        Assert.Null(screen.NavigationEtaMs);
        Assert.Empty(fixture.Commands);
    }
}
