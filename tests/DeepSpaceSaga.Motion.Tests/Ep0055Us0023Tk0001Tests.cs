using DeepSpaceSaga.Contracts;

namespace DeepSpaceSaga.Motion.Tests;

public sealed class Ep0055Us0023Tk0001Tests
{
    [Fact]
    public void AbsoluteOrPercent()
    {
        var r = new FlightRequest(FlightModes.Route);
        Assert.Equal(1, CruiseLimit.Resolve(r, 1));
        Assert.Equal(.5, CruiseLimit.Resolve(r with { LimitMps = 500 }, 1));
        Assert.Equal(.75, CruiseLimit.Resolve(r with { LimitPercent = 75 }, 1));
        Assert.Null(CruiseLimit.Resolve(r with { LimitMps = 1, LimitPercent = 2 }, 1));
        foreach (double v in new[] { 0, -1, 101, double.NaN }) Assert.Null(CruiseLimit.Resolve(r with { LimitPercent = v }, 1));
    }

    [Fact]
    public void LowerWhileMoving()
    {
        var f = new FlightFrame(new("id", "p", "m", new(FlightModes.Route)), new("p", 0, 0, .8, 0), null, .1, .1, 1, 10, 0, 0);
        var plan = CruiseLimit.Reduce(f, .5);
        Assert.Equal(.8, plan.Sample(f.Ship, 0).Ship.SpeedKmS);
        Assert.Equal(.7, plan.Sample(f.Ship, 1000).Ship.SpeedKmS, 8);
        Assert.Equal(.5, plan.Sample(f.Ship, 5000).Ship.SpeedKmS);
        Assert.Equal(0, CruiseLimit.Reduce(f, 1).Acceleration);
    }

    [Fact]
    public void FixedPassConflict()
    {
        var r = new FlightRequest(FlightModes.Route, Points: [new(1, 2)], FinalMode: FlightFinal.Pass, LimitMps: 400);
        Assert.Null(CruiseLimit.Resolve(r, 1));
        Assert.Null(CruiseLimit.Resolve(new(FlightModes.AlignTo, LimitPercent: 90), 1));
    }
}
