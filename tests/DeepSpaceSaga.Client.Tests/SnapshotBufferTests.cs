using System.Collections.Immutable;
using System.Diagnostics;
using DeepSpaceSaga.Client;
using DeepSpaceSaga.Contracts;

namespace DeepSpaceSaga.Client.Tests;

public class SnapshotBufferTests
{
    [Theory]
    [InlineData(1)]
    [InlineData(2)]
    [InlineData(5)]
    [InlineData(10)]
    [InlineData(20)]
    [InlineData(100)]
    public void DelayedPauseDoesNotAdvanceMotionAfterResume(int rate)
    {
        var speed = (SimulationSpeed)rate;
        long now = 0;
        var buffer = new SnapshotBuffer(() => now * Stopwatch.Frequency / 1000);
        void Publish(ulong seq, long ms, SimulationSpeed pace) =>
            buffer.Update(new(seq, ms * 300, pace, [], SimulationTimeMs: ms));
        Publish(1, 0, speed);
        now = 1040;
        buffer.CurrentSpeed = SimulationSpeed.Speed0;
        Publish(2, 250 * rate, SimulationSpeed.Speed0);
        Assert.Equal(0, buffer.EffectivePredictionDeltaMs);
        now += 1000;
        Publish(3, 250 * rate, SimulationSpeed.Speed0);
        buffer.CurrentSpeed = speed;
        Publish(4, 250 * rate, speed);
        now += 1000;
        Assert.Equal(250 * rate, buffer.EffectivePredictionDeltaMs);
        Publish(5, 500 * rate, speed);
        Assert.Equal(0, buffer.EffectivePredictionDeltaMs);
    }

    [Fact]
    public void SpeedAcknowledgedBeforeCommandReturnsDoesNotMaskNextAutoPause()
    {
        var buffer = new SnapshotBuffer(() => 0);
        buffer.Update(new(1, 0, SimulationSpeed.Speed0, []));
        buffer.Update(new(2, 0, SimulationSpeed.Speed4, []));
        buffer.CurrentSpeed = SimulationSpeed.Speed4;
        buffer.Update(new(3, 500, SimulationSpeed.Speed0, []));
        Assert.Equal(SimulationSpeed.Speed0, buffer.CurrentSpeed);
    }

    [Fact]
    public void ConfirmedSlowdownRebasesMotionAndPreservesVisualCorrection()
    {
        long now = 0;
        var buffer = new SnapshotBuffer(() => now * Stopwatch.Frequency / 1000);
        buffer.Update(new(1, 0, SimulationSpeed.Speed4, [], SimulationTimeMs: 0));
        now = 1040;
        buffer.CurrentSpeed = SimulationSpeed.Speed1;
        buffer.Update(new(2, 7500000, SimulationSpeed.Speed1, [], SimulationTimeMs: 25000));
        Assert.Equal(0, buffer.EffectivePredictionDeltaMs);
        Assert.Equal(1000, buffer.LatestPrediction!.TotalReconciliationBackwardMs);
        now += 1000;
        Assert.Equal(250, buffer.EffectivePredictionDeltaMs);
    }

    [Fact]
    public void Update_replaces_previous_snapshot()
    {
        var buffer = new SnapshotBuffer();
        var objects = ImmutableArray.Create(
            new ObjectMotionSnapshot("o1", 0, 0, SpeedKmS: 0, Direction: 0));

        var s1 = new AuthoritativeSnapshot(1, 1000, SimulationSpeed.Speed1, objects);
        buffer.Update(s1);
        Assert.Same(s1, buffer.Latest?.Snapshot);

        var s2 = new AuthoritativeSnapshot(2, 2000, SimulationSpeed.Speed1, objects);
        buffer.Update(s2);
        Assert.Same(s2, buffer.Latest?.Snapshot);
    }

    [Fact]
    public void Latest_returns_null_when_empty()
    {
        var buffer = new SnapshotBuffer();
        Assert.Null(buffer.Latest);
    }

    [Fact]
    public void BufferedSnapshot_has_prediction_delta()
    {
        var buffer = new SnapshotBuffer();
        var objects = ImmutableArray.Create(
            new ObjectMotionSnapshot("o1", 0, 0, SpeedKmS: 0, Direction: 0));

        buffer.Update(new AuthoritativeSnapshot(1, 1000, SimulationSpeed.Speed1, objects));

        var latest = buffer.Latest;
        Assert.NotNull(latest);
        Assert.True(latest.PredictionDeltaMs >= 0);
    }

    [Fact]
    public void ReconciliationForwardJumpMs_is_zero_when_snapshot_matches_prediction()
    {
        var buffer = new SnapshotBuffer();
        var objects = ImmutableArray<ObjectMotionSnapshot>.Empty;

        buffer.Update(new AuthoritativeSnapshot(1, 0, SimulationSpeed.Speed1, objects));
        buffer.Update(new AuthoritativeSnapshot(2, 0, SimulationSpeed.Speed1, objects));

        Assert.Equal(0, buffer.LatestPrediction!.ReconciliationForwardJumpMs);
    }

    [Fact]
    public void ReconciliationForwardJumpMs_reports_gap_when_snapshot_lands_ahead_of_prediction()
    {
        var buffer = new SnapshotBuffer();
        var objects = ImmutableArray<ObjectMotionSnapshot>.Empty;

        // No real time passes between updates, so the client predicted 0 extra ms —
        // a snapshot reporting 500 ms of extra game time is a pure forward jump.
        buffer.Update(new AuthoritativeSnapshot(1, 0, SimulationSpeed.Speed1, objects));
        buffer.Update(new AuthoritativeSnapshot(2, 500, SimulationSpeed.Speed1, objects));

        Assert.Equal(500, buffer.LatestPrediction!.ReconciliationForwardJumpMs);
    }

    [Fact]
    public void ReconciliationForwardJumpMs_is_zero_when_snapshot_rewinds_instead()
    {
        var clock = new FakeClock();
        var buffer = new SnapshotBuffer(() => clock.Timestamp);
        var objects = ImmutableArray<ObjectMotionSnapshot>.Empty;

        buffer.Update(new AuthoritativeSnapshot(1, 0, SimulationSpeed.Speed4, objects));
        clock.AdvanceMs(900); // client predicts far ahead (90_000 ms at Speed4)

        // A stale/rewinding snapshot must be clamped (existing behavior), not reported
        // as a forward jump.
        buffer.Update(new AuthoritativeSnapshot(2, 1_000, SimulationSpeed.Speed4, objects));

        Assert.Equal(0, buffer.LatestPrediction!.ReconciliationForwardJumpMs);
    }

    [Fact]
    public void Calendar_minutes_do_not_become_motion_prediction_or_reconciliation_jumps()
    {
        var clock = new FakeClock();
        var buffer = new SnapshotBuffer(() => clock.Timestamp);
        buffer.Update(new AuthoritativeSnapshot(1, 300_000, SimulationSpeed.Speed1, [], SimulationTimeMs: 1000));
        clock.AdvanceMs(4000);
        Assert.Equal(1000, buffer.EffectivePredictionDeltaMs);
        buffer.Update(new AuthoritativeSnapshot(2, 600_000, SimulationSpeed.Speed1, [], SimulationTimeMs: 2000));
        Assert.Equal(0, buffer.LatestPrediction!.ReconciliationForwardJumpMs);
        Assert.Equal(0, buffer.EffectivePredictionDeltaMs);
        clock.AdvanceMs(2000);
        Assert.Equal(500, buffer.EffectivePredictionDeltaMs);
        buffer.CurrentSpeed = SimulationSpeed.Speed0;
        clock.AdvanceMs(10_000);
        Assert.Equal(500, buffer.EffectivePredictionDeltaMs);
    }
    [Theory]
    [InlineData(SimulationSpeed.Speed1, 250)]
    [InlineData(SimulationSpeed.Speed2, 1250)]
    [InlineData(SimulationSpeed.Speed3, 5000)]
    [InlineData(SimulationSpeed.Speed4, 25000)]
    public void Prediction_uses_the_slower_base_pace(SimulationSpeed speed, long expected)
    {
        var clock = new FakeClock();
        var buffer = new SnapshotBuffer(() => clock.Timestamp);
        buffer.Update(new(1, 0, speed, []));
        clock.AdvanceMs(1000);
        Assert.Equal(expected, buffer.EffectivePredictionDeltaMs);
    }

    private sealed class FakeClock
    {
        public long Timestamp { get; private set; }
        public void AdvanceMs(long milliseconds) => Timestamp += (long)(milliseconds * Stopwatch.Frequency / 1000.0);
    }
}
