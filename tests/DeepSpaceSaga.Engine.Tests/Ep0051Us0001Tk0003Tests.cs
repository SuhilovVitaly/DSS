using DeepSpaceSaga.Contracts;
using DeepSpaceSaga.Engine.Content;
using DeepSpaceSaga.Engine.Scenario;
using DeepSpaceSaga.Engine.Tests.Demo;
using DeepSpaceSaga.Engine.TacticalBattle;
using DeepSpaceSaga.Engine.LocalClient;
using System.Text.Json;
using System.Text.Json.Nodes;

namespace DeepSpaceSaga.Engine.Tests;

public sealed class Ep0051Us0001Tk0003Tests
{
    [Fact]
    public async Task ListOnlySession()
    {

        using var pair = new ScenarioPair(); Ep0051Us0006Tk0001Tests.Install(pair);
        await using var denied = LocalGameSessionConnection.CreateFromSettingsFile(pair.Settings);
        Assert.Equal("unsupported", (await denied.ListScenarioPointsAsync()).Error);
        var path = Path.Combine(pair.Folder("a"), "saves");
        await using var allowed = LocalGameSessionConnection.CreateFromSettingsFile(pair.Settings, path, enableScenarioDebug: true);
        var list = await allowed.ListScenarioPointsAsync(); Assert.NotEqual(Guid.Empty, list.SessionEpoch); Assert.Single(list.Entries);
        Assert.Equal(list.SessionEpoch, (await allowed.ListScenarioPointsAsync()).SessionEpoch);
        Assert.False(Directory.Exists(path));
        await Assert.ThrowsAnyAsync<OperationCanceledException>(async () => await allowed.ListScenarioPointsAsync(new CancellationToken(true)));
    }
}
