using DeepSpaceSaga.Contracts;
using DeepSpaceSaga.Motion;

namespace DeepSpaceSaga.Engine;

public sealed partial class SimulationEngine
{
    private static FlightStep StepSpeed(FlightFrame frame)
    {
        var plan = SpeedPlan.Create(frame.Ship.SpeedKmS, frame.State.Request.SpeedMps!.Value,
            frame.MaxSpeedKmS, frame.AccelerationKmS2, frame.BrakeKmS2);
        var (pose, distance) = RuntimeMotion.AtSpeed(frame, plan);
        bool reached = frame.DeltaMs >= plan.DurationMs;
        var state = frame.State with
        {
            Status = reached ? FlightStatus.Completed : FlightStatus.Running,
            Axes = reached ? FlightAxes.None : FlightAxes.Speed,
            Phase = reached ? "Completed" : plan.Acceleration > 0 ? "Accelerate" : "Brake",
            RemainingMs = Math.Max(0, (long)Math.Ceiling(plan.DurationMs) - frame.DeltaMs)
        };
        return new(pose, state, distance, frame.DeltaMs);
    }
}
