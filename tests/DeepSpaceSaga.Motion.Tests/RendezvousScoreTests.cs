using DeepSpaceSaga.Contracts;

namespace DeepSpaceSaga.Motion.Tests;

public sealed class RendezvousScoreTests
{
    private static FlightFrame Frame() => new(
        new("order", "p", "engine", new(FlightModes.Intercept, InterceptKind: "Match", PilotSpeed: true), "t"),
        new("p", 0, 0, 3, 0), new("t", 0, -500, 1, 0), .04, .04, 6, 4, 13740, 600000);

    private static long? Reference(FlightFrame frame)
    {
        var step = RendezvousPlan.Step(frame);
        return step.State.Status == FlightStatus.Completed ? step.UsedMs : null;
    }

    [Fact]
    public void DeadlineIncludesAContactOnTheBoundaryButNotOneMillisecondEarlier()
    {
        var frame = Frame();
        long finish = Assert.IsType<long>(Reference(frame));
        Assert.True(finish > 0);
        Assert.Equal(finish, RendezvousScore.CompletionMs(frame with { DeltaMs = finish }));
        Assert.Null(RendezvousScore.CompletionMs(frame with { DeltaMs = finish - 1 }));
        Assert.Equal(finish, RendezvousScore.CompletionMs(frame with { DeltaMs = finish + 1 }));
    }

    [Theory]
    [InlineData(0, 1, 0, 0)]
    [InlineData(1, 1, 359.9999999, 0)]
    [InlineData(0, 1.0000009, 0, 0)]
    [InlineData(0, 1.0000011, 0, 60)]
    [InlineData(0, 1, 0.0000011, 60)]
    public void MatchingToleranceIncludesHeadingWrapAndPartialFirstTick(double y, double speed, double course, long expected)
    {
        var frame = Frame() with { Ship = new("p", 0, y, speed, course), Target = new("t", 0, 0, 1, 0), DeltaMs = 60 };
        Assert.Equal(expected, Reference(frame));
        Assert.Equal(expected, RendezvousScore.CompletionMs(frame));
        Assert.Equal(Reference(frame with { DeltaMs = 59 }), RendezvousScore.CompletionMs(frame with { DeltaMs = 59 }));
    }

    [Fact]
    public void CandidateScoresMatchFullSimulationIncludingUnequalThrustAndMovingDeadlines()
    {
        var random = new Random(17350);
        var origin = Frame();
        int completed = 0;
        for (int i = 0; i < 128; i++)
        {
            double x = i % 2 == 0 ? 27467432.97 : 0;
            double y = i % 2 == 0 ? -16308995.51 : 0;
            var state = origin.State with
            {
                Request = origin.State.Request with { DistanceKm = i % 3 == 0 ? 10 : 0 },
                SpeedLimitKmS = i % 7 == 0 ? 3 : 6
            };
            var f = origin with
            {
                State = state, MotionTimeMs = random.Next(10000),
                Ship = new("p", x, y, random.NextDouble() * 6, random.NextDouble() * 360),
                Target = new("t", x + random.Next(-1200, 1201), y + random.Next(-1200, 1201),
                    .01 + random.NextDouble() * 5, random.NextDouble() * 360),
                TurnDegS = random.Next(1, 13), BrakeKmS2 = random.Next(2, 18) / 100d
            };
            var reference = Reference(f);
            Assert.Equal(reference, RendezvousScore.CompletionMs(f));
            if (reference is not long ms) continue;
            completed++;
            Assert.Equal(ms, RendezvousScore.CompletionMs(f with { DeltaMs = ms }));
            Assert.Null(RendezvousScore.CompletionMs(f with { DeltaMs = ms - 1 }));
        }
        Assert.True(completed > 50);
    }

    [Fact]
    public void SpecialTargetsRetainTheFullController()
    {
        var frame = Frame();
        foreach (var f in new[]
        {
            frame with { Target = frame.Target! with { SpeedKmS = 0 } },
            frame with { Target = frame.Target! with { TurnHoldRateDegPerSec = .3 }, DeltaMs = 5000 },
            frame with { State = frame.State with { Request = frame.State.Request with { RadiusSource = "Objective", DistanceKm = 1 } } }
        })
            Assert.Equal(Reference(f), RendezvousScore.CompletionMs(f));
    }

    [Fact]
    public void ScoringLongLinearApproachDoesNotAllocateSnapshotsPerTick()
    {
        var f = Frame();
        var expected = RendezvousScore.CompletionMs(f);
        long before = GC.GetAllocatedBytesForCurrentThread();
        var actual = RendezvousScore.CompletionMs(f);
        long allocated = GC.GetAllocatedBytesForCurrentThread() - before;
        Assert.NotNull(expected);
        Assert.Equal(expected, actual);
        Assert.InRange(allocated, 0, 1024);
    }
}
