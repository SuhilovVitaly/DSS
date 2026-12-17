using DeepSpaceSaga.Contracts;
using DeepSpaceSaga.Engine.Scenario;

namespace DeepSpaceSaga.Engine.Tests;

public sealed class Ep0055Us0001Tk0007Tests
{
    [Fact]
    public void MapOnlyPreservesGeography()
    {
        var source = SeededWorldBootstrapTests.Scenario();
        source = source with { GameState = source.GameState with { TradingMapGeneration = null, SpaceObjects = source.GameState.SpaceObjects.Select(o => o with { IsKnown = false }).ToArray() } };
        using var engine = new SimulationEngine(SeededWorldBootstrapTests.Registry());
        engine.LoadScenario(source, generation: GenerationInputSchemaTests.Config());
        var snapshot = engine.CaptureSnapshot();
        Assert.NotNull(snapshot.SolarSystemMap);
        Assert.False(snapshot.Objects.Single(o => o.ObjectId == snapshot.PlayerShipObjectId).IsMapOnly);
        var targets = snapshot.Objects.Where(o => o.ObjectId != snapshot.PlayerShipObjectId && source.GameState.SpaceObjects.Any(s => s.ObjectId == o.ObjectId)).ToArray();
        Assert.NotEmpty(targets);
        Assert.All(targets, o =>
        {
            Assert.True(o.IsMapOnly);
            Assert.NotEqual(SpaceObjectType.UnknownSpaceObject, o.RenderObjectType);
            Assert.Null(o.CaptainDisplayName);
        });
    }
}
