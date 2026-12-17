using DeepSpaceSaga.Contracts;
using DeepSpaceSaga.Engine.Scenario;

namespace DeepSpaceSaga.Engine;

public sealed partial class SimulationEngine
{
    private SimulationClockState? _auroraStop;
    private void AdvanceWorldTo(long calendar, long motion, int quarters = 0, SimulationSpeed pace = SimulationSpeed.Speed0)
    {
        _arrivalStop = null;
        _stepPace = pace;
        _auroraStop = null;
        if (_demoCampaign.AuroraMotionMs is not long moved || _scenarioContext is not { } context)
        {
            AdvanceWorldCore(calendar, motion);
            return;
        }
        const long threshold = 2500;
        if (moved == threshold)
        {
            _auroraStop = _clock.Capture() with { Speed = SimulationSpeed.Speed0 };
            return;
        }
        long from = _processedSimulationTimeMs, startCalendar = _processedWorldTimeMs;
        while (_processedSimulationTimeMs < motion)
        {
            long at = _processedSimulationTimeMs;
            var ship = _objects.Single(o => o.InitialMotion.ObjectId == PlayerShipObjectId);
            var pose = PredictMotion(ship, at - ship.StartGameTimeMs);
            bool moving = !ship.IsDocked && (pose.SpeedKmS > 0 || pose.SpeedHoldAccelerationKmS2 > 0);
            long end = moving ? Math.Min(motion, at + threshold - moved) : motion;
            foreach (var module in ship.Modules)
                if (module.ActiveCycle is { } cycle && cycle.StartedGameTimeMs + cycle.DurationMs > at)
                    end = Math.Min(end, cycle.StartedGameTimeMs + cycle.DurationMs);
            if (moving && pose.SpeedHoldAccelerationKmS2 is double brake && brake < 0 && pose.SpeedKmS > 0)
                end = Math.Min(end, at + Math.Max(1, (long)Math.Ceiling(-1000 * pose.SpeedKmS / brake - 1e-9)));
            long next = end == motion ? calendar : startCalendar + (long)((decimal)(end - from) * (calendar - startCalendar) / (motion - from));
            // At a physical boundary subtract the overshoot, including quarters discarded by the stop.
            if ((end < motion || moving && moved + end - at == threshold) &&
            Math.Abs((decimal)calendar - startCalendar - (motion - from) * 300m) <= 225)
                next = calendar - (motion - end) * 300 - quarters * 75;
            AdvanceWorldCore(next, end);
            if (_arrivalStop != null)
            {
                if (moving) _demoCampaign = _demoCampaign with { AuroraMotionMs = moved + _processedSimulationTimeMs - at };
                return;
            }
            if (_processedSimulationTimeMs != end) return;
            if (moving) moved += end - at;
            _demoCampaign = _demoCampaign with { AuroraMotionMs = moved };
            if (moved == threshold)
            {
                _clock.Reset(next, SimulationSpeed.Speed0, end);
                _auroraStop = _clock.Capture();
                if (DispatchStory("motion/" + context.CampaignRunId, "motionReached", context.Revision) != "applied")
                    throw new ScenarioException("The Aurora motion boundary has no transition.");
                return;
            }
        }
        if (motion == from) AdvanceWorldCore(calendar, motion);
    }
}
