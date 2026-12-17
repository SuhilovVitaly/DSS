using DeepSpaceSaga.Contracts;

namespace DeepSpaceSaga.Motion.Tests;

public sealed class Ep0055Us0006Tk0001Tests
{
    private static FlightFrame Frame(double from, double? to) =>
        new(new("id", "p", "m", new(FlightModes.AlignTo, HeadingDeg: to)), new("p", 0, 0, 0, from), null, 1, 1, 4, 10, 0, 20000);

    [Fact]
    public void RightVersusUp()
    {
        var f = Frame(0, null) with { Target = new("other", 100, 0, 0, 0) };
        var end = BearingPlan.Step(f);
        Assert.Equal(90, end.Ship.Direction, 7);
        Assert.Equal(0, f.Target.Direction);
        Assert.Equal(0, end.Ship.X);
    }

    [Fact]
    public void WrapAndHalfTurn()
    {
        Assert.Equal(1, BearingPlan.Step(Frame(359, 1)).Ship.Direction, 7);
        Assert.Equal(350, BearingPlan.Step(Frame(0, 180) with { DeltaMs = 1000 }).Ship.Direction, 7);
    }

    [Fact]
    public void NoBearingAtCoincidence()
    {
        var f = Frame(0, null) with { Target = new("other", 0, 0, 0, 0) };
        Assert.Null(BearingPlan.Toward(f.Ship, 0, 0));
        Assert.Equal("no_bearing", BearingPlan.Step(f).State.Reason);
    }

    [Fact]
    public void AngleInputMotion()
    {
        Assert.Equal(0, BearingPlan.Angle(360));
        Assert.Null(BearingPlan.Angle(361));
        Assert.Null(BearingPlan.Angle(double.NaN));
        Assert.Equal(270, BearingPlan.Step(Frame(0, 270)).Ship.Direction, 7);
    }
}
