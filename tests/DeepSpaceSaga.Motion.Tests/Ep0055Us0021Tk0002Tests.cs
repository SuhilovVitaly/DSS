using DeepSpaceSaga.Contracts;
using static DeepSpaceSaga.Motion.FlightEstimatePlan;

namespace DeepSpaceSaga.Motion.Tests;

public sealed class Ep0055Us0021Tk0002Tests
{
    [Fact]
    public void FirstBoundary()
    {
        var r = Quote(new(125, 10, 0), new Leg(864, 864000));
        Assert.Equal(864, r.DistanceKm); Assert.Equal(864000, r.MotionMs);
        Assert.Equal(72 * 3600000, r.CalendarMs); Assert.Equal(86.4m, r.CostKg); Assert.Equal(38.6m, r.FreeAfterKg);
    }

    [Fact]
    public void CoveredLeg()
    {
        var b = new FlightFuelBasis(2, 10, 14, "v", "p", 120);
        var r = Quote(b, new Leg(60, 30000, "v"), new Leg(35, 35000));
        Assert.Equal(7, r.ReservedAfterKg); Assert.Equal(10.5m, r.CostKg);
        Assert.Equal(1.5m, r.MissingKg); Assert.Equal(0, r.FreeAfterKg);
        Assert.Equal(r, Quote(b, new Leg(60, 30000, "v"), new Leg(35, 35000)));
        Assert.Null(Quote(b, new Leg(121, 30000, "v")).CostKg);
    }

    [Fact]
    public void UnknownEnd()
    {
        Assert.Null(Quote(null).MotionMs);
        Assert.Null(Quote(null, new Leg(1, 100)).CostKg);
        Assert.Null(Quote(new(4, 10), new Leg(1, 0, "old")).FreeAfterKg);
        Assert.Null(Quote(null, new Leg(double.NaN, 0)).DistanceKm);
        Assert.Null(Quote(null, new Leg(1, long.MaxValue)).CalendarMs);
    }
}
