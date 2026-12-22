using DeepSpaceSaga.Contracts;

namespace DeepSpaceSaga.Motion.Tests;

public sealed class ApproachToTests
{
    private static FlightFrame Moving(double speed = 3, double targetSpeed = 1)
    {
        var request = new FlightRequest(FlightModes.Route, Points: [new(null, null, "a")],
            FinalMode: FlightFinal.Pass, PilotSpeed: true);
        return new(RoutePlan.Select(new("pass", "p", "m", request), 0), new("p", 0, 0, speed, 0),
            new("a", 0, -1000, targetSpeed, 0), .04, .04, 6, 4, 175, 0);
    }

    private static FlightFrame Advance(FlightFrame frame, long ms)
    {
        var step = PilotNavigation.Step(frame with { DeltaMs = ms });
        return frame with { State = step.State, Ship = step.Ship, MotionTimeMs = frame.MotionTimeMs + ms,
            Target = MeetingPlan.TargetAt(frame, ms) };
    }

    [Theory]
    [InlineData(false, "LRL")]
    [InlineData(true, "RLR")]
    public void Snapshot245MeetsAsteroidOnShortMiddleArc(bool mirror, string family)
    {
        // Default_500, tactical-map-20261218-082004-740-seq245. Replan from the
        // observed poses, without importing the old 267.617 s detour from the save.
        double Heading(double degrees) => mirror ? 360 - degrees : degrees;
        double sign = mirror ? -1 : 1;
        var ship = new ObjectMotionSnapshot("SPC-0001", sign * -33354052.320120223, 338272.7365167193,
            .9824399999999998, Heading(9.407999999999504));
        var target = new ObjectMotionSnapshot("AST-0001", sign * -33354219.16396427, 338133.17870510404,
            .6581401992273264, Heading(46.88479879613355));
        var request = new FlightRequest(FlightModes.Route, Points: [new(null, null, target.ObjectId)],
            FinalMode: FlightFinal.Pass, PilotSpeed: true);
        var frame = new FlightFrame(RoutePlan.Select(new("pass", ship.ObjectId, "motor", request), 0),
            ship, target, .04, .04, 6, 4, 0, 0);

        var route = Assert.IsType<ApproachRoute>(PilotNavigation.PlanApproachTo(frame));
        Assert.InRange(route.DurationMs, 64027, 64028);
        Assert.InRange(route.Length / 10, 62.903, 62.904);
        Assert.Equal(family, route.Type);
        Assert.True(route.Second < Math.PI * 10 * ship.SpeedKmS / (4 * Math.PI / 180));
        var predicted = ApproachLineCaptureMath.PredictPose(route, route.DurationMs);
        var crossing = LinearMotionPredictor.PredictStraightPose(target.X, target.Y, target.Direction,
            target.SpeedKmS, route.DurationMs);
        Assert.Equal(crossing.X, predicted.X, 5);
        Assert.Equal(crossing.Y, predicted.Y, 5);

        var underway = Advance(frame, 32000);
        Assert.Equal(route with { ElapsedMs = 32000 }, underway.State.PassRoute);
        var end = Advance(underway, 32028);
        Assert.Equal(FlightStatus.Completed, end.State.Status);
        Assert.Equal(ship.SpeedKmS, end.Ship.SpeedKmS);
        Assert.Equal(target.Direction, end.Ship.Direction, 6);
        Assert.InRange(ArrivalPlan.Range(end.Ship, end.Target!.X, end.Target.Y), 0, .001);
    }

    [Fact]
    public void LivePassRechecksOnMotionSecondsAndKeepsUnchangedGeometry()
    {
        var start = Moving();
        var f = Advance(start, 317);
        var original = f.State.PassRoute!;
        Assert.Equal(-1500, original.TargetY, 6);
        Assert.Equal(50000, original.DurationMs, 5);
        f = Advance(f, 2683);
        Assert.Equal(original with { ElapsedMs = 3000 }, f.State.PassRoute);
        f = Advance(f, 123);
        f = f with { Target = f.Target! with { Direction = 95, SpeedKmS = 1.2 } };
        Assert.Equal(877, PilotNavigation.CommittedApproachMs(f));
        var early = Advance(f, 876);
        Assert.Equal(1, PilotNavigation.CommittedApproachMs(early));
        Assert.Equal(original with { ElapsedMs = 3999 }, early.State.PassRoute);
        var corrected = Advance(early, 1);
        Assert.Equal(0, PilotNavigation.CommittedApproachMs(corrected));
        var curve = corrected.State.PassRoute!;
        Assert.Equal(95, curve.TargetDirection);
        Assert.Equal(corrected.Ship.X, curve.X, 7);
        Assert.Equal(corrected.Ship.Y, curve.Y, 7);
        var target = corrected.Target!;
        var meeting = LinearMotionPredictor.PredictStraightPose(target.X, target.Y, 95, 1.2, curve.DurationMs);
        var end = ApproachLineCaptureMath.PredictPose(curve, curve.DurationMs);
        Assert.Equal(meeting.X, end.X, 5);
        Assert.Equal(meeting.Y, end.Y, 5);
        Assert.Equal(95, end.Direction);
        var coarse = Advance(f, 14000);
        var fine = Advance(corrected, 13123);
        Assert.Equal(fine.Ship.X, coarse.Ship.X, 6);
        Assert.Equal(fine.Ship.Y, coarse.Ship.Y, 6);
        Assert.Equal(3, coarse.Ship.SpeedKmS);
    }

    [Fact]
    public void RecedingContactTurnsTheShipDuringAccelerationAndThenAllowsAnExactPass()
    {
        var start = Moving(3.914, 5.4);
        start = start with
        {
            Ship = start.Ship with { Direction = 264.9 },
            Target = start.Target! with { X = 6350, Y = 1950, Direction = 98 },
            State = start.State with { PilotTargetMps = 6000 }
        };
        var early = Advance(start, 1000);
        Assert.Null(early.State.Reason);
        var initial = Assert.IsType<ApproachRoute>(early.State.PassRoute);
        Assert.Equal(1000, initial.ElapsedMs);
        Assert.Equal(4, Math.Abs(early.Ship.Direction - start.Ship.Direction), 6);
        Assert.Equal(3.954, early.Ship.SpeedKmS, 6);
        Assert.Equal(6000, early.State.PilotTargetMps);
        var fast = Advance(early, 52000);
        Assert.Null(fast.State.Reason);
        Assert.Equal(6, fast.Ship.SpeedKmS);
        var route = Assert.IsType<ApproachRoute>(fast.State.PassRoute);
        Assert.Equal(initial with { ElapsedMs = 53000 }, route);
        var end = Advance(fast, (long)Math.Ceiling(route.DurationMs - route.ElapsedMs));
        Assert.Equal(FlightStatus.Completed, end.State.Status);
        Assert.Equal(98, end.Ship.Direction, 6);
        Assert.InRange(ArrivalPlan.Range(end.Ship, end.Target!.X, end.Target.Y), 0, .001);
    }

    [Fact]
    public void PursuitRechecksAtOneSecondRegardlessOfStepSize()
    {
        var start = Moving(1, 2);
        start = start with { Target = start.Target! with { X = 50 } };
        var coarse = Advance(start, 3789);
        var fine = Advance(Advance(Advance(start, 317), 1901), 1571);
        Assert.Equal(coarse.Ship.X, fine.Ship.X, 7);
        Assert.Equal(coarse.Ship.Y, fine.Ship.Y, 7);
        Assert.Equal(coarse.Ship.Direction, fine.Ship.Direction, 7);
        Assert.InRange(fine.Ship.Direction, 2, 3);
        Assert.Equal(1, fine.Ship.SpeedKmS);
        var slower = fine with { Target = fine.Target! with { SpeedKmS = .5 } };
        var before = Advance(slower, 210);
        Assert.Null(before.State.PassRoute);
        Assert.NotNull(Advance(before, 1).State.PassRoute);
    }

    [Fact]
    public void AlignedPursuitReacquiresWithoutChangingSpeed()
    {
        var f = Advance(Moving(1, 2), 5000);
        Assert.Equal("unreachable", f.State.Reason);
        Assert.Equal("a", f.State.TargetId);
        Assert.Equal(FlightStatus.Running, f.State.Status);
        Assert.Equal(-50, f.Ship.Y, 6);
        f = Advance(f with { Target = f.Target! with { SpeedKmS = .5 } }, 1000);
        Assert.NotNull(f.State.PassRoute);
        Assert.Null(f.State.Reason);
        Assert.Equal(1, f.Ship.SpeedKmS);
        f = Advance(f with { Target = new("other", 0, 0, 0, 0) }, 500);
        Assert.Null(f.State.PassRoute);
        Assert.Equal("target_lost", f.State.Reason);
    }

    [Fact]
    public void CrossingABoundaryAfterTargetTurnsCannotCompleteAtTheStalePoint()
    {
        var f = Advance(Moving(), 49750);
        f = Advance(f with { Target = f.Target! with { Direction = 90 } }, 300);
        Assert.Equal(FlightStatus.Running, f.State.Status);
        Assert.Equal(90, f.State.PassRoute!.TargetDirection);
    }

    [Theory]
    [InlineData(1)]
    [InlineData(1.000001)]
    [InlineData(2)]
    public void EqualOrFasterIncomingTargetCanBeMetWithoutThrust(double speed)
    {
        var start = Moving(1, speed);
        double x = speed == 1 ? 500 : 100;
        double y = speed == 1 ? 1 : 2000;
        var f = start with { Target = start.Target! with { X = x, Y = y } };
        var curve = PilotNavigation.PlanApproachTo(f)!;
        var at = ApproachLineCaptureMath.PredictPose(curve, curve.DurationMs);
        var target = LinearMotionPredictor.PredictStraightPose(x, y, 0, speed, curve.DurationMs);
        Assert.Equal(target.X, at.X, 5);
        Assert.Equal(target.Y, at.Y, 5);
        Assert.Equal(0, at.Direction);
        Assert.Equal(1, curve.SpeedKmS);
    }

    [Fact]
    public void DriftingPositionAloneReplacesTheCurveAtOneSecond()
    {
        var f = Advance(Moving(), 600);
        var target = f.Target! with { X = 10 };
        var step = Advance(f with { Target = target }, 400);
        Assert.Equal(10, step.State.PassRoute!.TargetX, 6);
        Assert.Equal(0, step.State.PassRoute.ElapsedMs);
        Assert.Equal(-30, step.Ship.Y, 6);
    }

    private static FlightFrame Frame(double dx, double dy, double heading)
    {
        var ship = new ObjectMotionSnapshot("p", -23449072, 16082089, .7, 7);
        var request = new FlightRequest(FlightModes.Route, Points: [new(ship.X + dx, ship.Y + dy)],
            HeadingDeg: heading, FinalMode: FlightFinal.Pass, PilotSpeed: true);
        return new(RoutePlan.Select(new("pass", "p", "m", request), 0), ship, null, .04, .04, 6, 4, 0, 0);
    }

    [Fact]
    public void RangePassMatchesInitialCurveAtShortUnevenTicks()
    {
        var random = new Random(42);
        for (int i = 0; i < 100; i++)
        {
            var f = Frame(random.Next(-300, 301), random.Next(-300, 301), random.NextDouble() * 360);
            var route = PilotNavigation.PlanApproachTo(f)!;
            while (f.State.Status == FlightStatus.Running && f.MotionTimeMs <= route.DurationMs)
            {
                long dt = random.Next(4, 34);
                var step = PilotNavigation.Step(f with { DeltaMs = dt });
                f = f with { State = step.State, Ship = step.Ship, MotionTimeMs = f.MotionTimeMs + dt };
                var expected = ApproachLineCaptureMath.PredictPose(route, f.MotionTimeMs);
                double delta = Math.Abs(expected.X - f.Ship.X) + Math.Abs(expected.Y - f.Ship.Y);
                if (delta > .001 || Math.Abs(ArrivalPlan.Delta(expected.Direction, f.Ship.Direction)) > .001)
                    Assert.Fail($"At {f.MotionTimeMs} ms, expected {expected}, actual {(f.Ship.X, f.Ship.Y, f.Ship.Direction)}. {route} -> {PilotNavigation.PlanApproachTo(f)}");
            }
            Assert.Equal(FlightStatus.Completed, f.State.Status);
        }
    }

    [Theory]
    [InlineData(-268, 259, 123)]
    [InlineData(180, -110, 270)]
    [InlineData(15, 20, 187)]
    [InlineData(0, -600, 0)]
    [InlineData(0, 0, 7)]
    public void RepeatedStepsFollowPreviewThroughCapturedPose(double dx, double dy, double heading)
    {
        var f = Frame(dx, dy, heading);
        var route = PilotNavigation.PlanApproachTo(f)!;
        var crossing = ApproachLineCaptureMath.PredictPose(route, route.DurationMs);
        Assert.Equal(f.State.X!.Value, crossing.X, 5);
        Assert.Equal(f.State.Y!.Value, crossing.Y, 5);
        long finish = (long)Math.Ceiling(route.DurationMs) + 1000;
        while (f.MotionTimeMs < finish && f.State.Status == FlightStatus.Running)
        {
            long dt = Math.Min(137, finish - f.MotionTimeMs);
            var step = PilotNavigation.Step(f with { DeltaMs = dt });
            f = f with { State = step.State, Ship = step.Ship, MotionTimeMs = f.MotionTimeMs + dt };
            var expected = ApproachLineCaptureMath.PredictPose(route, f.MotionTimeMs);
            Assert.True(Math.Abs(ArrivalPlan.Delta(expected.Direction, f.Ship.Direction)) < .001,
                $"At {f.MotionTimeMs} ms of {route.DurationMs}, expected {expected.Direction}, actual {f.Ship.Direction}. {route} -> {PilotNavigation.PlanApproachTo(f)}");
            Assert.InRange(Math.Abs(expected.X - f.Ship.X) + Math.Abs(expected.Y - f.Ship.Y), 0, .001);
            Assert.Equal(.7, f.Ship.SpeedKmS);
        }
        Assert.Equal(FlightStatus.Completed, f.State.Status);
        Assert.Equal(heading, f.Ship.Direction);
        var pass = Frame(dx, dy, heading) with { DeltaMs = finish };
        var exit = PilotNavigation.Step(pass).Ship;
        double extra = (finish - route.DurationMs) * .007;
        Assert.Equal(crossing.X + extra * Math.Sin(heading * Math.PI / 180), exit.X, 5);
        Assert.Equal(crossing.Y - extra * Math.Cos(heading * Math.PI / 180), exit.Y, 5);
    }

    [Fact]
    public void WaitingAtZeroSpeedKeepsThePoseForTheNextThrottleChange()
    {
        var f = Frame(500, -400, 235);
        var waiting = PilotNavigation.Step(f with { Ship = f.Ship with { SpeedKmS = 0 }, DeltaMs = 1000 });
        Assert.Equal("need_speed", waiting.State.Reason);
        var resumed = PilotNavigation.Step(f with { State = waiting.State, DeltaMs = 1000 });
        Assert.Equal(f.State.Request, resumed.State.Request);
        Assert.Null(resumed.State.Reason);
        Assert.Equal(.7, resumed.DistanceKm, 6);
    }
}
