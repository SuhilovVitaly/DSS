using DeepSpaceSaga.Contracts;

namespace DeepSpaceSaga.Motion;

/// <summary>One changing-speed meeting projection. Only verified samples leave a batch.</summary>
public sealed class MeetingForecast(FlightFrame origin)
{
    public const int BatchSize = 16;
    private const int MaxWorkers = 4;
    // One producer builds poses while at most three workers verify them.
    // Share both limits across forecasts, including cancelled jobs winding down.
    private static readonly SemaphoreSlim Producer = new(1, 1);
    private static readonly TaskScheduler Scheduler =
        new ConcurrentExclusiveSchedulerPair(TaskScheduler.Default, MaxWorkers - 1).ConcurrentScheduler;
    private bool _preferAligned;

    internal readonly record struct Plan(FlightFrame Frame, CoastIntercept.Path Path,
        InterceptCourse? Course, MeetingPlan.Solution Solution);

    internal sealed class Batch(bool preferAligned, CancellationToken cancellation = default)
    {
        internal bool PreferAligned => preferAligned;
        private readonly List<Task> _checks = [];
        private readonly List<Action> _pending = [];
        private int _firstMismatch = int.MaxValue;
        internal int Count => _checks.Count;
        internal bool Failed => Volatile.Read(ref _firstMismatch) != int.MaxValue;

        internal void Submit(Func<bool> chooseAligned)
        {
            int index = Count;
            int claimed = 0;
            void Check()
            {
                if (Interlocked.Exchange(ref claimed, 1) != 0) return;
                if (cancellation.IsCancellationRequested || index >= Volatile.Read(ref _firstMismatch)) return;
                if (chooseAligned() == PreferAligned) return;

                // Completion order is irrelevant. Earlier choices must still run.
                int first = Volatile.Read(ref _firstMismatch);
                while (index < first)
                {
                    int observed = Interlocked.CompareExchange(ref _firstMismatch, index, first);
                    if (observed == first) break;
                    first = observed;
                }
            }

            Action check = Check;
            _pending.Add(check);
            _checks.Add(Task.Factory.StartNew(check, CancellationToken.None,
                TaskCreationOptions.DenyChildAttach, Scheduler));
        }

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

        internal int? FirstMismatch(CancellationToken token)
        {
            // The producer still holds its slot. Claim pending work in time order
            // while the three scheduler slots finish their own checks.
            if (Count != 0)
            {
                try
                {
                    foreach (var check in _pending) check();
                }
                finally
                {
                    Task.WhenAll(_checks).GetAwaiter().GetResult();
                }
            }
            if (token.IsCancellationRequested) return null;
            return Failed ? _firstMismatch : -1;
        }
    }

    /// <summary>Project up to count equal samples from frame, relative to the original target observation.</summary>
    public IReadOnlyList<FlightStep> ProjectBatch(FlightFrame frame, int count, CancellationToken token) =>
        ProjectBatchOrNull(frame, count, token) ?? throw new OperationCanceledException(token);

    /// <summary>Return null when a new observation supersedes the batch, including while waiting for a producer.</summary>
    public IReadOnlyList<FlightStep>? ProjectBatchOrNull(FlightFrame frame, int count, CancellationToken token)
    {
        if (count is < 1 or > BatchSize) throw new ArgumentOutOfRangeException(nameof(count));
        if (!PilotNavigation.IsDynamicMeeting(frame.State.Request) || frame.DeltaMs <= 0)
            throw new ArgumentException("Expected a meeting with a positive sample interval.", nameof(frame));

        // A cancelled preview must leave the queue without throwing from Wait(token).
        if (token.IsCancellationRequested) return null;
        while (!Producer.Wait(10))
            if (token.IsCancellationRequested) return null;
        try
        {
            return Build(frame, count, token);
        }
        finally
        {
            Producer.Release();
        }
    }

    private IReadOnlyList<FlightStep>? Build(FlightFrame frame, int count, CancellationToken token)
    {
        var batch = new Batch(_preferAligned, token);
        var samples = new List<FlightStep>(count);
        var inputs = new (FlightFrame Frame, int End)[count];
        for (int i = 0; i < count; i++)
        {
            if (token.IsCancellationRequested) break;
            var step = PilotNavigation.Step(frame, batch);
            inputs[i] = (frame, batch.Count);
            samples.Add(step);
            if (batch.Failed || i + 1 == count || step.State.PilotTargetMps == null || step.State.Status != FlightStatus.Running ||
                step.State.Request.Mode == FlightModes.SetSpeed) break;
            long next = frame.MotionTimeMs + frame.DeltaMs;
            frame = frame with
            {
                State = step.State, Ship = step.Ship, MotionTimeMs = next,
                Target = origin.Target == null ? null : MeetingPlan.TargetAt(origin, next - origin.MotionTimeMs)
            };
        }

        if (batch.FirstMismatch(token) is not int mismatch) return null;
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
