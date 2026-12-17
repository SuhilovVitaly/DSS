using DeepSpaceSaga.Contracts;

namespace DeepSpaceSaga.Motion.Tests;

public sealed class CoastInterceptTests
{
    private static FlightFrame Frame(ObjectMotionSnapshot target, double speed = .7) => new(
        new("order", "player", "engine", new(FlightModes.Intercept, InterceptKind: FlightRequest.CoastIntercept), "t"),
        new("player", 0, 0, speed, 7), target, .4, .4, 6, 4, 0, 0);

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
