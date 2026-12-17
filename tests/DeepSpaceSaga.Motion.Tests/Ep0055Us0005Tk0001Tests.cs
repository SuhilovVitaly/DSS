using DeepSpaceSaga.Contracts;

namespace DeepSpaceSaga.Motion.Tests;

public sealed class Ep0055Us0005Tk0001Tests
{
    private static FlightFrame Frame(double x, double y, double v = 0) =>
        new(new("id", "p", "m", new(FlightModes.Route, Points: [new(x, y)]), X: x, Y: y), new("p", 0, 0, v, 0), null, 1, 1, 4, 30, 0, 60000);

    [Fact]
    public void StartAtRest()
    {
        var f = Frame(100, 0);
        var mid = ArrivalPlan.Step(f with { DeltaMs = 1000 });
        Assert.Equal("Turn", mid.State.Phase);
        Assert.Equal(30, mid.Ship.Direction, 7);
        var end = ArrivalPlan.Step(f);
        Assert.Equal(FlightStatus.Completed, end.State.Status);
        Assert.Equal(100, end.Ship.X, 6);
    }

    [Fact]
    public void StopInsideTolerance()
    {
        var f = Frame(0, -201, 2);
        var end = ArrivalPlan.Step(f);
        Assert.Equal(0, end.Ship.SpeedKmS);
        Assert.Equal(20.1, end.DistanceKm, 6);
        Assert.InRange(end.State.ErrorKm!.Value, 0, .1);
        var piece = ArrivalPlan.Step(f with { DeltaMs = 1234 });
        var split = ArrivalPlan.Step(f with { Ship = piece.Ship, State = piece.State, DeltaMs = 58766 });
        Assert.Equal(end.Ship.Y, split.Ship.Y, 6);
    }

    [Fact]
    public void TooShortForBraking()
    {
        var f = Frame(0, -5, 4);
        Assert.True(ArrivalPlan.GoAround(f));
        var pass = ArrivalPlan.Step(f with { DeltaMs = 130 });
        Assert.Equal("GoAround", pass.State.Phase);
        Assert.True(pass.Ship.SpeedKmS > 0);
        var end = ArrivalPlan.Step(f);
        Assert.Equal(-5, end.Ship.Y, 6);
        Assert.True(end.DistanceKm > 8);
    }

    [Fact]
    public void ExplicitCentreMotion()
    {
        var f = Frame(0, -.9);
        var end = ArrivalPlan.Step(f);
        Assert.Equal(0, end.Ship.Y);
        Assert.Equal(FlightStatus.Completed, end.State.Status);
        Assert.Equal(FlightStatus.Running, ArrivalPlan.Step(Frame(0, -.9, 2) with { DeltaMs = 1 }).State.Status);
    }
}
