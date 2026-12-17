using DeepSpaceSaga.Contracts;

namespace DeepSpaceSaga.Motion;

public static class FlightMotion
{
    public static FlightStep? Step(FlightFrame frame, bool render = false)
    {
        var order = frame.State;
        if (order.Request.PilotSpeed) return PilotNavigation.Step(frame);
        return order.Request.Mode switch
        {
            FlightModes.MatchVelocity => VelocityPlan.Step(frame with { MaxSpeedKmS = order.SpeedLimitKmS ?? frame.MaxSpeedKmS }),
            FlightModes.Escape => EscapePlan.Step(frame),
            FlightModes.AutoDock => DockPlan.Step(frame),
            FlightModes.OrbitObject => OrbitPlan.Step(frame),
            FlightModes.Follow => FormationPlan.Step(frame),
            FlightModes.KeepDistance => RangePlan.Step(frame),
            FlightModes.Intercept when order.Request.InterceptKind == "Match" => RendezvousPlan.Step(frame),
            FlightModes.Intercept => render ? MeetingPlan.Predict(frame) : MeetingPlan.Step(frame),
            FlightModes.AlignTo => BearingPlan.Step(frame),
            FlightModes.Route => RoutePlan.Step(frame),
            FlightModes.SetSpeed => StepSpeed(frame),
            _ => null
        };
    }

    private static FlightStep StepSpeed(FlightFrame frame)
    {
        var plan = SpeedPlan.Create(frame.Ship.SpeedKmS, frame.State.Request.SpeedMps!.Value,
            frame.MaxSpeedKmS, frame.AccelerationKmS2, frame.BrakeKmS2);
        var (pose, distance) = plan.Sample(frame.Ship, frame.DeltaMs);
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
