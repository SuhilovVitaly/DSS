using DeepSpaceSaga.Contracts;
using DeepSpaceSaga.Engine.Content;
using DeepSpaceSaga.Engine.Scenario;
using DeepSpaceSaga.Engine.Tests.Demo;
using DeepSpaceSaga.Engine.TacticalBattle;
using DeepSpaceSaga.Engine.LocalClient;
using System.Text.Json;
using System.Text.Json.Nodes;

namespace DeepSpaceSaga.Engine.Tests;

public sealed class Ep0051Us0002Tk0003Tests
{
    [Fact]
    public async Task AtomicPointPublish()
    {

        using var pair = new ScenarioPair(); Ep0051Us0002Tk0002Tests.Install(pair);
        var normal = Path.Combine(pair.Folder("a"), "Saves");
        await using var local = LocalGameSessionConnection.CreateFromSettingsFile(pair.Settings, normal, enableScenarioDebug: true);
        var state = await local.ListScenarioPointsAsync(); var request = new ScenarioPointRequest(Guid.NewGuid(), state.SessionEpoch, state.Revision);
        var root = DebugBranchStorage.RootFor(normal, "a");
        var result = await local.PrepareScenarioPointAsync(request);
        Assert.Null(result.Failure);
        await using (var failed = result.Prepared!)
        {
            local.SaveStageForTests = s => throw new IOException(s);
            await Assert.ThrowsAsync<IOException>(() => failed.CommitAsync().AsTask());
        }
        Assert.Null(DebugBranchStorage.Current(root)); Assert.False(Directory.Exists(normal));
        local.SaveStageForTests = null;
        await using var ready = (await local.PrepareScenarioPointAsync(request)).Prepared!;
        await ready.CommitAsync(); await using var adopted = ready.Candidate;
        Assert.Equal(1, (await adopted.ListScenarioPointsAsync()).LastReached);
        Assert.Equal(PointStatus.AlreadyCommitted, (await local.PrepareScenarioPointAsync(request)).Status);
        await using var reload = LocalGameSessionConnection.OpenDebug(pair.Settings, normal, "a", SaveSlotNaming.ContinuationSlotId);
        Assert.Equal(PointStatus.AlreadyCommitted, (await reload.PrepareScenarioPointAsync(request)).Status);
        Assert.Equal(PointFailure.Stale, (await reload.PrepareScenarioPointAsync(request with { Number = 2 })).Failure);
        Assert.False(Directory.Exists(normal));
    }
}
