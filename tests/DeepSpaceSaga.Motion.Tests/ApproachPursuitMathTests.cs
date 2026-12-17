using DeepSpaceSaga.Contracts;

namespace DeepSpaceSaga.Motion.Tests;

public class ApproachPursuitMathTests
{
    [Fact]
    public void OnlyEqualLengthsPreferTheLongerStraightFinish()
    {
        var early = new ApproachFlyThroughPlan("RSR", 30, 70, 0);
        var late = new ApproachFlyThroughPlan("LSR", 20, 70, 10);
        Assert.True(early.IsPreferredTo(late));
        Assert.False(late.IsPreferredTo(early));
        Assert.False(early.IsPreferredTo(new("LSL", 30, 70, 0)));
        Assert.False(new ApproachFlyThroughPlan("RLR", 20, 80, 0).IsPreferredTo(late));
        var shorter = late with { ThirdRemainingUnits = 9.9999999 };
        Assert.True(shorter.IsPreferredTo(early));
        Assert.False(early.IsPreferredTo(shorter));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(1)]
    public void EqualLengthRightAndLeftEntriesChooseTheStraightFinish(double targetSpeed)
    {
        // With a 3.5-radian right turn this straight length makes RSR and LSR
        // equal. The alternative LSR finishes with a 0.7336-radian turn.
        const double arc = 3.5, straight = 5.766365668403711, speed = 3;
        const int turn = 4;
        double radius = speed * 10 / (turn * Math.PI / 180);
        double heading = 450 - arc * 180 / Math.PI;
        double x = (Math.Sin(arc) + straight) * radius, y = (Math.Cos(arc) - 1) * radius;
        double length = (arc + straight) * radius;
        var request = new FlightRequest(FlightModes.Route, Points: [new(null, null, "target")],
            PilotSpeed: true, FinalMode: FlightFinal.Pass);
        var frame = new FlightFrame(RoutePlan.Select(new("pass", "ship", "motor", request), 0),
            new("ship", 0, 0, speed, heading), new("target", x - length * targetSpeed / speed, y, targetSpeed, 90),
            .04, .04, 6, turn, 0, 0);
        var route = PilotNavigation.PlanApproachTo(frame)!;
        Assert.Equal(length, route.Length, 6);
        Assert.Equal(0, route.Third, 7);
        var aligned = ApproachLineCaptureMath.PredictPose(route, arc * radius / (speed * 10) * 1000);
        Assert.Equal(90, aligned.Direction, 6);
        Assert.Equal(y, aligned.Y, 6);
        var crossing = PilotNavigation.Step(frame with { DeltaMs = (long)Math.Ceiling(route.DurationMs) });
        Assert.Equal(FlightStatus.Completed, crossing.State.Status);
        Assert.Equal(y, crossing.Ship.Y, 6);
        Assert.InRange(crossing.Ship.X, x - 1e-6, x + .031);
        Assert.Equal(speed, crossing.Ship.SpeedKmS);
    }

    [Fact]
    public void ShorterEntryWinsEvenWhenItTurnsAtTheEnd()
    {
        const double arc = 3.5, straight = 5.766365668403711 + .0001;
        double radius = 30 / (4 * Math.PI / 180);
        var plan = ApproachPursuitMath.CreateFlyThroughPlan(0, 0, 450 - arc * 180 / Math.PI, 3,
            (Math.Sin(arc) + straight) * radius, (Math.Cos(arc) - 1) * radius, 90, 4);
        Assert.True(plan.RemainingUnits < (arc + straight) * radius);
        Assert.True(plan.ThirdRemainingUnits > 0);
    }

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
        var route = new ApproachRoute(10000, 9998.25, 0, 0.7, 4, plan.Type,
            plan.FirstRemainingUnits, plan.SecondRemainingUnits, plan.ThirdRemainingUnits, 10400, 10000, 256);
        var end = ApproachLineCaptureMath.PredictPose(route, route.DurationMs);
        Assert.Equal(10400, end.X, 6);
        Assert.Equal(10000, end.Y, 6);
        Assert.Equal(256, end.Direction, 6);
    }
}
