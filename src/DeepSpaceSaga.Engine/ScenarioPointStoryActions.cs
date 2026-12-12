using DeepSpaceSaga.Contracts;
namespace DeepSpaceSaga.Engine;

public sealed partial class SimulationEngine
{
    private void CapturePointPilot()
    {
        var campaign = CaptureSnapshot().DemoCampaign;
        if (campaign?.Rewards?.Loot is not { } loot || campaign.BattleResults?.Stage != BattleResultsStage.Open) throw new PointException(PointFailure.Incompatible);
        if (!loot.Objects.Any(o => o.Pilot is { Captured: true }))
        {
            var alive = loot.Objects.Where(o => o.Pilot is { Alive: true, Captured: false }).ToArray();
            if (alive.Length > 1) throw new PointException(PointFailure.ChooseCaptive);
            if (alive.Length != 1 || !ExecuteDemoCampaign(new ArrestPilotCommand("point/arrest", campaign.Revision, loot.BattleId, alive[0].ObjectId)).Applied)
                throw new PointException(PointFailure.Incompatible);
        }
        if (!ExecuteDemoCampaign(new AcknowledgeBattleResultsCommand("point/close", _demoCampaign.Revision, loot.BattleId, true)).Applied)
            throw new PointException(PointFailure.Incompatible);
        CaptureSnapshot();
    }
    private void AdvanceToSabotage(long target)
    {
        if (_demoCampaign.AuroraMotionMs is not long elapsed || elapsed >= target) throw new PointException(PointFailure.Incompatible);
        var remaining = target - elapsed;
        AdvancePointClock(remaining);
        if (_demoCampaign.AuroraMotionMs != target || _dialogue.Active == null) throw new PointException(PointFailure.Incompatible);
    }
    private void AdvancePointClock(long delta)
    {
        long calendar = checked(_processedWorldTimeMs + delta * 300 - _clock.Capture().MotionQuarterRemainder * 75);
        _clock.Reset(calendar, SimulationSpeed.Speed0, checked(_processedSimulationTimeMs + delta));
        CaptureSnapshot();
    }

    private void ApproachPoint(string station)
    {
        if (RescueOrigin is not { ArrivalReached: false } || BuildRescueProjection() is not { HasThrust: true } shuttle) throw new PointException(PointFailure.NoFuel);
        var ship = _objects.Single(o => o.InitialMotion.ObjectId == PlayerShipObjectId);
        var port = _objects.Single(o => o.InitialMotion.ObjectId == station).InitialMotion;
        var pose = PredictMotion(ship, _processedSimulationTimeMs - ship.StartGameTimeMs);
        if (DistanceKm(pose.X - port.X, pose.Y - port.Y) - ArrivalKm > (double)shuttle.RangeKm + 1e-8)
            throw new PointException(PointFailure.NoFuel);
        ReceiveCommand(new("point/approach", _nextSequence, PlayerShipObjectId!, "rescue-engine", NavigationComputerCommandTypes.Approach, TargetObjectId: station));
        var snapshot = CaptureSnapshot();
        if (snapshot.Objects.Single(o => o.ObjectId == PlayerShipObjectId).ApproachRoute == null) throw new PointException(PointFailure.Incompatible);
        // Probe on the private world, then replay only up to the first recorded crossing.
        var departure = CaptureSaveState();
        var start = _processedSimulationTimeMs;
        for (int i = 0; i < 32 && _scenarioContext!.ArrivalMotionMs == null; i++)
        {
            AdvancePointClock(50000);
            if (BuildRescueProjection() is not { HasThrust: true }) break;
        }
        if (_scenarioContext?.ArrivalMotionMs is not long at) throw new PointException(PointFailure.NoFuel);
        if (at != _processedSimulationTimeMs)
        {
            LoadScenario(departure, true);
            AdvancePointClock(at - start);
        }
        if (_scenarioContext?.ArrivalMotionMs != _processedSimulationTimeMs) throw new PointException(PointFailure.Incompatible);
    }
}
