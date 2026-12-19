using DeepSpaceSaga.Contracts;

namespace DeepSpaceSaga.Motion;

/// <summary>One changing-speed meeting projection. Only verified samples leave a batch.</summary>
public sealed class MeetingForecast(FlightFrame origin)
{
    public const int BatchSize = 16;
    private const int MaxWorkers = 4;
    // Share the ceiling even while a cancelled forecast is winding down.
    private static readonly TaskScheduler Scheduler =
        new ConcurrentExclusiveSchedulerPair(TaskScheduler.Default, MaxWorkers).ConcurrentScheduler;
    private bool _preferAligned;

    internal readonly record struct Plan(FlightFrame Frame, CoastIntercept.Path Path,
        InterceptCourse? Course, MeetingPlan.Solution Solution);

    internal sealed class Batch(bool preferAligned)
    {
        internal bool PreferAligned => preferAligned;
        internal List<Func<bool>> Checks { get; } = [];
        internal Plan? Previous { get; set; }

        // GuidanceSampling.Resume replays the unfinished 50 ms interval with
        // a different DeltaMs. Only the new course solve is duration-independent.
        // Its original check is still part of the same ordered batch.
        internal bool TryReuse(FlightFrame f, out Plan plan)
        {
            plan = Previous.GetValueOrDefault();
            if (!Previous.HasValue || f.Target is not { SpeedKmS: > 0 } target ||
                !LinearMotionPredictor.IsLinear(target) || f.State.Request.RadiusSource == "Objective")
                return false;
            var p = plan.Frame;
            return p.MotionTimeMs == f.MotionTimeMs && p.Ship == f.Ship && p.Target == target &&
                p.State.Request == f.State.Request && p.State.TargetId == f.State.TargetId &&
                p.State.TurnLock == f.State.TurnLock && p.State.HorizonMs == f.State.HorizonMs &&
                p.State.SpeedLimitKmS == f.State.SpeedLimitKmS && p.TurnDegS == f.TurnDegS &&
                p.AccelerationKmS2 == f.AccelerationKmS2 && p.BrakeKmS2 == f.BrakeKmS2 &&
                p.MaxSpeedKmS == f.MaxSpeedKmS;
        }

        internal int FirstMismatch(CancellationToken token)
        {
            if (Checks.Count == 0) return -1;
            var options = new ParallelOptions
            {
                CancellationToken = token, MaxDegreeOfParallelism = MaxWorkers, TaskScheduler = Scheduler
            };
            var result = Parallel.For(0, Checks.Count, options, (i, loop) =>
            {
                if (Checks[i]() != PreferAligned) loop.Break();
            });
            return (int)(result.LowestBreakIteration ?? -1);
        }
    }

    /// <summary>Project up to count equal samples from frame, relative to the original target observation.</summary>
    public IReadOnlyList<FlightStep> ProjectBatch(FlightFrame frame, int count, CancellationToken token)
    {
        if (count is < 1 or > BatchSize) throw new ArgumentOutOfRangeException(nameof(count));
        if (!PilotNavigation.IsDynamicMeeting(frame.State.Request) || frame.DeltaMs <= 0)
            throw new ArgumentException("Expected a meeting with a positive sample interval.", nameof(frame));

        var batch = new Batch(_preferAligned);
        var samples = new List<FlightStep>(count);
        var inputs = new (FlightFrame Frame, int End)[count];
        for (int i = 0; i < count; i++)
        {
            token.ThrowIfCancellationRequested();
            var step = PilotNavigation.Step(frame, batch);
            inputs[i] = (frame, batch.Checks.Count);
            samples.Add(step);
            if (i + 1 == count || step.State.PilotTargetMps == null || step.State.Status != FlightStatus.Running ||
                step.State.Request.Mode == FlightModes.SetSpeed) break;
            long next = frame.MotionTimeMs + frame.DeltaMs;
            frame = frame with
            {
                State = step.State, Ship = step.Ship, MotionTimeMs = next,
                Target = origin.Target == null ? null : MeetingPlan.TargetAt(origin, next - origin.MotionTimeMs)
            };
        }

        int mismatch = batch.FirstMismatch(token);
        token.ThrowIfCancellationRequested();
        if (mismatch < 0) return samples;

        // Every subsequent pose depends on the first bad choice. Replay the
        // whole affected sample, including any resumed slice, on the normal path.
        int failed = Array.FindIndex(inputs, input => input.End > mismatch);
        samples.RemoveRange(failed, samples.Count - failed);
        samples.Add(PilotNavigation.Step(inputs[failed].Frame));
        _preferAligned = !_preferAligned;
        return samples;
    }
}
