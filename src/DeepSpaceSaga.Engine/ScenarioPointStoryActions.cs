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
}
