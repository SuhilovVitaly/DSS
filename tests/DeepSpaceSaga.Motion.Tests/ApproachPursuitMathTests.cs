namespace DeepSpaceSaga.Motion.Tests;

public class ApproachPursuitMathTests
{
    [Fact]
    public void Default_asteroid_pose_uses_one_right_straight_right_tail_entry()
    {
        var plan = ApproachPursuitMath.CreateFlyThroughPlan(
            shipX: 10000, shipY: 9998.25,
            shipDirectionDegrees: 0,
            shipSpeedKmS: 0.7,
            targetX: 10400, targetY: 10000,
            targetDirectionDegrees: 256,
            angularInertiaDegPerSec: 4);

        Assert.Equal("RSR", plan.Type);
        Assert.InRange(plan.RemainingUnits, 700, 800);
        Assert.True(plan.FirstRemainingUnits > 0);
        Assert.True(plan.ThirdRemainingUnits > 0);
    }

    [Fact]
    public void Fly_through_plan_finishes_with_exact_target_direction()
    {
        var plan = ApproachPursuitMath.CreateFlyThroughPlan(
            10000, 9998.25, 0, 0.7,
            10400, 10000, 256, 4);
        var route = new DeepSpaceSaga.Contracts.ApproachRoute(10000, 9998.25, 0, 0.7, 4, plan.Type,
            plan.FirstRemainingUnits, plan.SecondRemainingUnits, plan.ThirdRemainingUnits, 10400, 10000, 256);
        var end = ApproachLineCaptureMath.PredictPose(route, route.DurationMs);
        Assert.Equal(10400, end.X, 6);
        Assert.Equal(10000, end.Y, 6);
        Assert.Equal(256, end.Direction, 6);
    }
}
