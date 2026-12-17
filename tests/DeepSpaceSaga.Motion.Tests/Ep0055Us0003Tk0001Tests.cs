using DeepSpaceSaga.Contracts;

namespace DeepSpaceSaga.Motion.Tests;

public sealed class Ep0055Us0003Tk0001Tests
{
    private static SpeedPlan Plan(double current, double target) => SpeedPlan.Create(current, target, 1, .2, .4);

    [Fact]
    public void ReachSixHundred()
    {
        var plan = Plan(0, 600);
        var (pose, path) = plan.Sample(new("p", 0, 0, 0, 0), 5000);
        Assert.Equal(.6, pose.SpeedKmS, 8);
        Assert.Equal(2.1, path, 8);
        Assert.Equal(-21, pose.Y, 8);
    }

    [Fact]
    public void ThenTwoHundred()
    {
        var plan = Plan(.6, 200);
        var (pose, path) = plan.Sample(new("p", 0, 0, .6, 0, TurnHoldRateDegPerSec: 5), 3000);
        Assert.Equal(.2, pose.SpeedKmS);
        Assert.Equal(15, pose.Direction, 8);
        Assert.Equal(.8, path, 8);
    }

    [Fact]
    public void StopEqualsZero()
    {
        var plan = Plan(.8, 0);
        Assert.Equal(2000, plan.DurationMs);
        Assert.Equal(.8, plan.DistanceKm, 8);
        Assert.Equal(0, plan.Sample(new("p", 0, 0, .8, 0), 4000).Ship.SpeedKmS);
    }

    [Fact]
    public void RejectInvalidSpeed()
    {
        foreach (double target in new[] { -1, double.PositiveInfinity, double.NaN, 1001 })
            Assert.Throws<ArgumentOutOfRangeException>(() => Plan(.5, target));
    }

    [Fact]
    public void StopMaxParityMotion()
    {
        foreach (double target in new[] { 0d, 1000d })
        {
            var pose = new ObjectMotionSnapshot("p", 0, 0, .4, 30, MaxSpeedKmS: 1, TurnHoldRateDegPerSec: 12);
            var expected = HoldMotion.Sample(pose with { SpeedHoldAccelerationKmS2 = target == 0 ? -.4 : .2 }, 8000);
            var actual = Plan(.4, target).Sample(pose, 8000).Ship;
            Assert.Equal(expected.SpeedKmS, actual.SpeedKmS, 8);
            Assert.Equal(expected.X, actual.X, 8);
            Assert.Equal(expected.Y, actual.Y, 8);
        }
    }
}
