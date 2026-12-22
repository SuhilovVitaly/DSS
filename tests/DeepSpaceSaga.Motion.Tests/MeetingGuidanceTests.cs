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
