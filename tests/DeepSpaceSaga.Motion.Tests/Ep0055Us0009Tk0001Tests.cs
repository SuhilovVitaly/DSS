using DeepSpaceSaga.Contracts;

namespace DeepSpaceSaga.Motion.Tests;

public sealed class Ep0055Us0009Tk0001Tests
{
    private static FlightFrame Case(ObjectMotionSnapshot target, double speed = 0) => new(
        new("id", "p", "m", new(FlightModes.Intercept), "t"), new("p", 0, 0, speed, 0), target, 1, 1, 4, 40, 0, 30000);

    [Fact]
    public void CrossingFromRest()
    {
        var f = Case(new("t", -30, -200, .5, 90));
        var hit = MeetingPlan.Forecast(f).Hit;
        Assert.NotNull(hit);
        Assert.True(hit.Value.X > -30);
        Assert.Equal(FlightStatus.Completed, MeetingPlan.Step(f).State.Status);
    }

    [Fact]
    public void BetweenSamples()
    {
        var f = Case(new("t", 0, -5, 0, 0), 4);
        var result = MeetingPlan.Step(f);
        Assert.Equal(FlightStatus.Completed, result.State.Status);
        Assert.Equal(-1200, result.Ship.Y, 5);
        Assert.Equal(4, result.Ship.SpeedKmS);
    }

    [Fact]
    public void HorizonIsNotImpossible()
    {
        Assert.Equal("horizon", MeetingPlan.Forecast(Case(new("t", 0, -999999, 0, 0))).Reason);
        Assert.Equal("unreachable", MeetingPlan.Forecast(Case(new("t", 0, -500, 5, 0))).Reason);
    }

    [Fact]
    public void EarlierContactMotion()
    {
        var solution = MeetingPlan.Forecast(Case(new("t", 0, -400, 0, 0), 4), true);
        Assert.Equal(5000, solution.Warning!.Value.Ms);
        Assert.True(solution.Hit!.Value.Ms > solution.Warning.Value.Ms);
    }
}
