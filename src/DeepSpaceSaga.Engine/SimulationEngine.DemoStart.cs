using System.Collections.Immutable;
using DeepSpaceSaga.Contracts;

namespace DeepSpaceSaga.Engine;

public sealed partial class SimulationEngine
{
    private DemoStartSnapshot? BuildDemoStartProjection()
    {
        if (_demoDefinitions.ChapterOne)
            return new(1, "aurora", MasterSeed, "SPC-0002", [new("SPC-0002", "freeport")], "Scenarios/AuroraV2/Ships/research.json");
        if (_demoDefinitions.OpeningOnly)
            return new(1, "aurora", MasterSeed, "SPC-0002", [new DemoStationSnapshot("SPC-0002", "transit")], "Data/Ships/demo-starter-carrier.json");
        if (_demoCampaign.CatalogFingerprint is null || _demoDefinitions.Cluster is not { } cluster) return null;
        return new(1, "demo", cluster.Seed, cluster.StartStationId,
            cluster.StationIds.Select((id, i) => new DemoStationSnapshot(id, cluster.Roles[i])).ToImmutableArray(),
            "Data/Ships/demo-starter-carrier.json");
    }
}
