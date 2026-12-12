using DeepSpaceSaga.Contracts;
namespace DeepSpaceSaga.Engine;

public sealed partial class SimulationEngine
{
    private AuroraOpeningSnapshot? BuildAuroraOpening()
    {
        if (!_demoDefinitions.OpeningOnly || _scenarioContext is not { } context) return null;
        var target = _demoCampaign.Story?.OpeningInvestigation;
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
