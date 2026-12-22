using DeepSpaceSaga.Client.UI.Screens.GameSession;
using DeepSpaceSaga.Contracts;
using DeepSpaceSaga.Motion;
using SkiaSharp;

namespace DeepSpaceSaga.Client.Tests;

public sealed class PausedForecastTests
{
    private static ObjectMotionSnapshot Republish(ObjectMotionSnapshot ship, int health = 90) =>
        ship with { ModuleHealth = [new("engine", "Main", health, 100, false)] };

    private static FlightFrame Start(FlightRequest request) =>
        new(new("flight", "p", "engine", request, "rock", PilotTargetMps: 4000),
            Republish(new("p", 0, 0, .5, 0)), new("rock", 0, -2500, 1, 0), .04, .04, 6, 4, 13740, 0);

    [Theory]
    [InlineData(FlightModes.Intercept, "Match")]
    [InlineData(FlightModes.Intercept, FlightRequest.CoastIntercept)]
    [InlineData(FlightModes.KeepDistance, null)]
    [InlineData(FlightModes.Follow, null)]
    [InlineData(FlightModes.OrbitObject, null)]
    [InlineData(FlightModes.Escape, null)]
    public async Task RepeatedPublicationsKeepThePendingStepAndCompletedPath(string mode, string? kind)
    {
        var frame = Start(new(mode, PilotSpeed: true, InterceptKind: kind,
            DistanceKm: mode is FlightModes.Escape or FlightModes.Intercept ? null : 100,
            Clockwise: mode == FlightModes.OrbitObject ? true : null));
        var cache = new ManeuverForecastCache();
        var preview = cache.Get(frame);
        var copy = frame with { Ship = Republish(frame.Ship) };
        Assert.NotEqual(frame.Ship, copy.Ship);
        Assert.Same(preview, cache.FirstStep(copy));

        using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(15));
        var expected = NavigationTrajectoryProjector.ProjectContact(frame);
        var result = cache.Get(copy);
        while (result.Points.Count != expected.Points.Count || result.Leg != expected.Leg)
        {
            await Task.Delay(5, timeout.Token);
            result = cache.Get(copy);
        }
        Assert.Equal(expected.Points, result.Points);
        Assert.Equal(expected.JoinMs, result.JoinMs);
        Assert.Same(result, cache.Get(frame with { Ship = Republish(frame.Ship, 85) }));
        Assert.Same(result, cache.Get(frame with { Target = frame.Target! with { DisplayName = "Observed" } }));
        Assert.NotSame(result, cache.Get(frame with { TurnDegS = 3 }));
        cache.Clear();
    }

    [Fact]
    public async Task MeetingKeepsVerifiedTailDuringRefreshButDropsItForNewCourse()
    {
        var start = Start(new(FlightModes.Intercept, PilotSpeed: true, InterceptKind: "Match"));
        start = start with
        {
            Ship = start.Ship with { SpeedKmS = 3.917 },
            Target = new("rock", -242, 176, 4.727848487271299, 1.4583474299805843),
            State = start.State with { PilotTargetMps = 5900 }
        };
        var cache = new ManeuverForecastCache();
        using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(10));
        var line = cache.Get(start);
        while (line.Leg == null)
        {
            await Task.Delay(5, timeout.Token);
            line = cache.Get(start);
        }
        // A 15 m discrepancy forces the 10 m sample check to refresh.
        // The previous curve still passes the 50 m segment check.
        var step = PilotNavigation.Step(start with { DeltaMs = 250 });
        var next = start with
        {
            Ship = step.Ship with { X = step.Ship.X + .15 }, State = step.State,
            MotionTimeMs = start.MotionTimeMs + 250, Target = MeetingPlan.TargetAt(start, 250)
        };
        var sample = PilotNavigation.Step(start with { DeltaMs = 100 });
        var predicted = start with
        {
            Ship = sample.Ship, State = sample.State, MotionTimeMs = start.MotionTimeMs + 100,
            Target = MeetingPlan.TargetAt(start, 100)
        };
        var first = cache.Get(predicted);
        var paused = predicted with { State = sample.State with { TravelledKm = sample.DistanceKm } };
        Assert.Equal(line.Leg.Value.Ms - 100, cache.Get(paused).Leg?.Ms);
        Assert.Equal(first.Points, cache.Get(paused).Points);
        var carried = cache.Get(next);
        Assert.Equal(line.Leg.Value.Ms - 250, carried.Leg?.Ms);
        Assert.Equal(line.Points[^1], carried.Points[^1]);
        Assert.Same(carried, cache.FirstStep(next));
        var changed = next with { Target = next.Target! with { Direction = 90 } };
        Assert.Null(cache.Get(changed).Leg);
        cache.Clear();
    }

    [Fact]
    public void RebuiltWaypointsReuseTheLineButNewGuidanceAndMotionInvalidateIt()
    {
        var f = Start(new(FlightModes.Route, Points: [new(0, -2000)], FinalMode: FlightFinal.Stop));
        f = f with { State = RoutePlan.Select(f.State with { PilotTargetMps = null, TargetId = null }, 0), Target = null };
        var cache = new NavigationTrajectoryProjector.ForecastCache();
        var line = cache.Get(f, new(FreeKg: 90), null);
        var rebuilt = f with
        {
            Ship = Republish(f.Ship),
            State = f.State with { Request = f.State.Request with { Points = [new(0, -2000)] } }
        };
        Assert.Same(line, cache.Get(rebuilt, new(FreeKg: 85), null));
        Assert.Equal(1, cache.Calculations);
        Assert.NotSame(line, cache.Get(rebuilt, new(BoundaryKm: 150), null));
        foreach (var change in new[]
        {
            f with { MotionTimeMs = f.MotionTimeMs + 1 },
            f with { AccelerationKmS2 = .02 },
            f with { Ship = f.Ship with { Direction = 5 } },
            f with { Ship = f.Ship with { TurnHoldRateDegPerSec = 1 } },
            f with { Ship = f.Ship with { SpeedKmS = 1 } },
            f with { State = f.State with { Request = f.State.Request with { Points = [new(1, -2000)] } } }
        })
        {
            var original = cache.Get(f, null, null);
            Assert.NotSame(original, cache.Get(change, null, null));
        }
    }

    private sealed class CountingPredictor(string playerId) : IMotionPredictor
    {
        private readonly LinearMotionPredictor _predictor = new();
        internal int Projections { get; private set; }

        public ObjectMotionSnapshot Predict(ObjectMotionSnapshot state, long elapsedMs)
        {
            if (state.ObjectId == playerId && elapsedMs == FutureTrajectoryProjector.FutureTrajectoryHorizonMs)
                Projections++;
            return _predictor.Predict(state, elapsedMs);
        }
    }

    [Fact]
    public async Task PausedDriftReusesPlayerProjectionUntilViewportChanges()
    {
        await using var fixture = new ManualManeuverInputTests.Fixture();
        var predictor = new CountingPredictor(fixture.Player.ObjectId);
        var screen = new GameSessionScreen(fixture.Session.Buffer, predictor, fixture.Session);
        using var surface = SKSurface.Create(new SKImageInfo(1920, 1200));
        screen.Render(surface.Canvas, 1920, 1200);
        int first = predictor.Projections;
        Assert.True(first > 0);
        fixture.Emit();
        screen.Render(surface.Canvas, 1920, 1200);
        Assert.Equal(first, predictor.Projections);
        screen.Render(surface.Canvas, 1720, 1200);
        Assert.True(predictor.Projections > first);
    }

    [Fact]
    public async Task PausedDashboardNeverLosesTheMeetingBetweenSnapshotPublications()
    {
        await using var fixture = new ManualManeuverInputTests.Fixture();
        var world = fixture.Screen.FrameEvidenceSnapshot!;
        var player = fixture.Player with { X = 0, Y = 0, SpeedKmS = .5, Direction = 0, MaxSpeedKmS = 6 };
        var target = Assert.Single(world.Objects, o => o.ObjectId != player.ObjectId) with
        {
            X = 0,
            Y = -2500,
            SpeedKmS = 1,
            Direction = 0
        };
        var frame = Start(new(FlightModes.Intercept, InterceptKind: "Match", PilotSpeed: true));
        var snapshot = world with
        {
            SelectedObjectId = target.ObjectId,
            Objects = [Republish(player), target],
            Flight = frame.State with { ObjectId = player.ObjectId, TargetId = target.ObjectId },
            SimulationTimeMs = frame.MotionTimeMs,
            CurrentSpeed = SimulationSpeed.Speed0,
            InstalledModules = [.. world.InstalledModules.Select(m => m.EngineMotion == null ? m :
                m with { EngineMotion = new(6, .04, 4) })]
        };
        var buffer = fixture.Session.Buffer;
        buffer.Update(snapshot);
        var screen = new GameSessionScreen(buffer, new LinearMotionPredictor(), fixture.Session);
        using var surface = SKSurface.Create(new SKImageInfo(1920, 1200));
        using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(15));
        do
        {
            screen.Render(surface.Canvas, 1920, 1200);
            if (screen.NavigationEtaMs == null) await Task.Delay(10, timeout.Token);
        } while (screen.NavigationEtaMs == null);
        var eta = screen.NavigationEtaMs;
        var end = screen.DisplayedPlayerTrajectoryEnd;
        var hint = screen.NavigationHint;
        Assert.NotNull(end);
        for (ulong i = 1; i <= 4; i++)
        {
            buffer.Update(snapshot with { SnapshotSequence = snapshot.SnapshotSequence + i, Objects = [Republish(player), target] });
            screen.Render(surface.Canvas, 1920, 1200);
            Assert.Equal(eta, screen.NavigationEtaMs);
            Assert.Equal(end, screen.DisplayedPlayerTrajectoryEnd);
            Assert.Equal(hint, screen.NavigationHint);
        }
        Assert.Empty(fixture.Commands);
    }
}
