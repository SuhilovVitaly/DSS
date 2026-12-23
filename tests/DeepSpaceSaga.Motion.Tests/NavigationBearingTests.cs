using DeepSpaceSaga.Contracts;
using DeepSpaceSaga.Motion;

namespace DeepSpaceSaga.Motion.Tests;

public sealed class NavigationBearingTests
{
    [Theory]
    [InlineData(-240, 22, 78217)]
    [InlineData(-153, -241, 84191)]
    [InlineData(-242, 176, 75169)]
    public void InsideNearCircleTakesOppositeTangent(double x, double y, int expected)
    {
        var f = new FlightFrame(new("a", "p", "m", new(FlightModes.AlignTo, PilotSpeed: true), X: x, Y: y),
            new("p", 0, 0, 3.917, 0), null, .04, .04, 6, 4, 0, expected);
        var step = BearingPlan.Step(f);
        Assert.Equal(FlightStatus.Completed, step.State.Status);
        Assert.Equal(expected, step.UsedMs);
        Assert.InRange(Math.Abs(ArrivalPlan.Delta(step.Ship.Direction, BearingPlan.Toward(step.Ship, x, y)!.Value)), 0, .00001);
        var before = BearingPlan.Step(f with { DeltaMs = expected - 1 });
        Assert.Equal(FlightStatus.Running, before.State.Status);
        var split = BearingPlan.Step(f with { Ship = before.Ship, State = before.State, MotionTimeMs = expected - 1, DeltaMs = 1 });
        Assert.Equal(FlightStatus.Completed, split.State.Status);
        var current = f;
        for (long ms = 0; ms < expected; ms += 500)
        {
            var next = BearingPlan.Step(current with { DeltaMs = Math.Min(expected - ms, 500) });
            current = current with { State = next.State, Ship = next.Ship, MotionTimeMs = ms + 500 };
        }
        Assert.Equal(FlightStatus.Completed, current.State.Status);
        Assert.InRange(ArrivalPlan.Range(current.Ship, step.Ship.X, step.Ship.Y), 0, .00001);
    }

    [Fact]
    public void MovingBearingChecksTargetAtCompletion()
    {
        var f = new FlightFrame(new("a", "p", "m", new(FlightModes.AlignTo, PilotSpeed: true), "rock"),
            new("p", 0, 0, .7, 0), new("rock", 91, -203, 4.14233673773522, 291.96834736074857), .04, .04, 6, 4, 0, 30000);
        var end = BearingPlan.Step(f);
        Assert.Equal(FlightStatus.Completed, end.State.Status);
        var first = BearingPlan.Step(f with { DeltaMs = 683 });
        var split = BearingPlan.Step(f with { Ship = first.Ship, State = first.State,
            MotionTimeMs = 683, Target = MeetingPlan.TargetAt(f, 683) });
        Assert.Equal(end.UsedMs, 683 + split.UsedMs);
        var t = MeetingPlan.TargetAt(f, end.UsedMs);
        var ship = BearingPlan.Step(f with { DeltaMs = end.UsedMs }).Ship;
        var prev = BearingPlan.Step(f with { DeltaMs = end.UsedMs - 1 }).Ship;
        var before = MeetingPlan.TargetAt(f, end.UsedMs - 1);
        Assert.True(ArrivalPlan.Delta(prev.Direction, BearingPlan.Toward(prev, before.X, before.Y)!.Value) > 0);
        Assert.InRange(ArrivalPlan.Delta(ship.Direction, BearingPlan.Toward(ship, t.X, t.Y)!.Value), -.02, .00001);
    }
}
