using DeepSpaceSaga.Contracts;
using DeepSpaceSaga.Engine.Content;
using DeepSpaceSaga.Engine.Scenario;
using DeepSpaceSaga.Engine.Tests.Demo;
using DeepSpaceSaga.Engine.TacticalBattle;
using DeepSpaceSaga.Engine.LocalClient;
using System.Text.Json;
using System.Text.Json.Nodes;

namespace DeepSpaceSaga.Engine.Tests;

public sealed class Ep0051Us0005Tk0004Tests
{
    [Fact]
    public async Task AllSevenDurable()
    {

        using var pair = new ScenarioPair();
        string dir = Path.Combine(pair.Folder("a"), "Saves"); Directory.CreateDirectory(dir);
        string normal = Path.Combine(dir, "campaign-continuation.json"); File.WriteAllText(normal, "keep");
        var time = File.GetLastWriteTimeUtc(normal);
        foreach (int n in new[] { 1, 2, 3, 4, 5, 6, 1, 6, 7 })
        {
            var engine = AuroraFlow.Start(); AuroraFlow.Ready(engine);
            var battle = engine.StartTacticalBattle(DemoEp0043Us0002Tk0003Tests.Request(engine, "live")).State!;
            await using var local = new LocalGameSessionConnection(engine, dir, true);
            var list = await local.ListScenarioPointsAsync();
            var request = new ScenarioPointRequest(Guid.NewGuid(), list.SessionEpoch, list.Revision, battle.BattleId, battle.Revision, n);
            var result = await local.PrepareScenarioPointAsync(request);
            Assert.True(result.Prepared != null, $"{n} {result.Failure}");
            await using var lease = result.Prepared;
            await lease.CommitAsync();
            await using var active = lease.Candidate;
            await using var reopened = LocalGameSessionConnection.OpenDebug(AuroraFlow.Settings, dir, "aurora", SaveSlotNaming.ContinuationSlotId);
            Assert.Equal(n, (await reopened.ListScenarioPointsAsync()).LastReached);
            Assert.Equal(n >= 6, reopened.RescueStatus == RescueCheckpointStatus.Ready);
            if (n >= 6)
            {
                await using var retry = await reopened.OpenRescueAsync();
                Assert.Equal(6, (await retry.ListScenarioPointsAsync()).LastReached);
            }
            Assert.Equal("keep", File.ReadAllText(normal)); Assert.Equal(time, File.GetLastWriteTimeUtc(normal));
        }
    }
}
