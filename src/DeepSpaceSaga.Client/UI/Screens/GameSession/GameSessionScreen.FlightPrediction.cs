using DeepSpaceSaga.Contracts;
using DeepSpaceSaga.Motion;

namespace DeepSpaceSaga.Client.UI.Screens.GameSession;

public sealed partial class GameSessionScreen
{
    // Reconciliation also samples the previous world. Keep its cursor separate
    // so it cannot displace the one used for this frame's ship, line and ETA.
    private FlightPrediction _prediction = new();
    private FlightPrediction _previousPrediction = new();

    internal sealed class FlightPrediction
    {
        private AuthoritativeSnapshot? _world;
        private ObjectMotionSnapshot? _origin;
        private FlightFrame? _frame;
        private FlightStep? _sample;
        private long _elapsed;
        internal int Calculations { get; private set; }
        internal long IntegratedMs { get; private set; }

        private static bool CanAdvance(FlightRequest request) => PilotNavigation.UsesInterceptCourse(request) ||
            PilotNavigation.IsApproachTo(request) || ManeuverThrottleForecast.Tracking(request) ||
            request is { Mode: FlightModes.AutoDock, PilotSpeed: true } ||
            request.Mode is FlightModes.MatchVelocity or FlightModes.SetSpeed ||
            request is { Mode: FlightModes.Intercept, InterceptKind: "Match" } ||
            request.Mode == FlightModes.AlignTo && request.HeadingDeg != null ||
            request.Mode == FlightModes.Route && (request.FinalMode is FlightFinal.Stop or FlightFinal.Pass ||
                request.FinalMode == FlightFinal.Near && !request.Points.IsDefaultOrEmpty && request.Points[^1].IsObject);

        internal FlightStep? At(AuthoritativeSnapshot world, ObjectMotionSnapshot ship, long elapsed)
        {
            if (ship.ObjectId != world.PlayerShipObjectId || world.Flight == null) return null;
            if (!ReferenceEquals(world, _world) || !ReferenceEquals(ship, _origin))
            {
                _world = world;
                _origin = ship;
                _frame = PlayerFrame(world, ship);
                _sample = null;
            }
            if (_frame == null) return null;
            if (_sample != null && _elapsed == elapsed) return _sample;

            if (_sample is { State.Status: FlightStatus.Completed } finished && elapsed > _elapsed)
            {
                long drift = elapsed - _elapsed;
                _elapsed = elapsed;
                IntegratedMs += drift;
                Calculations++;
                return _sample = finished with
                {
                    Ship = HoldMotion.Sample(finished.Ship, drift),
                    DistanceKm = finished.DistanceKm + drift * finished.Ship.SpeedKmS / 1000
                };
            }

            var next = _frame with { DeltaMs = elapsed };
            // The 50 ms burn and 100 ms matching controllers both preserve
            // partial samples. Reaching the preset must not restart the burn.
            if (_sample is { State.Status: FlightStatus.Running } last && elapsed > _elapsed &&
                last.State.Request == _frame.State.Request && CanAdvance(last.State.Request))
            {
                next = next with
                {
                    Ship = last.Ship, State = last.State,
                    Target = _frame.Target == null ? null : MeetingPlan.TargetAt(_frame, _elapsed),
                    MotionTimeMs = _frame.MotionTimeMs + _elapsed, DeltaMs = elapsed - _elapsed
                };
            }
            _elapsed = elapsed;
            IntegratedMs += next.DeltaMs;
            Calculations++;
            var step = FlightMotion.Step(next, render: true);
            if (step != null && _sample != null && next.DeltaMs != elapsed)
                step = step with { DistanceKm = _sample.DistanceKm + step.DistanceKm, UsedMs = _sample.UsedMs + step.UsedMs };
            return _sample = step;
        }
    }
}
