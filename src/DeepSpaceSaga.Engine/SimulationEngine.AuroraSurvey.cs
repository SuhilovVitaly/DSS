using System.Collections.Immutable;
using DeepSpaceSaga.Contracts;
using DeepSpaceSaga.Engine.Scenario;

namespace DeepSpaceSaga.Engine;

public sealed partial class SimulationEngine
{
    private bool HasChapterOptics(SpaceObjectRuntime ship) =>
        ship.Modules.Any(m => !m.Destroyed && m.StructurePoints > 0 && m.PowerState == "On" && m.OperationalState == "Ready" &&
            m.ModuleTypeIndex == _registry.ModuleTypes.GetIndex("module.bridge.navigation.computer.basic"));

    private string? SurveyBlocker(JobObligation job)
    {
        if (job.Status != "active" || job.Type != "inspection" || job.DeadlineGameTimeMs < _processedWorldTimeMs) return "expired";
        if (!HasChapterOptics(ChapterShip)) return "optics";
        if (ChapterShip.IsDocked || !InRange(ChapterShip, job.Target!, _processedSimulationTimeMs)) return "distance";
        return null;
    }

    private JobObligation ProjectOrder(JobObligation job) =>
        job.Type == "base" && job.Status == "active" ? job with { Reason = BaseBlocker(job) } :
        job.Type == "inspection" && job.Status == "active" ? job with { Reason = SurveyBlocker(job) } : job;

    private void InspectPoint(InspectPointCommand command, ref DemoCampaignData candidate, ref string? reason, ref Action? commit)
    {
        var job = Ledger.Contracts.SingleOrDefault(j => j.ContractId == command.ContractId);
        if (!ChapterServices || _dialogue.Active != null || job == null || job.ObjectiveId != command.ObjectiveId)
        { reason = "missing_order"; return; }
        reason = SurveyBlocker(job);
        if (reason == null) PayChapterOrder(job, ref candidate, ref reason, ref commit);
    }
}
