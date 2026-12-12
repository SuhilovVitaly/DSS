using DeepSpaceSaga.Engine.Content;
using DeepSpaceSaga.Engine.Scenario;
using DeepSpaceSaga.Contracts;
using System.Collections.Immutable;

namespace DeepSpaceSaga.Engine;

public sealed partial class SimulationEngine
{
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
}
