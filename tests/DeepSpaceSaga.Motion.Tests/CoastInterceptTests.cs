using DeepSpaceSaga.Contracts;

namespace DeepSpaceSaga.Motion.Tests;

public sealed class CoastInterceptTests
{
    private static FlightFrame Frame(ObjectMotionSnapshot target, double speed = .7) => new(
        new("order", "player", "engine", new(FlightModes.Intercept, InterceptKind: FlightRequest.CoastIntercept), "t"),
        new("player", 0, 0, speed, 7), target, .4, .4, 6, 4, 0, 0);

    private static FlightFrame Live(ObjectMotionSnapshot target, double speed = 3)
    {
        var frame = Frame(target, speed);
        return frame with
        {
            Ship = frame.Ship with { Direction = 0 },
            State = frame.State with { Request = frame.State.Request with { PilotSpeed = true } }
        };
    }

    private static FlightFrame Advance(FlightFrame frame, long ms)
    {
        var step = PilotNavigation.Step(frame with { DeltaMs = ms });
        return frame with { State = step.State, Ship = step.Ship, Target = MeetingPlan.TargetAt(frame, ms),
            MotionTimeMs = frame.MotionTimeMs + ms };
    }

    [Theory]
    [InlineData(1, 0, 50, FlightRequest.CoastIntercept)]
    [InlineData(1, 90, 0, FlightRequest.CoastIntercept)]
    [InlineData(1.5, 0, 0, FlightRequest.CoastIntercept)]
    [InlineData(1, 0, 50, "Match")]
    [InlineData(1, 90, 0, "Match")]
    [InlineData(1.5, 0, 0, "Match")]
    public void ChecksOncePerMotionSecondAndReusesUnchangedCourse(double speed, double heading, double dx, string kind)
    {
        var start = Live(new("t", 300, -1000, 1, 0));
        var frame = Advance(start with { State = start.State with { Request = start.State.Request with { InterceptKind = kind } } }, 387);
        var course = Assert.IsType<InterceptCourse>(frame.State.CoastCourse);
        var steady = Advance(frame, 3600);
        Assert.Same(course, steady.State.CoastCourse);
        Assert.Equal(frame.State.MeetingMs - 3600, steady.State.MeetingMs);
        frame = frame with { Target = frame.Target! with
            { X = frame.Target.X + dx, SpeedKmS = speed, Direction = heading } };
        var before = Advance(frame, 612);
        Assert.Same(course, before.State.CoastCourse);
        var next = Advance(before, 1);
        Assert.NotNull(next.State.CoastCourse);
        Assert.NotSame(course, next.State.CoastCourse);
        var at = MeetingPlan.TargetAt(next, next.State.MeetingMs!.Value);
        Assert.Equal(at.X, next.State.MeetingX!.Value, 6);
        Assert.Equal(at.Y, next.State.MeetingY!.Value, 6);
        var coarse = Advance(frame, 4789);
        var fine = Advance(next, 4176);
        Assert.Equal(fine.Ship.X, coarse.Ship.X, 6);
        Assert.Equal(fine.Ship.Y, coarse.Ship.Y, 6);
        Assert.Equal(fine.State.MeetingMs, coarse.State.MeetingMs);
        Assert.Equal(3, coarse.Ship.SpeedKmS);
    }

    [Theory]
    [InlineData(50, FlightRequest.CoastIntercept)]
    [InlineData(-50, FlightRequest.CoastIntercept)]
    [InlineData(50, "Match")]
    [InlineData(-50, "Match")]
    public void ParallelContactAvoidsFullTurnOnEitherSide(double x, string kind)
    {
        // Speeds from snapshot 245, parallel tracks 5 km apart.
        var start = Live(new("t", x, 0, .6581401992273264, 0), .98244);
        start = start with { AccelerationKmS2 = .04, BrakeKmS2 = .04,
            State = start.State with { Request = start.State.Request with { InterceptKind = kind } } };
        bool match = kind == "Match";
        var end = PilotNavigation.Step(start with { DeltaMs = 100000 });
        Assert.Equal(FlightStatus.Completed, end.State.Status);
        Assert.InRange(end.UsedMs, 1, match ? 95200 : 57000);
        var part = Advance(start, 17321);
        Assert.Equal(start.Ship.SpeedKmS, part.Ship.SpeedKmS);
        var at = Advance(part, end.UsedMs - 17321);
        Assert.Equal(FlightStatus.Completed, at.State.Status);
        Assert.InRange(ArrivalPlan.Range(at.Ship, at.Target!.X, at.Target.Y), 0, .100001);
        if (match)
        {
            Assert.True(VelocityPlan.Compatible(at.Ship, at.Target));
            Assert.Equal(at.Target.SpeedKmS, at.Ship.SpeedKmS, 6);
        }
        else
        {
            Assert.Equal(start.Ship.SpeedKmS, at.Ship.SpeedKmS);
            Assert.True(Math.Abs(ArrivalPlan.Delta(at.Ship.Direction, at.Target.Direction)) > 60);
            Assert.Equal(end.UsedMs, MeetingPlan.Forecast(start).Hit!.Value.Ms);
        }
    }

    [Theory]
    [InlineData(1, FlightRequest.CoastIntercept, 26742)]
    [InlineData(1, "Match", 42800)]
    [InlineData(20, FlightRequest.CoastIntercept, 62284)]
    [InlineData(20, "Match", 53600)]
    public void Snapshot245KeepsTheFasterFinishForEachOrder(int asteroid, string kind, long limit)
    {
        var target = asteroid == 1
            ? new ObjectMotionSnapshot("t", -33354219.16396427, 338133.17870510404, .6581401992273264, 46.88479879613355)
            : new ObjectMotionSnapshot("t", -33354158.453177527, 338205.01108330395, 2.708379828298708, 21.838917186244373);
        var f = Live(target, asteroid == 1 ? .9824399999999998 : 3.5);
        f = f with { AccelerationKmS2 = .04, BrakeKmS2 = .04,
            Ship = f.Ship with { X = -33354052.320120223, Y = 338272.7365167193, Direction = 9.407999999999504 },
            State = f.State with { Request = f.State.Request with { InterceptKind = kind } } };
        var step = PilotNavigation.Step(f with { DeltaMs = limit });
        Assert.Equal(FlightStatus.Completed, step.State.Status);
        var at = Advance(f, step.UsedMs);
        Assert.InRange(ArrivalPlan.Range(at.Ship, at.Target!.X, at.Target.Y), 0, .100001);
        if (kind == "Match") Assert.True(VelocityPlan.Compatible(at.Ship, at.Target));
        else Assert.Equal(f.Ship.SpeedKmS, at.Ship.SpeedKmS);
    }

    [Theory]
    [InlineData(1)]
    [InlineData(-1)]
    public void MeetingTurnLockExpiresAtFiveMotionSecondsEvenAcrossAnUnevenTick(int side)
    {
        var f = Live(new("t", -side * 500, -1000, 0, 0), 1);
        f = f with { State = f.State with { Request = f.State.Request with { InterceptKind = "Match" } } };
        var first = Advance(f, 0);
        Assert.Null(first.State.TurnLock);
        Assert.Equal(-side, Math.Sign(first.State.CoastCourse!.Rate));
        var changed = first with { Target = first.Target! with { X = side * 500 } };
        var locked = Advance(changed, 1000); // The next contact check selects the other side.
        Assert.Equal(5000, locked.State.TurnLock!.RemainingMs);
        Assert.Equal(side, Math.Sign(locked.State.CoastCourse!.Rate));
        var moved = locked with { Target = f.Target };
        var prior = Advance(moved, 4999);
        Assert.Equal(1, prior.State.TurnLock!.RemainingMs);
        Assert.Equal(side * 19.996, ArrivalPlan.Delta(locked.Ship.Direction, prior.Ship.Direction), 6);
        Assert.Equal(prior.State.TurnLock, Advance(prior, 0).State.TurnLock);
        var reversed = Advance(prior, 1);
        Assert.Equal(-side, Math.Sign(reversed.State.CoastCourse!.Rate));
        Assert.Equal(5000, reversed.State.TurnLock!.RemainingMs);
        var split = Advance(reversed, 321);
        var whole = Advance(moved, 5321);
        Assert.Equal(4679, whole.State.TurnLock!.RemainingMs);
        Assert.Equal(split.State.TurnLock, whole.State.TurnLock);
        Assert.Equal(split.Ship.Direction, whole.Ship.Direction, 6);
        Assert.Equal(split.Ship.X, whole.Ship.X, 6);
        Assert.Equal(split.Ship.Y, whole.Ship.Y, 6);
    }

    [Fact]
    public void Snapshot245MeetingDoesNotReverseTheApproachAgainWithinFiveSeconds()
    {
        var f = Live(new("t", -33354219.16396427, 338133.17870510404, .6581401992273264,
            46.88479879613355), .9824399999999998);
        f = f with
        {
            AccelerationKmS2 = .04, BrakeKmS2 = .04,
            Ship = f.Ship with { X = -33354052.320120223, Y = 338272.7365167193, Direction = 9.407999999999504 },
            State = f.State with { Request = f.State.Request with { InterceptKind = "Match" }, PilotTargetMps = 6000 }
        };
        int lastSide = 0, changes = 0;
        long lastSwitch = -5000;
        long? forecast = null;
        while (f.MotionTimeMs < 46000 && f.State.Status == FlightStatus.Running)
        {
            var next = Advance(f, 50);
            // At a check boundary the next plan may already be attached to
            // the completed slice. Measure the turn that the ship actually flew.
            double delta = ArrivalPlan.Delta(f.Ship.Direction, next.Ship.Direction);
            int side = Math.Abs(delta) < 1e-7 ? 0 : Math.Sign(delta);
            if (lastSide != 0 && side != 0 && side != lastSide)
            {
                Assert.True(f.MotionTimeMs - lastSwitch >= 5000, $"Reversed at {f.MotionTimeMs} after {lastSwitch}");
                lastSwitch = f.MotionTimeMs;
                changes++;
            }
            if (side != 0) lastSide = side;
            f = next;
            if (f.MotionTimeMs is 1000 or 2000 or 3000)
            {
                var preview = PilotNavigation.Step(f with { DeltaMs = 600000 });
                Assert.Equal(FlightStatus.Completed, preview.State.Status);
                forecast ??= preview.UsedMs + f.MotionTimeMs;
                Assert.Equal(forecast, preview.UsedMs + f.MotionTimeMs);
            }
        }
        Assert.True(changes > 0);
        Assert.Equal(forecast, f.MotionTimeMs);
        Assert.Equal(FlightStatus.Completed, f.State.Status);
        Assert.Null(f.State.PilotTargetMps);
        Assert.True(VelocityPlan.Compatible(f.Ship, f.Target!));
        Assert.InRange(ArrivalPlan.Range(f.Ship, f.Target!.X, f.Target.Y), 0, .100001);
    }

    [Fact]
    public void MeetingBrakesAndMatchesInsteadOfFlyingThroughTheContact()
    {
        var start = Live(new("t", 0, -400, 1, 0));
        start = start with { State = start.State with { Request = start.State.Request with { InterceptKind = "Match" } } };
        var coast = Advance(start, 17499);
        Assert.Equal("Closing", coast.State.Phase);
        Assert.Equal(3, coast.Ship.SpeedKmS);
        var braking = Advance(coast, 1001);
        Assert.Equal("Matching", braking.State.Phase);
        Assert.Null(braking.State.CoastCourse);
        Assert.InRange(braking.Ship.SpeedKmS, 1, 2.99);
        var end = Advance(braking, 60000);
        Assert.Equal(FlightStatus.Completed, end.State.Status);
        Assert.True(VelocityPlan.Compatible(end.Ship, end.Target!));
        Assert.InRange(double.Hypot(end.Ship.X - end.Target!.X, end.Ship.Y - end.Target.Y), 0, 1.00001);
        var coarse = Advance(start, 78500);
        Assert.Equal(end.Ship.Y, coarse.Ship.Y, 6);
    }

    [Fact]
    public void PursuesAndReacquiresWithoutThrottleOrAStaleMeeting()
    {
        var f = Advance(Live(new("t", 1000, 0, 2, 90), 1), 1375);
        Assert.Equal(5.5, f.Ship.Direction, 7);
        Assert.Equal(1, f.Ship.SpeedKmS);
        Assert.Equal("unreachable", f.State.Reason);
        Assert.Null(f.State.MeetingMs);
        Assert.Null(f.State.CoastCourse);
        var turned = f with { Target = f.Target! with { Direction = 270, SpeedKmS = .6 } };
        Assert.Null(Advance(turned, 624).State.MeetingMs);
        var reacquired = Advance(turned, 625);
        Assert.Null(reacquired.State.Reason);
        Assert.NotNull(reacquired.State.CoastCourse);
        var end = Advance(reacquired, reacquired.State.MeetingMs!.Value);
        Assert.Equal(FlightStatus.Completed, end.State.Status);
        Assert.InRange(ArrivalPlan.Range(end.Ship, end.Target!.X, end.Target.Y), 0, .100001);
        Assert.Equal(1, end.Ship.SpeedKmS);
    }

    [Fact]
    public void DepartureBeforeContactCannotCompleteAtAnObsoleteMarker()
    {
        var f = Advance(Live(new("t", 0, -100, 1, 0)), 4850);
        Assert.Equal(100, f.State.MeetingMs);
        var changed = Advance(f with { Target = f.Target! with { Direction = 90, X = 75 } }, 120);
        Assert.Equal(FlightStatus.Running, changed.State.Status);
        Assert.NotSame(f.State.CoastCourse, changed.State.CoastCourse);
        var lost = Advance(changed with { Target = new("other", 0, 0, 0, 0) }, 250);
        Assert.Equal("t", lost.State.TargetId);
        Assert.Equal("target_lost", lost.State.Reason);
        Assert.Null(lost.State.MeetingMs);
        Assert.Null(lost.State.CoastCourse);
    }

    [Fact]
    public void LongRangeContactEntersTheRollingHorizonAndRemainsReachable()
    {
        var start = Live(new("t", 0, -6100, 0, 0), 1);
        var far = Advance(start, 5000);
        Assert.Equal("horizon", far.State.Reason);
        var near = Advance(far, 6000);
        Assert.NotNull(near.State.MeetingMs);
        var end = Advance(near, near.State.MeetingMs!.Value);
        Assert.Equal(FlightStatus.Completed, end.State.Status);
        Assert.Equal(1, end.Ship.SpeedKmS);
    }

    [Theory]
    [InlineData(-242, 176, .6, 225, 1.5)]
    [InlineData(-242, 176, .61, 218, .7)]
    [InlineData(140, -330, .42, 78, .7)]
    [InlineData(70, 180, 0, 0, .7)]
    public void TurnThenTangentMatchesExecution(double x, double y, double speed, double heading, double player)
    {
        var frame = Frame(new("t", x, y, speed, heading), player);
        var trace = new List<ObjectMotionSnapshot> { frame.Ship };
        var hit = MeetingPlan.Forecast(frame, trace: trace.Add).Hit!.Value;
        Assert.True(trace.Count > 2);
        Assert.All(trace, p => Assert.Equal(player, p.SpeedKmS));
        for (int i = 1; i < trace.Count; i++)
        {
            Assert.InRange(Math.Abs(ArrivalPlan.Delta(trace[i - 1].Direction, trace[i].Direction)), 0, 1.00001);
            var bearing = ArrivalPlan.Bearing(trace[i].X - trace[i - 1].X, trace[i].Y - trace[i - 1].Y);
            Assert.InRange(Math.Abs(ArrivalPlan.Delta(trace[i - 1].Direction, bearing)), 0, .501);
        }
        var ship = trace[^1];
        Assert.InRange(ArrivalPlan.Range(ship, hit.X, hit.Y), .095, .100001);
        var at = MeetingPlan.TargetAt(frame, hit.Ms);
        Assert.Equal((at.X, at.Y), (hit.X, hit.Y));
        var run = frame;
        while (run.MotionTimeMs < hit.Ms)
        {
            long dt = Math.Min(1379, hit.Ms - run.MotionTimeMs);
            var step = MeetingPlan.Step(run with { DeltaMs = dt });
            var whole = MeetingPlan.Step(frame with { DeltaMs = run.MotionTimeMs + dt });
            Assert.Equal(whole.Ship.X, step.Ship.X, 5);
            Assert.Equal(whole.Ship.Y, step.Ship.Y, 5);
            Assert.Equal(player, step.Ship.SpeedKmS);
            run = run with { Ship = step.Ship, Target = MeetingPlan.TargetAt(run, dt),
                MotionTimeMs = run.MotionTimeMs + dt, State = step.State };
        }
        Assert.Equal(FlightStatus.Completed, run.State.Status);
        Assert.Equal(ship.X, run.Ship.X, 5);
        Assert.Equal(ship.Y, run.Ship.Y, 5);
    }

    [Fact]
    public void ReplanningNearTangentDoesNotLoseTheContact()
    {
        for (int angle = 0; angle < 360; angle += 15)
        {
            var f = Frame(new("t", -242, 176, .6, angle), 1.5);
            var trace = new List<ObjectMotionSnapshot>();
            var solution = MeetingPlan.Forecast(f, trace: trace.Add);
            var hit = solution.Hit!.Value;
            double turn = (trace.Count - 2) * 250;
            for (long ms = (long)turn - 300; ms <= turn + 500; ms += 50)
            {
                if (ms < 0 || ms >= hit.Ms) continue;
                var flown = MeetingPlan.Step(f with { DeltaMs = ms });
                var next = f with { Ship = flown.Ship, Target = MeetingPlan.TargetAt(f, ms), State = flown.State, MotionTimeMs = ms };
                var updated = MeetingPlan.Forecast(next);
                Assert.True(updated.Hit is { } at && Math.Abs(at.Ms + ms - hit.Ms) <= 1,
                    $"Heading {angle}, t={ms}, initial {hit.Ms}, remaining {updated.Hit?.Ms}, {updated.Reason}");
            }
        }
    }

    [Fact]
    public void StraightIncomingFasterTargetAndCoastAfterContact()
    {
        var frame = Frame(new("t", 0, -100, 3, 180), 1);
        frame = frame with { Ship = frame.Ship with { Direction = 0 }, DeltaMs = 4000 };
        var step = MeetingPlan.Step(frame);
        Assert.Equal(FlightStatus.Completed, step.State.Status);
        Assert.Equal(2475, step.UsedMs);
        Assert.Equal(-40, step.Ship.Y, 6);
        Assert.Equal(1, step.Ship.SpeedKmS);
    }

    [Theory]
    [InlineData(0, "need_speed")]
    [InlineData(.7, "unreachable")]
    public void NoThrottleOrInventedPath(double speed, string reason)
    {
        var f = Frame(new("t", 0, -100, 3, 0), speed);
        var result = MeetingPlan.Forecast(f, trace: _ => Assert.Fail("No trajectory expected"));
        Assert.Null(result.Hit);
        Assert.Equal(reason, result.Reason);
        Assert.Equal(speed, MeetingPlan.Step(f with { DeltaMs = 5000 }).Ship.SpeedKmS);
    }
}
