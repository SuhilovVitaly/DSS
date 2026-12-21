using DeepSpaceSaga.Contracts;
using DeepSpaceSaga.Motion;

namespace DeepSpaceSaga.Client.UI.Screens.GameSession;

public sealed partial class GameSessionScreen
{
    // Reconciliation also samples the previous world. Keep its cursor separate
    // so it cannot displace the one used for this frame's ship, line and ETA.
    private readonly FlightPrediction _prediction = new();
    private readonly FlightPrediction _previousPrediction = new();

    internal sealed class FlightPrediction
    {
        private AuthoritativeSnapshot? _world;
        private ObjectMotionSnapshot? _origin;
        private FlightFrame? _frame;
        private FlightStep? _sample;
        private long _elapsed;
        internal int Calculations { get; private set; }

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

            var next = _frame with { DeltaMs = elapsed };
            // Throttled intercepts preserve partial 50 ms steering slices. Play
            // just the new interval instead of the entire burn on each paint.
            if (_sample is { State.Status: FlightStatus.Running } last && elapsed > _elapsed &&
                last.State.Request == _frame.State.Request && PilotNavigation.UsesInterceptCourse(last.State.Request) &&
                last.State.Phase != "Matching" && (last.State.PilotTargetMps != null || last.Ship.SpeedHoldAccelerationKmS2 != null))
            {
                next = next with
                {
                    Ship = last.Ship, State = last.State,
                    Target = _frame.Target == null ? null : MeetingPlan.TargetAt(_frame, _elapsed),
                    MotionTimeMs = _frame.MotionTimeMs + _elapsed, DeltaMs = elapsed - _elapsed
                };
            }
            _elapsed = elapsed;
            Calculations++;
            return _sample = FlightMotion.Step(next, render: true);
        }
    }
}
