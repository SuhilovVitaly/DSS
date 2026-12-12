using DeepSpaceSaga.Engine.Content;
using DeepSpaceSaga.Engine.Scenario;
using DeepSpaceSaga.Contracts;
using System.Collections.Immutable;

namespace DeepSpaceSaga.Engine;

public sealed partial class SimulationEngine
{
    public ScenarioContext? PointOwner { get { lock (_worldStateLock) return _scenarioContext; } }
    private string? _pointSettings;
    internal ScenarioPointCatalog PointCatalog { get; private set; } = ScenarioPointCatalog.Empty;

    internal void BindScenarioPoints(string settings, ScenarioContext? saved = null)
    {
        var catalog = ScenarioPointReader.Read(_registry.Scope);
        if (saved is { BranchKind: "debug" } && (catalog.Points.IsEmpty || saved.PointRevision != catalog.Revision))
            throw new ScenarioException("Incompatible debugPoints revision.");
        _pointSettings = Path.GetFullPath(settings);
        PointCatalog = catalog;
    }

    public ScenarioPointList ListScenarioPoints()
    {
        lock (_worldStateLock)
        {
            if (_scenarioContext is not { } context || PointCatalog.Points.IsEmpty) return ScenarioPointList.Unavailable("empty");
            if (CampaignEnded || context.AmbushLoss != null) return ScenarioPointList.Unavailable("ended");
            var rescue = _demoCampaign.AuroraRescue;
            string? node = rescue == null ? context.NodeId : PointCatalog.Points.LastOrDefault(p => p.When == "arrivalReached")?.NodeId;
            var reached = PointCatalog.Points.LastOrDefault(p => p.NodeId == node && p.When switch
            {
                "resultsOpen" => LootOpen,
                "arrivalReached" => context.ArrivalReached,
                _ => true
            });
            int? last = reached?.Number;
            bool advanced = _demoCampaign.AuroraMotionMs > 0 || rescue != null && _processedSimulationTimeMs > (context.ArrivalMotionMs ?? rescue.MotionMs) || _dialogue.Active?.Revision > 1;
            int? next = last == PointCatalog.Points.Length ? null : (last ?? 0) + 1;
            var position = last == null ? PointPosition.Before : !advanced ? PointPosition.At : next == null ? PointPosition.After : PointPosition.Between;
            long revision = HashCode.Combine(context.Revision, _demoCampaign.Revision, _dialogue.Active?.Revision, _processedSimulationTimeMs, _processedWorldTimeMs, context.ArrivalReached, PointCatalog.Revision);
            return new(context.ScenarioId, context.StoryVersion, Guid.Empty, revision, position, last, next,
            PointCatalog.Points.Select(p => new ScenarioPointEntry(p.Number, p.TitleKey, p.DescriptionKey)).ToImmutableArray());
        }
    }
}
