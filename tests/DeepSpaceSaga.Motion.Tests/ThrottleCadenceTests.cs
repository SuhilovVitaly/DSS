using DeepSpaceSaga.Contracts;
using DeepSpaceSaga.Motion;
using Xunit;

namespace DeepSpaceSaga.Motion.Tests;

public class ThrottleCadenceTests
{
    // Snapshot seq50. Start braking at maximum speed, then reverse the preset on AST-0008.
    private static FlightFrame Start(int id)
    {
        var ship = new ObjectMotionSnapshot("SPC-0001", 27467432.970672578, -16308995.509497104, 6, 305.0399999999879);
        ObjectMotionSnapshot target = id switch
        {
            9 => new("AST-0009", 27467401.833120268, -16309482.256894037, 3.3649160446283903, 346.3851149475274),
            11 => new("AST-0011", 27466866.00153434, -16309091.694784949, 3.3804912573311805, 288.03288303131416),
            _ => new("AST-0008", 27467430.24439412, -16309193.300216887, 1.4831121375133471, 3.539045032755328)
        };
        FlightRequest request = id == 8
            ? new(FlightModes.Route, Points: [new(null, null, target.ObjectId)], FinalMode: FlightFinal.Pass, PilotSpeed: true)
            : new(FlightModes.Intercept, InterceptKind: id == 9 ? FlightRequest.CoastIntercept : "Match", PilotSpeed: true);
        return new(new("order", ship.ObjectId, "engine", request, target.ObjectId, PilotTargetMps: id == 8 ? 1800 : 3500),
            ship, target, .04, .04, 6, 4, 13740, 0);
    }

    [Theory]
    [InlineData(9)]
    [InlineData(11)]
    [InlineData(8)]
    public void ChangingThrottleOrObservedCourseDiscardsUnfinishedSample(int id)
    {
        var origin = Start(id);
        var prefix = PilotNavigation.Step(origin with { DeltaMs = 173 });
        bool approach = PilotNavigation.IsApproachTo(origin.State.Request);
        if (approach)
        {
            Assert.Null(prefix.State.Slice);
            Assert.NotNull(prefix.State.PassRoute!.Profile);
        }
        else Assert.NotNull(prefix.State.Slice);
        var frame = origin with
        {
            State = prefix.State, Ship = prefix.Ship, Target = MeetingPlan.TargetAt(origin, 173),
            MotionTimeMs = origin.MotionTimeMs + 173, DeltaMs = 127
        };
        Check(frame with { State = frame.State with { PilotTargetMps = 6000 } });
        var turned = frame with { Target = frame.Target! with { Direction = 120 } };
        if (approach)
        {
            var checkedAtBoundary = PilotNavigation.Step(turned with { DeltaMs = 827 });
            Assert.Equal(120, checkedAtBoundary.State.PassRoute!.TargetDirection);
            Assert.Equal(0, checkedAtBoundary.State.PassRoute.ElapsedMs);
        }
        else Check(turned);
        Check(frame with { BrakeKmS2 = .08 });
        static void Check(FlightFrame changed)
        {
            var fresh = PilotNavigation.Step(changed with { State = changed.State with { Slice = null, PassRoute = null } });
            Assert.Equal(fresh, PilotNavigation.Step(changed));
        }
    }

    [Fact]
    public void PartialFramesDoNotAddOppositeTurnsInsideOneSteeringSample()
    {
        var origin = Start(8);
        var first = PilotNavigation.Step(origin with { DeltaMs = 30000 });
        var burn = origin with
        {
            Ship = first.Ship, State = first.State with { PilotTargetMps = 6000 },
            Target = MeetingPlan.TargetAt(origin, 30000), MotionTimeMs = origin.MotionTimeMs + 30000
        };
        var start = PilotNavigation.Step(burn with { DeltaMs = 12210 });
        var frame = burn with
        {
            Ship = start.Ship, State = start.State, Target = MeetingPlan.TargetAt(origin, 42210),
            MotionTimeMs = origin.MotionTimeMs + 42210
        };
        var full = PilotNavigation.Step(frame with { DeltaMs = 50 });
        double turn = ArrivalPlan.Delta(frame.Ship.Direction, full.Ship.Direction);
        for (int ms = 10; ms < 50; ms += 10)
        {
            var prefix = PilotNavigation.Step(frame with { DeltaMs = ms });
            Assert.Equal(turn * ms / 50, ArrivalPlan.Delta(frame.Ship.Direction, prefix.Ship.Direction), 7);
        }
    }

    [Theory]
    [InlineData(9)]
    [InlineData(11)]
    [InlineData(8)]
    public void FrameBoundariesDoNotChangeCourseOrArrival(int id)
    {
        var origin = Start(id);
        var coarse = origin;
        var split = origin;
        for (int second = 0; second < 210; second++)
        {
            if (second == 30 && id == 8)
            {
                coarse = coarse with { State = coarse.State with { PilotTargetMps = 6000 } };
                split = split with { State = split.State with { PilotTargetMps = 6000 } };
            }
            var reference = PilotNavigation.Step(coarse with { DeltaMs = 1000 });
            int elapsed = 0;
            double distance = 0;
            while (elapsed < 1000)
            {
                int dt = Math.Min(173, 1000 - elapsed);
                var step = PilotNavigation.Step(split with { DeltaMs = dt });
                elapsed += dt;
                distance += step.DistanceKm;
                split = Advance(split, step, dt);
                if (step.State.Status != FlightStatus.Running)
                {
                    Assert.Equal(reference.UsedMs, elapsed - dt + step.UsedMs);
                    break;
                }
            }
            Assert.Equal(reference.State.Request.Mode, split.State.Request.Mode);
            Assert.Equal(reference.State.Status, split.State.Status);
            if (reference.State.Status == FlightStatus.Completed) return;
            Assert.InRange(ArrivalPlan.Range(reference.Ship, split.Ship.X, split.Ship.Y), 0, .00001);
            Assert.Equal(reference.Ship.Direction, split.Ship.Direction, 5);
            Assert.Equal(reference.Ship.SpeedKmS, split.Ship.SpeedKmS, 7);
            Assert.InRange(Math.Abs(reference.DistanceKm - distance), 0, 1e-7);
            coarse = Advance(coarse, reference, 1000);
        }
        Assert.Fail("Maneuver did not finish.");

        FlightFrame Advance(FlightFrame frame, FlightStep step, long ms) => frame with
        {
            Ship = step.Ship, State = step.State, MotionTimeMs = frame.MotionTimeMs + ms,
            Target = MeetingPlan.TargetAt(origin, frame.MotionTimeMs + ms - origin.MotionTimeMs)
        };
    }
}
