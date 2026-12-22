using System.Collections.Immutable;
using DeepSpaceSaga.Client.UI.Screens.GameSession;
using DeepSpaceSaga.Contracts;
using DeepSpaceSaga.Motion;

namespace DeepSpaceSaga.Client.Tests;

public sealed class ApproachToThrottleForecastTests
{
    // tactical-map-20261218-120301-254-seq50, including the pending pursuit check.
    private static FlightFrame Snapshot50()
    {
        var ship = new ObjectMotionSnapshot("SPC-0001", 27467432.970672578, -16308995.509497104, 1.2496, 305.04);
        var rock = new ObjectMotionSnapshot("AST-0020", 27467454.997041028, -16308319.815767346,
            3.1753333007293456, 152.81416154483443);
        var request = new FlightRequest(FlightModes.Route, Points: [new(null, null, rock.ObjectId)],
            FinalMode: FlightFinal.Pass, PilotSpeed: true);
        var state = RoutePlan.Select(new("pass", ship.ObjectId, "motor", request, Reason: "unreachable",
            RemainingMs: 260, LeaderHeading: 179.65167187190877, PilotTargetMps: 6000), 0);
        return new(state, ship, rock, .04, .04, 6, 4, 13740, 0);
    }

    [Fact]
    public void Snapshot50PredictsThePassBeforeShipOutrunsAsteroid()
    {
        var frame = Snapshot50();
        var line = NavigationTrajectoryProjector.ProjectRoute(frame);
        var leg = Assert.IsType<FlightEstimatePlan.Leg>(line.Leg);
        // The initial 260 ms pursuit is committed. Apply the allowance only
        // to the remaining pass, previously completed in 140091 ms.
        Assert.Equal(141751, leg.Ms);
        Assert.True(leg.Ms - 260 <= 140091 * 1.01);
        var pass = PilotNavigation.Step(frame with { DeltaMs = 260 }).State.PassRoute!;
        Assert.True(pass.AlignmentMs < pass.DurationMs);
        Assert.Equal(leg.Ms, 260 + (long)Math.Ceiling(pass.DurationMs));
        Assert.Null(line.Final.Reason);
        Assert.Equal(FlightStatus.Completed, line.Final.Status);
        foreach (long ms in new long[] { 10000, 48000, 60000, 100000 })
        {
            var actual = PilotNavigation.Step(frame with { DeltaMs = ms }).Ship;
            Assert.Contains(line.Points, p => Math.Abs(p.X - actual.X) < .001 && Math.Abs(p.Y - actual.Y) < .001);
        }
        var end = PilotNavigation.Step(frame with { DeltaMs = leg.Ms });
        var target = MeetingPlan.TargetAt(frame, leg.Ms);
        Assert.Equal(FlightStatus.Completed, end.State.Status);
        Assert.Equal(6, end.Ship.SpeedKmS);
        Assert.Equal(target.Direction, end.Ship.Direction, 6);
        Assert.InRange(Math.Abs(end.DistanceKm - leg.Km), 0, .0061);
        Assert.InRange(ArrivalPlan.Range(end.Ship, line.Points[^2].X, line.Points[^2].Y), 0, .0061);
        Assert.InRange(ArrivalPlan.Range(target, line.Points[^2].X, line.Points[^2].Y), 0, .0061);
    }

    private static FlightFrame Straight(double rangeKm, double preset)
    {
        var f = Snapshot50();
        return f with
        {
            Ship = f.Ship with { X = 0, Y = 0, SpeedKmS = 4, Direction = 0 },
            Target = f.Target! with { X = 0, Y = -10 * rangeKm, SpeedKmS = 1, Direction = 0 },
            State = f.State with { Reason = null, LeaderHeading = null, RemainingMs = 0, PilotTargetMps = preset },
            MotionTimeMs = 0
        };
    }

    [Theory]
    [InlineData(120, 2000, 70000, 190)]
    [InlineData(28, 2000, 10000, 38)]
    [InlineData(32, 6000, 10000, 42)]
    public void PredictsCrossingDuringAndAfterThrottleChange(double gap, double preset, long ms, double km)
    {
        var frame = Straight(gap, preset);
        var line = NavigationTrajectoryProjector.ProjectRoute(frame);
        var leg = Assert.IsType<FlightEstimatePlan.Leg>(line.Leg);
        Assert.InRange(leg.Ms, ms - 1, ms + 1);
        Assert.InRange(Math.Abs(leg.Km - km), 0, .006);
        Assert.Equal(-10 * km, line.Points[^2].Y, 1);
        var exit = SpeedPlan.Create(4, preset, 6, .04, .04).Sample(frame.Ship, ms + 2000);
        Assert.Equal(-10 * exit.PathKm, line.Points[^1].Y, 1);
    }

    [Fact]
    public async Task Snapshot50DashboardPublishesEtaAndInvalidatesItOnBraking()
    {
        await using var fixture = new ManualManeuverInputTests.Fixture();
        var frame = Snapshot50();
        var world = fixture.Screen.FrameEvidenceSnapshot!;
        var ship = fixture.Player with
        {
            X = frame.Ship.X, Y = frame.Ship.Y, Direction = frame.Ship.Direction, SpeedKmS = frame.Ship.SpeedKmS, MaxSpeedKmS = 6
        };
        var rock = Assert.Single(world.Objects, o => o.ObjectId != ship.ObjectId) with
        {
            X = frame.Target!.X, Y = frame.Target.Y, Direction = frame.Target.Direction, SpeedKmS = frame.Target.SpeedKmS
        };
        var request = frame.State.Request with { Points = [new(null, null, rock.ObjectId)] };
        var flight = frame.State with { ObjectId = ship.ObjectId, Request = request, TargetId = rock.ObjectId };
        var snapshot = world with
        {
            SelectedObjectId = rock.ObjectId, Flight = flight, Objects = [ship, rock],
            SimulationTimeMs = frame.MotionTimeMs, CurrentSpeed = SimulationSpeed.Speed0,
            InstalledModules = world.InstalledModules.Select(m => m.EngineMotion == null ? m :
                m with { EngineMotion = new(6, .04, 4) }).ToImmutableArray()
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
        Assert.Equal(141751, screen.NavigationEtaMs.Value);
        buffer.Update(snapshot with
        {
            SnapshotSequence = snapshot.SnapshotSequence + 1,
            Flight = flight with { PilotTargetMps = 0 }
        });
        screen.Render(surface.Canvas, 1920, 1200);
        Assert.Null(screen.NavigationEtaMs);
        Assert.Empty(fixture.Commands);
    }

    [Fact]
    public void PublishedDistanceAtTheSameTimeKeepsTheVerifiedBurn()
    {
        var frame = Straight(120, 2000);
        var cache = new ManeuverForecastCache();
        var origin = frame with { State = PilotNavigation.Step(frame).State };
        Assert.NotNull(cache.Get(origin).Leg);
        var step = PilotNavigation.Step(origin with { DeltaMs = 1530 });
        var predicted = origin with
        {
            State = step.State, Ship = step.Ship, MotionTimeMs = 1530, Target = MeetingPlan.TargetAt(origin, 1530)
        };
        var line = cache.Get(predicted);
        var published = predicted with { State = step.State with { TravelledKm = step.DistanceKm } };
        Assert.NotEqual(predicted.State.TravelledKm, published.State.TravelledKm);
        Assert.Same(line, cache.Get(published));
        Assert.False(NavigationTrajectoryProjector.SameApproach(predicted, published with
            { Ship = step.Ship with { Direction = 20 } }));
        Assert.False(NavigationTrajectoryProjector.SameApproach(predicted, published with
            { State = step.State with { PilotTargetMps = 4500 } }));
        Assert.Null(cache.Get(published with { Target = published.Target! with { Direction = 75 } }).Leg);
        cache.Clear();
    }

    [Fact]
    public async Task CoastReusesThePassAcrossPublicationsPauseAndResume()
    {
        await using var fixture = new ManualManeuverInputTests.Fixture();
        var world = fixture.Screen.FrameEvidenceSnapshot!;
        var frame = Straight(240, 4000);
        frame = frame with { Target = frame.Target! with { X = 300 }, State = frame.State with { PilotTargetMps = null } };
        var cache = new NavigationTrajectoryProjector.ForecastCache();
        var origin = frame with { State = PilotNavigation.Step(frame).State };
        var line = cache.Get(origin, null, 1, source: world);
        Assert.NotNull(origin.State.PassRoute);
        var step = PilotNavigation.Step(origin with { DeltaMs = 1530 });
        var current = origin with
        {
            Ship = step.Ship, State = step.State, MotionTimeMs = 1530, Target = MeetingPlan.TargetAt(origin, 1530)
        };
        var moving = cache.Get(current, null, 2, source: world with { SimulationTimeMs = 1530 });
        Assert.Equal(line.Leg!.Value.Ms - 1530, moving.Leg!.Value.Ms);
        Assert.Equal(line.Leg.Value.Km - step.DistanceKm, moving.Leg.Value.Km, 7);
        Assert.Equal(step.Ship.X, moving.Points[0].X);
        Assert.Equal(line.Points[^2], moving.Points[^2]);
        Assert.Same(moving, cache.Get(current, null, null, source: world with { CurrentSpeed = SimulationSpeed.Speed0 }));
        Assert.Same(moving, cache.Get(current, null, 3, source: world));
        Assert.Equal(1, cache.Calculations);
        cache.Get(current with { Target = current.Target! with { Direction = 70 } }, null, 4, source: world with { });
        Assert.Equal(2, cache.Calculations);
    }

    [Fact]
    public async Task CachedPassAdvancesWithFlightAndDropsTheOldEndpointOnTargetTurn()
    {
        var frame = Straight(120, 2000);
        var cache = new ManeuverForecastCache();
        using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(15));
        while (cache.Get(frame).Leg == null) await Task.Delay(10, timeout.Token);
        var step = PilotNavigation.Step(frame with { DeltaMs = 17323 });
        var moving = frame with
        {
            Ship = step.Ship, State = step.State, MotionTimeMs = 17323, Target = MeetingPlan.TargetAt(frame, 17323)
        };
        var line = cache.Get(moving);
        Assert.InRange(line.Leg!.Value.Ms, 52676, 52678);
        Assert.Equal(step.Ship.X, line.Points[0].X);
        Assert.Equal(step.Ship.Y, line.Points[0].Y);
        Assert.Null(cache.Get(moving with { Target = moving.Target! with { Direction = 75 } }).Leg);
        cache.Clear();
    }

    [Fact]
    public void ProjectionEndsItsLastTurnAtTheStartOfTheStraightOvertake()
    {
        var frame = Straight(240, 4000);
        frame = frame with { Target = frame.Target! with { X = 300 } };
        var pass = PilotNavigation.PlanApproachTo(frame)!;
        double aligned = pass.AlignmentMs!.Value;
        Assert.InRange(aligned, 1, pass.DurationMs - 1000);
        var line = NavigationTrajectoryProjector.ProjectRoute(frame);
        var at = ApproachLineCaptureMath.PredictPose(pass, aligned);
        Assert.Equal(at.X, line.Points[^3].X, 5);
        Assert.Equal(at.Y, line.Points[^3].Y, 5);
        Assert.Equal(300, line.Points[^2].X, 5);
        Assert.Equal(pass.TargetY, line.Points[^2].Y, 5);
        Assert.Equal((long)Math.Ceiling(pass.DurationMs), line.Leg!.Value.Ms);
    }

    [Fact]
    public void LegacyPreviewUsesTheExactCrossingEvenBetweenMilliseconds()
    {
        var start = Straight(32.12345, 6000);
        var coast = PilotNavigation.PlanApproachTo(start with { State = start.State with { PilotTargetMps = null } });
        start = start with { State = start.State with { PassRoute = coast } };
        var route = PilotNavigation.PlanApproachTo(start)!;
        var line = NavigationTrajectoryProjector.ProjectRoute(start);
        Assert.Equal(route.Length / 10, line.Leg!.Value.Km, 8);
        Assert.Equal(route.TargetY, line.Points[^2].Y, 6);
        Assert.Equal((long)Math.Ceiling(route.DurationMs), line.Leg.Value.Ms);
    }

    [Fact]
    public void AcceptedCurveIsAvailableImmediatelyAndPreservesEtaAfterThrottleStops()
    {
        var start = Straight(120, 2000);
        var cache = new ManeuverForecastCache();
        foreach (long ms in new long[] { 0, 17323, 49999, 50000, 50001, 69999 })
        {
            var step = PilotNavigation.Step(start with { DeltaMs = ms });
            var current = start with
            {
                State = step.State, Ship = step.Ship, MotionTimeMs = ms, Target = MeetingPlan.TargetAt(start, ms)
            };
            var line = ManeuverThrottleForecast.Applies(current)
                ? cache.Get(current) : NavigationTrajectoryProjector.ProjectRoute(current);
            Assert.Equal(70000 - ms, line.Leg!.Value.Ms);
            Assert.Equal(190, line.Leg.Value.Km + step.DistanceKm, 7);
            Assert.Equal(-1900, line.Points[^2].Y, 6);
            Assert.Equal(-1940, line.Points[^1].Y, 6);
        }
        cache.Clear();
    }

    [Theory]
    [InlineData(null)]
    [InlineData(6000.0)]
    public void TurnBetweenChecksKeepsTheCommittedArcUntilTheNextDecision(double? preset)
    {
        var start = Straight(100, 6000);
        start = start with { State = start.State with { PilotTargetMps = preset },
            Ship = start.Ship with { SpeedKmS = 3 }, MotionTimeMs = 175 };
        var at = PilotNavigation.Step(start with { DeltaMs = 3123 });
        var frame = start with { Ship = at.Ship, State = at.State, MotionTimeMs = 3298,
            Target = MeetingPlan.TargetAt(start, 3123) with { Direction = 95, SpeedKmS = 1.2 } };
        var line = NavigationTrajectoryProjector.ProjectRoute(frame);
        var actual = PilotNavigation.ProjectGuidance(frame with { DeltaMs = 500000 });
        Assert.Equal(FlightStatus.Completed, actual.State.Status);
        Assert.Equal(actual.UsedMs, line.Leg!.Value.Ms);
        Assert.InRange(Math.Abs(actual.DistanceKm - line.Leg.Value.Km), 0, .0061);
        Assert.InRange(ArrivalPlan.Range(actual.Ship, line.Points[^2].X, line.Points[^2].Y), 0, .0061);
        Assert.Equal(0, line.Points[1].X, 7);
        Assert.Equal(0, line.Points[3].X, 7);
    }

    [Fact]
    public void BurnLongerThanPreviewHorizonKeepsTheTerminalTurn()
    {
        var frame = Straight(2500, 6000);
        frame = frame with { AccelerationKmS2 = .02, Ship = frame.Ship with { SpeedKmS = 0 },
            Target = frame.Target! with { SpeedKmS = 0, Direction = 180 } };
        var pass = Assert.IsType<ApproachRoute>(PilotNavigation.PlanApproachTo(frame));
        var line = NavigationTrajectoryProjector.ProjectRoute(frame);
        Assert.True(pass.DurationMs > 300000);
        // The last 20 seconds are a turn of 80 degrees at cruise speed.
        var nearEnd = ApproachLineCaptureMath.PredictPose(pass, pass.DurationMs - 20000);
        Assert.Contains(line.Points, p => Math.Abs(p.X - nearEnd.X) < 16 && Math.Abs(p.Y - nearEnd.Y) < 16);
        Assert.InRange(line.Points.Count, 810, 1605);
    }

    [Fact]
    public void PursuitPreviewReusesOnlyTheSameDecisionAndTrack()
    {
        var start = Straight(100, 6000);
        start = start with { State = start.State with { PilotTargetMps = null },
            Ship = start.Ship with { Direction = 50 }, Target = start.Target! with { SpeedKmS = 5 } };
        FlightFrame At(long ms)
        {
            var step = PilotNavigation.Step(start with { DeltaMs = ms });
            return start with { State = step.State, Ship = step.Ship, MotionTimeMs = ms,
                Target = MeetingPlan.TargetAt(start, ms) };
        }

        var cache = new NavigationTrajectoryProjector.ForecastCache();
        var end = At(1000);
        foreach (long ms in new long[] { 0, 17, 400, 999 })
        {
            var frame = At(ms);
            var line = cache.Get(frame, null, (ulong)ms);
            Assert.Same(line, cache.Get(frame, null, (ulong)ms));
            Assert.Null(line.Leg);
            Assert.Equal("unreachable", line.Final.Reason);
            Assert.Equal(1000 - ms, line.Final.RemainingMs);
            Assert.Equal(frame.Ship.X, line.Points[0].X);
            Assert.Equal(end.Ship.X, line.Points[1].X, 7);
            Assert.Equal(1, cache.Calculations);
        }
        cache.Get(end, null, 1000);
        Assert.Equal(2, cache.Calculations);
        var next = At(1010);
        foreach (var changed in new[] { next with { Target = next.Target! with { Direction = 37 } },
            next with { Ship = next.Ship with { SpeedKmS = 3 } },
            next with { Ship = next.Ship with { X = next.Ship.X + .01 } } })
        {
            cache.Clear();
            cache.Get(end, null, 1000);
            int before = cache.Calculations;
            cache.Get(changed, null, 1010);
            Assert.Equal(before + 1, cache.Calculations);
        }
    }

    [Theory]
    [InlineData(.001)]
    [InlineData(.005)]
    public void SlowPassHasAnEtaBeyondTheCurrentOrbitalArc(double speed)
    {
        var start = Straight(100, 6000);
        var orbit = new OrbitalElements(43563677.40972826, 43563677.40972826, 1324405309648328, 351,
            .6992635813641073, 0, "clockwise");
        var frame = start with
        {
            Ship = start.Ship with { X = -3738220.6188383815, Y = -41990071.66455408, SpeedKmS = speed },
            State = start.State with { PilotTargetMps = null },
            Target = OrbitalMotionMath.At(start.Target!, orbit, 13355), MotionTimeMs = 13355
        };
        var line = NavigationTrajectoryProjector.ProjectRoute(frame);
        var leg = Assert.IsType<FlightEstimatePlan.Leg>(line.Leg);
        var target = MeetingPlan.TargetAt(frame, leg.Ms);
        Assert.InRange(ArrivalPlan.Range(target, line.Points[^2].X, line.Points[^2].Y), 0, .00001);
        Assert.InRange(Math.Abs(leg.Km - speed * leg.Ms / 1000), 0, .00001);
        Assert.Null(line.Final.Reason);
    }

    [Fact]
    public void AccelerationFromRestProducesAReachablePass()
    {
        var frame = Straight(100, 6000);
        frame = frame with { Ship = frame.Ship with { SpeedKmS = 0 } };
        // At 40 m/s² the ship covers 200 km in 100 s. The target travels 100 km.
        var line = NavigationTrajectoryProjector.ProjectRoute(frame);
        Assert.InRange(line.Leg!.Value.Ms, 99999, 100001);
        Assert.Equal(-2000, line.Points[^2].Y, 1);
    }

    [Fact]
    public void BrakingBelowRecedingTargetSpeedKeepsPursuitWithoutStaleEta()
    {
        var frame = Straight(250, 500);
        var line = NavigationTrajectoryProjector.ProjectRoute(frame);
        Assert.Null(line.Leg);
        Assert.Equal(FlightStatus.Running, line.Final.Status);
        Assert.Equal("unreachable", line.Final.Reason);
        Assert.True(line.Points[^1].Y < -1968.75);
    }

    [Fact]
    public void StopBeforeContactEndsAtRestWithoutClaimingArrival()
    {
        var line = NavigationTrajectoryProjector.ProjectRoute(Straight(250, 0));
        Assert.Null(line.Leg);
        Assert.Equal(FlightStatus.Running, line.Final.Status);
        Assert.Equal(-2000, line.Points[^1].Y, 4);
    }
}
