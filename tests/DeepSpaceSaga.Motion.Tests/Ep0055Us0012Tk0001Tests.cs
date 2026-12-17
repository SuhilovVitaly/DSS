using DeepSpaceSaga.Contracts;
using static DeepSpaceSaga.Motion.FormationPlan;

namespace DeepSpaceSaga.Motion.Tests;

public sealed class Ep0055Us0012Tk0001Tests
{
    private static FlightFrame Frame => new(new("f", "p", "m", new(FlightModes.Follow, DistanceKm: 5), "t"),
 new("p", 0, 0, 0, 0), new("t", 0, -100, 1, 0), 1, 1, 4, 60, 0, 1000);
    private static FlightFrame Advance(FlightFrame f, double heading, double speed)
    {
        f = f with { Target = f.Target! with { Direction = heading, SpeedKmS = speed } };
        var r = Step(f);
        return f with { Ship = r.Ship, Target = MeetingPlan.TargetAt(f, 1000), State = r.State, MotionTimeMs = f.MotionTimeMs + 1000 };
    }
    [Fact]
    public void JoinFromRest()
    {
        var f = Frame;
        for (int i = 0; i < 90; i++)
        {
            f = Advance(f, 0, 1);
            if (i >= 29) Assert.InRange(f.State.ErrorKm!.Value, 0, .25);
        }
        Assert.Equal(FlightStatus.Running, f.State.Status);
    }

    [Fact]
    public void FollowTurn()
    {
        var f = Frame;
        for (int i = 0; i < 90; i++) f = Advance(f, Math.Min(i, 45), 1);
        Assert.Equal(45, f.State.LeaderHeading);
        Assert.True(f.State.ErrorKm < .25);
    }

    [Fact]
    public void StopAndRestart()
    {
        var f = Frame;
        for (int i = 0; i < 30; i++) f = Advance(f, 0, 1);
        for (int i = 0; i < 60; i++) f = Advance(f, 180, 0);
        Assert.Equal(0, f.State.LeaderHeading);
        Assert.Equal(0, f.Ship.SpeedKmS, 6);
        for (int i = 0; i < 40; i++) f = Advance(f, 0, 1.5);
        Assert.True(f.State.ErrorKm < .25);
    }

    [Fact]
    public void AsternSwitchMotion()
    {
        var step = Step(Frame with { Target = new("t", 50, 0, 1, 0), DeltaMs = 0 });
        Assert.Equal(Math.Sqrt(50), step.State.ErrorKm!.Value, 8);
        Assert.True(step.State.Correcting);
    }
}
