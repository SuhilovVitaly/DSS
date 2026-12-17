using DeepSpaceSaga.Contracts;
using DeepSpaceSaga.Engine.Scenario;

namespace DeepSpaceSaga.Engine;

public sealed partial class SimulationEngine
{
    // These signals live only inside one world step. The active dialogue, engine
    // cycle and scenario context carry the state across snapshots and saves.
    private bool _incomingPortCall, _dockBoundary;
    private PlayerCommand? _automaticRequest;

    private bool FinishDockStep()
    {
        if (_auroraStop is not { } stop) return false;
        _processedWorldTimeMs = stop.GameTimeMs;
        _processedSimulationTimeMs = stop.MotionTimeMs;
        SynchronizeOrbitalBindings(_objects, stop.MotionTimeMs);
        UpdateVoyageForMotion(stop.MotionTimeMs);
        _clock.Reset(stop.GameTimeMs, SimulationSpeed.Speed0, stop.MotionTimeMs);
        if (_incomingPortCall)
        {
            _incomingPortCall = false;
            var port = _objects.Single(o => o.InitialMotion.ObjectId == AuroraRoute.StationId);
            string officer = port.StationCrew.Single(c => c.Role == StationCrewRoles.DockOperator).Id;
            if (StartDialogue("arrival", AuroraRoute.StationId, officer, "aurora/arrival", stop.MotionTimeMs) is { } error)
                throw new ScenarioException(error);
        }
        if (_flight is { Status: FlightStatus.Running, Phase: "PortReady" }) RequestPermit(stop.MotionTimeMs);
        if (_automaticRequest is { } request)
        {
            _automaticRequest = null;
            var result = TryStartNavigationCommand(request, stop.MotionTimeMs);
            if (result.Disposition != CommandStartDisposition.Started)
                RecordCommandResult(request, CommandResultStatus.Rejected, stop.MotionTimeMs, result.ReasonCode);
        }
        return true;
    }

    private bool CheckDockStep(long time, ActiveCycleData? previous)
    {
        bool entered = _dockBoundary;
        _dockBoundary = false;
        if (_scenarioContext is not { ArrivalReached: true } context) return false;
        // Zero-duration sync commands complete on the first positive motion update.
        // Repainting or saving a paused frame must not consume them.
        bool finished = previous != null && time - previous.StartedGameTimeMs >= Math.Max(1, previous.DurationMs);
        if (!context.FirstDocked)
            return entered || finished && previous!.TargetObjectId == AuroraRoute.StationId && IsMatchEngineCommand(previous.CommandType);
        if (!context.AutoDock) return false;
        if (RescueDry(ChapterShip) || previous == null)
        {
            _scenarioContext = context with { AutoDock = false };
            return true;
        }
        if (!entered && (!finished || previous.CommandType == NavigationComputerCommandTypes.Approach &&
            ChapterShip.Modules.Any(m => m.ActiveCycle?.CommandType == NavigationComputerCommandTypes.Approach))) return false;

        // From rest, keep accelerating across short client ticks until cruising speed.
        if (!entered && previous.CommandType == ShipEngineCommandTypes.Accelerate &&
            ChapterShip.InitialMotion.SpeedKmS < GetMaxSpeedKmS(ChapterShip) &&
            ChapterShip.Modules.Any(m => m.ActiveCycle?.CommandType == previous.CommandType))
            return false;

        var request = new PlayerCommand($"autodock/{time}/{_dialogue.NextInstanceId}", 0,
            PlayerShipObjectId!, "rescue-bridge", NavigationComputerCommandTypes.Dock, TargetObjectId: AuroraRoute.StationId);
        _scenarioContext = context with { AutoDock = false };
        var ready = TryStartNavigationCommand(request, time, validateOnly: true);
        if (ready.Disposition == CommandStartDisposition.Started)
        {
            _automaticRequest = request;
            return true;
        }
        if (ready.ReasonCode is not (CommandReasonCodes.DockOutOfRange or CommandReasonCodes.DockNotSynchronized)) return true;
        return BeginAutoDock(request, time, ready.ReasonCode == CommandReasonCodes.DockOutOfRange)
            .Disposition != CommandStartDisposition.Started;
    }

    // Aurora is stationary. Use the ordinary engine cycles and their fuel,
    // maneuver limits and save data. Only the final Dock can open the permit.
    private CommandStartOutcome BeginAutoDock(PlayerCommand request, long time, bool outside)
    {
        var ship = ChapterShip;
        var motion = PredictMotion(ship, Math.Max(0, time - ship.StartGameTimeMs));
        string type = outside
            ? motion.SpeedKmS <= 0 ? ShipEngineCommandTypes.Accelerate : NavigationComputerCommandTypes.Approach
            : motion.SpeedKmS > 1e-6 ? ShipEngineCommandTypes.SpeedSynchronization : ShipEngineCommandTypes.DirectionSynchronization;
        var result = TryStartEngineCommand(request with
        {
            ModuleId = "rescue-engine",
            CommandType = type,
            TargetObjectId = type == ShipEngineCommandTypes.Accelerate ? null : AuroraRoute.StationId
        }, time);
        if (result.Disposition == CommandStartDisposition.Started)
            _scenarioContext = _scenarioContext! with { AutoDock = true };
        return result;
    }
}
