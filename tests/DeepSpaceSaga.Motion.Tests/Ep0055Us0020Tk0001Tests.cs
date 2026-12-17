using DeepSpaceSaga.Contracts;

namespace DeepSpaceSaga.Motion.Tests;

public sealed class Ep0055Us0020Tk0001Tests
{
    private static FlightFrame F => new(new("e", "p", "m", new(FlightModes.Escape), "t"), new("p", 0, 0, 1, 0), new("t", 0, 300, 1, 0), 1, 1, 4, 45, 0, 60000);
    [Fact]
    public void SlowerFollower()
    {
        var r = EscapePlan.Step(F);
        var target = MeetingPlan.TargetAt(F, 60000);
        // Straight acceleration alone would yield a 205.5 km gap (30 + 235.5 - 60).
        Assert.True(ArrivalPlan.Range(r.Ship, target.X, target.Y) >= 205.5 - 1e-6);
        Assert.True(EscapePlan.Choose(F).MinimumKm >= 30 - 1e-6);
        Assert.InRange(r.Ship.SpeedKmS, 3.9999, F.MaxSpeedKmS);
        Assert.Equal(0, r.State.EscapeRemainingMs);
        Assert.Equal("escape_timeout", r.State.Reason);
        Assert.Equal("EscapeRisk", EscapePlan.Step(F with { DeltaMs = 0, Target = new("t", 0, 300, 5, 0) }).State.Phase);
    }

    [Fact]
    public void TurnTieBreak()
    {
        var left = new EscapePlan.Candidate(315, -45, 1, 10);
        Assert.True(EscapePlan.Better(left, new(45, 45, 1, 10)));
        Assert.False(EscapePlan.Better(left, new(0, 0, 1, 10)));
        Assert.False(EscapePlan.Better(left, new(90, 90, 2, 5)));
    }

    [Fact]
    public void SweptMinimum()
    {
        Assert.Equal(20, EscapePlan.Closest(-100, 200, 100, 200), 8);
        Assert.Equal(0, EscapePlan.Closest(-10, 0, 10, 0));
        Assert.Equal(10, EscapePlan.Closest(100, 0, 100, 0));
    }
}
