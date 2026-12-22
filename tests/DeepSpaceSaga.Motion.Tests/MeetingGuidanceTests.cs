using DeepSpaceSaga.Contracts;
using static DeepSpaceSaga.Motion.PilotNavigation;

namespace DeepSpaceSaga.Motion.Tests;

public sealed class MeetingGuidanceTests
{
    [Fact]
    public void OnePercentIsInclusiveAndDoesNotCompound()
    {
        MeetingChoice fastest = new(10000, 200, 1, null);
        MeetingChoice shorter = new(10100, 180, 3, null);
        MeetingChoice simpler = new(10100, 180, 2, null);
        MeetingChoice late = new(10101, 170, 1, null);
        Assert.Equal(simpler, BestMeeting([fastest, shorter, simpler, late]));
        Assert.Equal(simpler, BestMeeting([late, simpler, shorter, fastest]));
        Assert.Equal(fastest, BestMeeting([late, fastest]));
    }

    [Theory]
    [InlineData(.7, -190, -64, 1.265108227015968, 347.6393247158083, 64300)]
    [InlineData(.7, -190, -64, 1.220487426888526, 347.5059144714721, 62700)]
    [InlineData(3.917, -242, 176, 4.727848487271299, 1.4583474299805843, 36500)]
    public void FasterContactMeetsWithinOnePercentAcrossFrameSizes(double speed, double x, double y,
        double targetSpeed, double course, long alternative)
    {
        var start = Chase();
        start = start with
        {
            Ship = start.Ship with { SpeedKmS = speed }, Target = new("t", x, y, targetSpeed, course),
            State = start.State with { PilotTargetMps = 5900 }
        };
        var predicted = ProjectGuidance(start with { DeltaMs = 600000 });
        Assert.Equal(FlightStatus.Completed, predicted.State.Status);
        Assert.InRange(predicted.UsedMs, 1, MeetingDeadline(alternative));
        var expected = Step(start with { DeltaMs = predicted.UsedMs });
        foreach (int interval in new[] { 16, 137, 250, 1000, 25000 })
        {
            var frame = start;
            while (frame.MotionTimeMs < predicted.UsedMs)
            {
                var paused = Step(frame with { DeltaMs = 0 });
                Assert.Equal(frame.Ship, paused.Ship);
                var step = Step(frame with { DeltaMs = Math.Min(interval, predicted.UsedMs - frame.MotionTimeMs) });
                Assert.True(step.UsedMs > 0);
                long elapsed = frame.MotionTimeMs + step.UsedMs;
                frame = frame with { State = step.State, Ship = step.Ship, MotionTimeMs = elapsed,
                    Target = MeetingPlan.TargetAt(start, elapsed) };
                if (step.State.Status == FlightStatus.Completed) break;
            }
            Assert.Equal(predicted.UsedMs, frame.MotionTimeMs);
            Assert.Equal(FlightStatus.Completed, frame.State.Status);
            Assert.True(VelocityPlan.Compatible(frame.Ship, frame.Target!));
            Assert.InRange(ArrivalPlan.Range(frame.Ship, frame.Target!.X, frame.Target.Y), 0, .1);
            Assert.InRange(ArrivalPlan.Range(frame.Ship, expected.Ship.X, expected.Ship.Y), 0, .0001);
        }
    }

    private static FlightFrame Chase() => new(
        new("meet", "p", "engine", new(FlightModes.Intercept, InterceptKind: "Match", PilotSpeed: true),
            "t", PilotTargetMps: 2000),
        new("p", 0, 0, 1, 0), new("t", 0, -400, .5, 0), .04, .04, 6, 4, 0, 0);

    [Fact]
    public void ReuseEntryUntilTheContactChanges()
    {
        var start = Chase();
        var part = Step(start with { DeltaMs = 7317 });
        var entry = Assert.IsType<ApproachRoute>(part.State.PassRoute);
        var target = MeetingPlan.TargetAt(start, 7317);
        var frame = start with { Ship = part.Ship, State = part.State, Target = target, MotionTimeMs = 7317, DeltaMs = 4000 };
        var same = Step(frame);
        Assert.Equal(entry with { ElapsedMs = 11317 }, same.State.PassRoute);
        var changed = Step(frame with { Target = target with { Direction = 90 } });
        Assert.NotEqual(same.State.PassRoute, changed.State.PassRoute);
        Assert.Equal("target_lost", Step(frame with { Target = null }).State.Reason);
    }

    [Fact]
    public void HeldAccelerationStillBelongsToThePilot()
    {
        var f = Chase();
        var step = Step(f with { Ship = f.Ship with { SpeedHoldAccelerationKmS2 = .04 }, DeltaMs = 30000 });
        Assert.Null(step.State.PassRoute);
        Assert.Equal(2.2, step.Ship.SpeedKmS, 7);
        Assert.Equal(.04, step.Ship.SpeedHoldAccelerationKmS2);
    }
}
