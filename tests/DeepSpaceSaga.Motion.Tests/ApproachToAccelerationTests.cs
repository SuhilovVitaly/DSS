using DeepSpaceSaga.Contracts;

namespace DeepSpaceSaga.Motion.Tests;

public sealed class ApproachToAccelerationTests
{
    // Default_500, tactical-map-20261218-082004-740-seq245. Each row used to
    // abandon a short pass for a loop of more than 95 seconds during acceleration.
    [Theory]
    [InlineData(2, -33354195.326730385, 338363.0519401087, 1.3002720991076295, 172.25719595946813)]
    [InlineData(4, -33353650.339774918, 338256.20474223467, 2.8030547675675543, 100.7405756898431)]
    [InlineData(5, -33354292.832486905, 338180.92654485046, 2.089702470149745, 274.58783671207516)]
    [InlineData(12, -33354537.18990525, 338115.045042502, 2.854431994276848, 305.7423362716462)]
    [InlineData(17, -33354395.182263386, 338128.4785156289, 2.5929578340052784, 319.1739169198738)]
    [InlineData(20, -33354158.453177527, 338205.01108330395, 2.708379828298708, 21.838917186244373)]
    public void Snapshot245KeepsShortPassWhileAccelerating(int id, double x, double y, double speed, double heading)
    {
        var ship = new ObjectMotionSnapshot("SPC-0001", -33354052.320120223, 338272.7365167193,
            .9824399999999998, 9.407999999999504);
        var target = new ObjectMotionSnapshot($"AST-{id:D4}", x, y, speed, heading);
        var request = new FlightRequest(FlightModes.Route, Points: [new(null, null, target.ObjectId)],
            FinalMode: FlightFinal.Pass, PilotSpeed: true);
        var order = RoutePlan.Select(new("pass", ship.ObjectId, "motor", request), 0) with { PilotTargetMps = 6000 };
        var start = new FlightFrame(order, ship, target, .04, .04, 6, 4, 0, 0);
        var frame = start;
        double? previous = null;
        while (frame.MotionTimeMs < 125439)
        {
            var plan = PilotNavigation.PlanApproachTo(frame);
            double? eta = plan?.DurationMs - plan?.ElapsedMs;
            if (previous is < 30000)
                Assert.True(eta <= previous + 50, $"{target.ObjectId} at {frame.MotionTimeMs} ms: {previous} -> {eta} ms");
            previous = eta;

            long dt = eta is < 100 ? 1 : 50;
            var step = PilotNavigation.Step(frame with { DeltaMs = dt });
            long time = frame.MotionTimeMs + dt;
            var contact = MeetingPlan.TargetAt(start, time);
            Assert.Equal(Math.Min(6, ship.SpeedKmS + .04 * time / 1000), step.Ship.SpeedKmS, 8);
            Assert.InRange(Math.Abs(ArrivalPlan.Delta(frame.Ship.Direction, step.Ship.Direction)), 0, .004 * dt + 1e-7);
            if (step.State.Request.Mode == FlightModes.SetSpeed)
            {
                Assert.Equal(6000, step.State.Request.SpeedMps);
                Assert.Equal(heading, step.Ship.Direction, 6);
                Assert.InRange(ArrivalPlan.Range(step.Ship, contact.X, contact.Y), 0, .006);
                return;
            }
            Assert.Equal(FlightStatus.Running, step.State.Status);
            Assert.Equal(6000, step.State.PilotTargetMps);
            frame = frame with { State = step.State, Ship = step.Ship, Target = contact, MotionTimeMs = time };
        }
        Assert.Fail($"Missed the first pass of {target.ObjectId} during acceleration.");
    }
}
