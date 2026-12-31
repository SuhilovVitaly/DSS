using DeepSpaceSaga.Contracts;
namespace DeepSpaceSaga.Engine;

public sealed partial class SimulationEngine
{
    public bool CanReturnToFreeport(bool requireFirstVisit = false)
    {
        lock (_worldStateLock)
        {
            if (!_demoDefinitions.ChapterOne || CampaignEnded || CombatOrLootOpen || HasCapturedEncounter ||
                _demoCampaign.ChapterComplete != null || _dialogue.Active != null ||
                _scenarioContext is not { ScenarioId: "aurora", StoryVersion: 2, BranchKind: "normal", FirstDocked: true, FreeportSection: not null } ||
                _demoCampaign.AuroraRescue is not { } rescue || ChapterShip.IsDestroyed) return false;
            return !requireFirstVisit || (_demoCampaign.Ledger == null && PlayerShipObjectId == rescue.NewShipId &&
                ChapterShip.IsDocked && ChapterShip.DockedStationObjectId == "SPC-0002" &&
                CurrentSpeed == SimulationSpeed.Speed0 && ChapterShip.FirstPortFeeGameTimeMs == _processedWorldTimeMs);
        }
    }

    private AuroraOpeningSnapshot? BuildAuroraOpening()
    {
        if (!_demoDefinitions.OpeningOnly || _scenarioContext is not { } context) return null;
        if (context.AmbushLoss != null) return new("defeated", Terminal: true);
        if (_demoDefinitions.ChapterOne && context.FirstDocked)
            return new(context.FreeportSection == null ? "security" : "freeport", "SPC-0002", FreeportSection: context.FreeportSection, AutoDock: context.AutoDock);
        if (_demoDefinitions.ChapterOne && _demoCampaign.AuroraRescue != null)
            return new(_dialogue.Active?.DialogueDefinitionId == "shuttle" ? "awakening" : "rescued", "SPC-0002", ArrivalReached: context.ArrivalReached);
        if (_demoDefinitions.ChapterOne && _demoCampaign.AuroraRescue == null && _demoCampaign.Confinement != null)
            return new("cell");
        var target = _demoCampaign.Story?.OpeningInvestigation;
        if (_demoCampaign.AuroraRescue != null) return new("rescued", target!.RecommendedStationId, null, target.OutpostX, target.OutpostY);
        if (_demoCampaign.AuroraMotionMs == 2500 && _dialogue.Active is { } scene)
            return new("sabotage", target?.RecommendedStationId, scene.ParticipantId, target?.OutpostX, target?.OutpostY, scene.CurrentNodeId);
        string? phase = _demoCampaign.Opening?.Phase switch
        {
            DemoOpeningPhase.Interrogation => "captive",
            DemoOpeningPhase.FuelBriefingPending => "report",
            DemoOpeningPhase.Guidance => "course",
            _ => null
        };
        return phase == null ? null : new(phase, target?.RecommendedStationId, _demoCampaign.OpeningPrisonerId, target?.OutpostX, target?.OutpostY);
    }
}
