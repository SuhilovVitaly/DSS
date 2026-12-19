using DeepSpaceSaga.Contracts;

namespace DeepSpaceSaga.Motion.Tests;

public sealed class MeetingForecastTests
{
    private static FlightFrame Snapshot() => new(
        new("order", "p", "engine", new(FlightModes.Intercept, InterceptKind: "Match", PilotSpeed: true),
            "t", PilotTargetMps: 3500),
        new("p", 27467432.970672578, -16308995.509497104, 6, 305.0399999999879),
        new("t", 27467952.82282756, -16308947.997574696, 2.628846115578886, 98.58379171347929),
        .04, .04, 6, 4, 13740, 250);

    [Theory]
    [InlineData(13740)]
    [InlineData(13750)]
    public void Snapshot50AsteroidTenReplaysTheFirstDisagreementBeforeContinuing(long start)
    {
        var origin = Snapshot() with { MotionTimeMs = start };
        var projection = new MeetingForecast(origin);
        var frame = origin;
        bool corrected = false;
        while (frame.MotionTimeMs - start < 62500)
        {
            int count = (int)Math.Min(16, (62500 - frame.MotionTimeMs + start) / 250);
            var steps = projection.ProjectBatch(frame, count, default);
            Assert.InRange(steps.Count, 1, count);
            corrected |= steps.Count < count;
            foreach (var actual in steps)
            {
                var expected = PilotNavigation.Step(frame);
                Assert.Equal(expected, actual);
                long next = frame.MotionTimeMs + 250;
                frame = frame with
                {
                    Ship = expected.Ship, State = expected.State, MotionTimeMs = next,
                    Target = MeetingPlan.TargetAt(origin, next - start)
                };
            }
        }
        Assert.True(corrected);
    }

    [Fact]
    public void OnlyAnIdenticalSolveCanReuseThePartialSample()
    {
        var f = Snapshot();
        var batch = new MeetingForecast.Batch(false);
        PilotNavigation.Step(f, batch);
        batch.FirstMismatch(default);
        var plan = Assert.IsType<MeetingForecast.Plan>(batch.Previous);
        var same = plan.Frame with { DeltaMs = 50 };
        Assert.True(batch.TryReuse(same, out var reused));
        Assert.Equal(plan, reused);
        foreach (var changed in new[]
        {
            same with { MotionTimeMs = same.MotionTimeMs + 1 },
            same with { Ship = same.Ship with { X = Math.BitIncrement(same.Ship.X) } },
            same with { Target = same.Target! with { Direction = 0 } },
            same with { BrakeKmS2 = .03 },
            same with { TurnDegS = 3 },
            same with { State = same.State with { SpeedLimitKmS = 3 } },
            same with { State = same.State with { HorizonMs = 1 } },
            same with { State = same.State with { TurnLock = new(-1, null, 5000) } },
            same with { State = same.State with { Request = same.State.Request with { DistanceKm = 2 } } }
        })
            Assert.False(batch.TryReuse(changed, out _));
    }

    [Fact]
    public void ParallelValidationHonorsEarliestMismatchAndFourWorkerCeiling()
    {
        int active = 0, peak = 0;
        var batch = new MeetingForecast.Batch(true);
        for (int i = 0; i < 80; i++)
        {
            int index = i;
            batch.Submit(() =>
            {
                int workers = Interlocked.Increment(ref active);
                lock (batch) peak = Math.Max(peak, workers);
                Thread.SpinWait(2000);
                Interlocked.Decrement(ref active);
                return index != 7 && index != 45;
            });
        }
        Assert.Equal(7, batch.FirstMismatch(default));
        Assert.InRange(peak, 1, 3);
        Assert.Equal(0, active);
    }

    [Fact]
    public void DecisionsRunBeforeBatchEndsAndEarliestMismatchWinsEvenIfItFinishesLast()
    {
        using var started = new ManualResetEventSlim();
        using var release = new ManualResetEventSlim();
        var batch = new MeetingForecast.Batch(true);
        batch.Submit(() =>
        {
            started.Set();
            Assert.True(release.Wait(TimeSpan.FromSeconds(10)));
            return false;
        });
        try
        {
            Assert.True(started.Wait(TimeSpan.FromSeconds(5)));
            batch.Submit(() => false);
            Assert.True(SpinWait.SpinUntil(() => batch.Failed, TimeSpan.FromSeconds(5)));
        }
        finally
        {
            release.Set();
        }
        Assert.Equal(0, batch.FirstMismatch(default));
    }

    [Fact]
    public void CancellationDuringValidationCannotReturnAnUnconfirmedBatch()
    {
        using var cancel = new CancellationTokenSource();
        var batch = new MeetingForecast.Batch(false);
        batch.Submit(() => { cancel.Cancel(); return false; });
        Assert.ThrowsAny<OperationCanceledException>(() => batch.FirstMismatch(cancel.Token));
        var f = Snapshot();
        Assert.ThrowsAny<OperationCanceledException>(() => new MeetingForecast(f).ProjectBatch(f, 16, cancel.Token));
    }
}
