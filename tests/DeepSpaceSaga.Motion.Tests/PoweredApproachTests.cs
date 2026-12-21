using DeepSpaceSaga.Contracts;

namespace DeepSpaceSaga.Motion.Tests;

public sealed class PoweredApproachTests
{
    // Default_500, tactical snapshots 25 and 68. Time is in motion milliseconds.
    private static FlightFrame Start(bool orbit)
    {
        var ship = new ObjectMotionSnapshot("SPC-0001", -3738220.6188383815, -41990071.66455408, .9066, 0);
        var target = orbit
            ? new ObjectMotionSnapshot("SPC-1053", -3737230.135399418, -41987831.690535374, .005999691117293886,
                84.9138034798782, Orbit: new(42154960.069453284, 42154960.069453284, 1324405309648328, 354,
                    .9138023908309378, 0, "clockwise"), OrbitSampleSimulationTimeMs: 13355,
                WorldOffsetX: -10.314664764795452, WorldOffsetY: 1141.2246087789536)
            : new ObjectMotionSnapshot("AST-0018", -3738091.807693787, -41989869.14221159,
                .8405976377202842, 138.21026861663705);
        var request = new FlightRequest(FlightModes.Route, Points: [new(null, null, target.ObjectId)],
            FinalMode: FlightFinal.Pass, PilotSpeed: true);
        var state = RoutePlan.Select(new("live", ship.ObjectId, "motor", request, PilotTargetMps: 6000), 0);
        return new(state, ship, target, .04, .04, 6, 4, 13355, 0);
    }

    [Theory]
    [InlineData(false, 90000)]
    [InlineData(true, 110000)]
    public void PassFollowsItsInitialPredictionWithoutAnotherLap(bool orbit, long deadline)
    {
        var start = Start(orbit);
        var plan = PilotNavigation.PlanApproachTo(start)!;
        Assert.NotNull(plan);
        long crossing = (long)Math.Ceiling(plan.DurationMs);
        Assert.InRange(crossing, 1, deadline);
        foreach (int tick in new[] { 17, 50, 250, 1000, 123456 })
        {
            var f = start;
            for (long t = 0; t < crossing;)
            {
                long dt = Math.Min(tick, crossing - t);
                var step = FlightMotion.Step(f with { DeltaMs = dt })!;
                t += dt;
                var target = MeetingPlan.TargetAt(start, t);
                var pose = ApproachLineCaptureMath.PredictPose(plan, t);
                Assert.InRange(Math.Abs(ArrivalPlan.Delta(f.Ship.Direction, step.Ship.Direction)), 0, dt * .004 + 1e-7);
                Assert.InRange(ArrivalPlan.Range(step.Ship, pose.X, pose.Y), 0, .000001);
                Assert.Equal(.9066 + t * .00004, step.Ship.SpeedKmS, 8);
                if (t < crossing)
                {
                    Assert.Equal(plan with { ElapsedMs = t }, step.State.PassRoute);
                    f = f with { Ship = step.Ship, State = step.State, MotionTimeMs = start.MotionTimeMs + t, Target = target };
                }
                else
                {
                    Assert.Equal(FlightModes.SetSpeed, step.State.Request.Mode);
                    Assert.InRange(ArrivalPlan.Range(step.Ship, target.X, target.Y), 0, .006);
                    Assert.InRange(Math.Abs(ArrivalPlan.Delta(step.Ship.Direction, target.Direction)), 0, .000001);
                }
            }
        }
    }

    // Construct a reachable target backwards from a legal flight. Include a
    // direct reversal, almost a full middle turn, and a short straight under braking.
    [Theory]
    [InlineData("LSR", 5.9247268, 2, 11.6687, 0, .1334, .64916)]
    [InlineData("RLR", 0, 6, 18.1709, 82.1984, .8390, 0)]
    [InlineData("LSL", 4.4907755, 2, 30.4098, .5956, 18.2996, 1.27309)]
    [InlineData("LRL", .1091146, 1, 1.6642, .8636, 2.332, .63009)]
    public void ShortOrMissingSegmentDoesNotAddALap(string family, double speed, double preset,
        double first, double second, double last, double targetSpeed)
    {
        var f = Start(false);
        var ship = f.Ship with { SpeedKmS = speed };
        var end = ship;
        int i = 0;
        foreach (double seconds in new[] { first, second, last })
        {
            var drive = SpeedPlan.Create(end.SpeedKmS, preset * 1000, 6, .04, .04);
            double turn = family[i++] switch { 'R' => 4, 'L' => -4, _ => 0 };
            end = drive.Sample(end with { TurnHoldRateDegPerSec = turn }, seconds * 1000).Ship;
        }
        double time = first + second + last;
        var (sin, cos) = Math.SinCos(end.Direction * Math.PI / 180);
        var target = f.Target! with
        {
            X = end.X - targetSpeed * 10 * time * sin, Y = end.Y + targetSpeed * 10 * time * cos,
            SpeedKmS = targetSpeed, Direction = end.Direction
        };
        f = f with { Ship = ship, Target = target, State = f.State with { PilotTargetMps = preset * 1000 } };
        var plan = Assert.IsType<ApproachRoute>(PilotNavigation.PlanApproachTo(f));
        Assert.InRange(plan.DurationMs, 0, time * 1000 + .001);
        var point = ApproachLineCaptureMath.PredictPose(plan, plan.DurationMs);
        Assert.Equal(plan.TargetX, point.X, 5);
        Assert.Equal(plan.TargetY, point.Y, 5);
        Assert.InRange(Math.Abs(ArrivalPlan.Delta(plan.TargetDirection, point.Direction)), 0, 1e-6);
    }
}
