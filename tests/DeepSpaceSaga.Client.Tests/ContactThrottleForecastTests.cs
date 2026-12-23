using DeepSpaceSaga.Client.UI.Screens.GameSession;
using DeepSpaceSaga.Contracts;
using Silk.NET.Input;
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
    [InlineData(.7, -190, -64, 1.220487426888526, 347.5059144714721, 62760)]
    [InlineData(3.917, -242, 176, 4.727848487271299, 1.4583474299805843, 34760)]
    public void BurnAlreadyInProgressAcquiresAtNextPhysicalSecond(double speed, double x, double y,
        double targetSpeed, double direction, long eta)
    {
        var frame = Contact("Match", speed, 5900);
        frame = frame with
        {
            State = frame.State with { Phase = "Closing" },
            Target = new("rock", x, y, targetSpeed, direction)
        };
        // From 13740 ms the next decision is 260 ms away, inside the second forecast sample.
        var before = PilotNavigation.Step(frame with { DeltaMs = 259 });
        Assert.Null(before.State.PassRoute);
        Assert.Equal(5900, before.State.PilotTargetMps);
        var after = PilotNavigation.Step(frame with { DeltaMs = 261 });
        Assert.True(after.State.PassRoute != null || after.State.Phase == "Matching");
        var line = ManeuverThrottleForecast.Project(frame);
        var flight = PilotNavigation.Step(frame with { DeltaMs = eta });
        Assert.Equal(FlightStatus.Completed, flight.State.Status);
        Assert.Equal(eta, flight.UsedMs);
        Assert.Equal(eta, line.Leg?.Ms);
        Assert.Equal(flight.DistanceKm, line.Leg!.Value.Km, 6);
        Assert.InRange(ArrivalPlan.Range(flight.Ship, line.Points[^1].X, line.Points[^1].Y), 0, .00001);
    }

    [Fact]
    public void Snapshot50AsteroidSevenRetainsTheOriginalBrakingTrajectory()
    {
        // Reference points from the full controller at cdccab42e, including both turns
        // and the hand-off from the pilot's preset to automatic synchronization.
        var frame = Contact("Match", 6, 3500) with
        {
            Ship = new("p", 27467432.970672578, -16308995.509497104, 6, 305.0399999999879),
            Target = new("rock", 27467434.76852249, -16308993.261704508, .7298319422640667, 110.21302485391277)
        };
        var line = NavigationTrajectoryProjector.ProjectContact(frame);
        Assert.Equal(FlightStatus.Completed, line.Final.Status);
        Assert.Equal(188560, line.Leg!.Value.Ms);
        Assert.Equal(469.5281826494287, line.Leg.Value.Km, 6);
        Assert.Equal(504, line.Points.Count);
        Check(63, 27467086.10584922, -16309772.614624105);
        Check(178, 27468119.9932087, -16310297.763129735);
        Check(250, 27468364.6810113, -16309695.45976096);
        Check(416, 27468556.98092609, -16308556.077207489);
        Check(503, 27468726.67367591, -16308518.191262035);

        void Check(int index, double x, double y)
        {
            Assert.InRange(Math.Abs(line.Points[index].X - x), 0, 1e-5);
            Assert.InRange(Math.Abs(line.Points[index].Y - y), 0, 1e-5);
        }
    }

    [Theory]
    [InlineData(4, 3500, 400)]
    [InlineData(3, 3601, 2000)]
    public void EveryPublishedMeetingPrefixIsFrozenAndFollowsSequentialFlight(double speed, double preset, double x)
    {
        var start = Contact("Match", speed, preset) with
        {
            Ship = new("p", 0, 0, speed, 305),
            Target = new("rock", x, 220, 1, 110)
        };
        var first = PilotNavigation.Step(start with { DeltaMs = 250 });
        Assert.Equal(preset, first.State.PilotTargetMps);
        var published = new List<NavigationTrajectoryProjector.RouteLine>();
        var line = ManeuverThrottleForecast.Project(start, firstSample: first, publish: published.Add);
        Assert.True(published.Count >= 3);
        int length = 2;
        foreach (var prefix in published)
        {
            Assert.Null(prefix.Leg);
            Assert.Equal(start.State, prefix.Final);
            Assert.InRange(prefix.Points.Count - length, 1, MeetingForecast.BatchSize);
            Assert.Equal(line.Points.Take(prefix.Points.Count), prefix.Points);
            length = prefix.Points.Count;
        }

        var frame = start;
        long duration = (long)Math.Ceiling(ManeuverThrottleForecast.Throttle(start).DurationMs);
        int index = 0;
        for (long elapsed = 0; elapsed < duration;)
        {
            long dt = Math.Min(250, duration - elapsed);
            var step = PilotNavigation.Step(frame with { DeltaMs = dt });
            Assert.Equal(new FutureTrajectoryPoint(step.Ship.X, step.Ship.Y), line.Points[++index]);
            elapsed += dt;
            frame = frame with
            {
                Ship = step.Ship, State = step.State, MotionTimeMs = start.MotionTimeMs + elapsed,
                Target = MeetingPlan.TargetAt(start, elapsed)
            };
        }
        Assert.Equal(1 + duration / 250, length);
    }

    [Fact]
    public void CommittedMeetingDoesNotPublishAnAbandonedAcceleration()
    {
        var start = Contact("Match", 3, 3601) with
        {
            Ship = new("p", 0, 0, 3, 305),
            Target = new("rock", 400, 220, 1, 110)
        };
        var first = PilotNavigation.Step(start with { DeltaMs = 250 });
        Assert.Null(first.State.PilotTargetMps);
        Assert.NotNull(first.State.PassRoute);
        var published = new List<NavigationTrajectoryProjector.RouteLine>();
        var line = ManeuverThrottleForecast.Project(start, firstSample: first, publish: published.Add);
        Assert.Empty(published);
        var end = PilotNavigation.Step(start with { DeltaMs = line.Leg!.Value.Ms });
        Assert.Equal(FlightStatus.Completed, end.State.Status);
        Assert.Equal(end.UsedMs, line.Leg.Value.Ms);
        Assert.Equal(end.DistanceKm, line.Leg.Value.Km, 6);
        for (int i = 1; i <= 60; i++)
        {
            var step = PilotNavigation.Step(start with { DeltaMs = i * 250 });
            Assert.Equal(new FutureTrajectoryPoint(step.Ship.X, step.Ship.Y), line.Points[i]);
        }
    }

    [Fact]
    public void SpaceResumeAtAsteroidTwentyDiscardsStaleAccelerationForecastWithoutThrowing()
    {
        // Debug session on Default_500. The next observation was 205 ms later.
        var ship = new ObjectMotionSnapshot("p", 32747788.555339, 19007361.652025, .700160, 359.984);
        var target = new ObjectMotionSnapshot("AST-0020", 32747647.932994, 19007729.368380, 1.242241, 136.756828);
        var request = new FlightRequest(FlightModes.Route, Points: [new(null, null, target.ObjectId)],
            FinalMode: FlightFinal.Pass, PilotSpeed: true);
        var state = RoutePlan.Select(new("pass", ship.ObjectId, "motor", request, PilotTargetMps: 6000), 0);
        var frame = new FlightFrame(state, ship, target, .04, .04, 6, 4, 11989, 0);
        var buffer = new SnapshotBuffer();
        buffer.Update(new AuthoritativeSnapshot(1, 0, SimulationSpeed.Speed3, [ship, target]) { Flight = state });
        var screen = new GameSessionScreen(buffer, new LinearMotionPredictor());
        screen.OnKeyDown(Key.Space);
        Assert.Equal(SimulationSpeed.Speed0, buffer.CurrentSpeed);
        using var stop = new CancellationTokenSource();
        var first = PilotNavigation.Step(frame with { DeltaMs = ManeuverThrottleForecast.SampleMs });
        screen.OnKeyDown(Key.Space);
        Assert.Equal(SimulationSpeed.Speed3, buffer.CurrentSpeed);
        stop.Cancel();
        Assert.Null(ManeuverThrottleForecast.Project(frame, stop.Token, first));
        var resumed = frame with
        {
            Ship = ship with { X = 32747788.544586, Y = 19007360.208344, SpeedKmS = .708360, Direction = 359.164 },
            Target = MeetingPlan.TargetAt(frame, 205), MotionTimeMs = 12194
        };
        var line = ManeuverThrottleForecast.Project(resumed);
        Assert.Equal(new FutureTrajectoryPoint(resumed.Ship.X, resumed.Ship.Y), line.Points[0]);
        Assert.True(line.Points.Count > 2);
    }

    [Fact]
    public void CancellingAfterFirstPrefixStopsFurtherPublication()
    {
        using var cancellation = new CancellationTokenSource();
        int published = 0;
        Assert.Null(ManeuverThrottleForecast.Project(
            Contact("Match", 6, 3500), cancellation.Token, publish: prefix =>
            {
                Assert.Null(prefix.Leg);
                published++;
                cancellation.Cancel();
            }));
        Assert.Equal(1, published);
    }

    [Fact]
    public async Task ReplacingAnInFlightMeetingCannotPublishTheOldTargetsLine()
    {
        var cache = new ManeuverForecastCache();
        var original = Contact("Match", 6, 3500);
        var replacement = Contact("Match", 6, 3500, 600) with
        {
            Target = new("second", 0, -6000, 1, 0),
            State = original.State with { TargetId = "second" }
        };
        var expected = NavigationTrajectoryProjector.ProjectContact(replacement);
        Assert.NotNull(expected.Leg);
        cache.Get(original);
        using var deadline = new CancellationTokenSource(TimeSpan.FromSeconds(15));
        var line = cache.Get(replacement);
        while (line.Leg == null)
        {
            Assert.Equal(replacement.State, line.Final);
            Assert.Equal(expected.Points.Take(line.Points.Count), line.Points);
            await Task.Delay(2, deadline.Token);
            line = cache.Get(replacement);
        }
        Assert.Equal(expected.Points, line.Points);
        Assert.Equal(expected.Leg, line.Leg);
        cache.Clear();
    }

    [Fact]
    public void PendingPreviewReusesOnlyTheSameObservation()
    {
        var cache = new ManeuverForecastCache();
        var frame = Contact("Match", 4, 2000);
        var first = cache.FirstStep(frame);
        Assert.Same(first, cache.FirstStep(frame with { Ship = frame.Ship with { } }));
        Assert.Null(first.Leg);
        foreach (var changed in new[]
        {
            frame with { MotionTimeMs = frame.MotionTimeMs + 1 },
            frame with { Ship = frame.Ship with { Direction = 90 } },
            frame with { Ship = frame.Ship with { SpeedKmS = 3 } },
            frame with { Target = frame.Target! with { Direction = 90 } },
            frame with { State = frame.State with { PilotTargetMps = 5000 } },
            frame with { State = frame.State with { TurnLock = new(-1, null, 5000) } },
            frame with { BrakeKmS2 = .1 }
        })
        {
            var previous = cache.FirstStep(frame);
            var line = cache.FirstStep(changed);
            Assert.NotSame(previous, line);
            Assert.Same(line, cache.FirstStep(changed));
            var expected = PilotNavigation.Step(changed with { DeltaMs = ManeuverThrottleForecast.SampleMs });
            Assert.Equal(new FutureTrajectoryPoint(expected.Ship.X, expected.Ship.Y), line.Points[^1]);
        }
        var last = cache.FirstStep(frame);
        cache.Clear();
        Assert.NotSame(last, cache.FirstStep(frame));
    }

    [Theory]
    [InlineData("Match", 2000, 250)]
    [InlineData("Match", 3999, 250)]
    [InlineData(FlightRequest.CoastIntercept, 5000, .4)]
    public async Task SharingTheInitialSamplePreservesEveryPointIncludingShortBurnsAndEarlyContact(
        string kind, double preset, double range)
    {
        var frame = Contact(kind, 4, preset, range);
        var expected = NavigationTrajectoryProjector.ProjectContact(frame);
        Assert.NotNull(expected.Leg);
        var cache = new ManeuverForecastCache();
        var preview = cache.Get(frame);
        Assert.Same(preview, cache.FirstStep(frame));
        using var deadline = new CancellationTokenSource(TimeSpan.FromSeconds(15));
        while (preview.Leg == null)
        {
            await Task.Delay(10, deadline.Token);
            preview = cache.Get(frame);
        }
        Assert.Equal(expected.Points, preview.Points);
        Assert.Equal(expected.Leg, preview.Leg);
        Assert.Equal(expected.Final, preview.Final);
        cache.Clear();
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
