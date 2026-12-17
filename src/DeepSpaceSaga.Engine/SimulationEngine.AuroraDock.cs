using DeepSpaceSaga.Contracts;
using DeepSpaceSaga.Engine.Scenario;

namespace DeepSpaceSaga.Engine;

public sealed partial class SimulationEngine
{
    // These signals live only inside one world step. The active dialogue, engine
    // cycle and scenario context carry the state across snapshots and saves.
    private bool _incomingPortCall, _dockBoundary;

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
        return false;
    }

    private CommandStartOutcome BeginAutoDock(PlayerCommand request, long time)
    {
        if (_flight is { Status: FlightStatus.Running, Request.Mode: FlightModes.AutoDock } active && active.TargetId == request.TargetObjectId)
            return CommandStartOutcome.Rejected("port_pending");
        return TryStartFlight(request with
        {
            ModuleId = "rescue-engine",
            CommandType = ShipEngineCommandTypes.FlightOrder,
            Flight = new(FlightModes.AutoDock)
        }, time);
    }
}
