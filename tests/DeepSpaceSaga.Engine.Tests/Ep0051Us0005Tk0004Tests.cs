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

    [Fact]
    public async Task ResumeManualAcrossRollback()
    {
        using var pair = new ScenarioPair();
        string normal = Path.Combine(pair.Folder("a"), "Saves");
        var e = AuroraFlow.Start(); AuroraFlow.Ready(e);
        await using var source = new LocalGameSessionConnection(e, normal, true);
        static async Task<LocalGameSessionConnection> Jump(LocalGameSessionConnection src, int? n)
        {
            var list = await src.ListScenarioPointsAsync();
            var result = await src.PrepareScenarioPointAsync(new(Guid.NewGuid(), list.SessionEpoch, list.Revision, Number: n));
            Assert.True(result.Prepared != null, result.Failure?.ToString());
            await using var lease = result.Prepared;
            await lease.CommitAsync();
            return (LocalGameSessionConnection)lease.Candidate;
        }
        await using var map = await Jump(source, 4);
        await using var scene = await Jump(map, null);
        await scene.SaveAsync("scene");
        static async Task Escape(LocalGameSessionConnection session)
        {
            await using var stream = session.ReadSnapshotsAsync().GetAsyncEnumerator();
            foreach (string frame in new[] { "captive", "explosion", "escape" })
            {
                do { Assert.True(await stream.MoveNextAsync().AsTask().WaitAsync(TimeSpan.FromSeconds(5))); } while (stream.Current.ActiveDialogue?.CurrentNodeId != frame);
                var d = stream.Current.ActiveDialogue!;
                await session.SendDialogueCommandAsync(new(Guid.NewGuid().ToString("N"), DialogueAction.Choose, d.InstanceId, d.Revision, "continue"));
            }
            Assert.Equal(RescueCheckpointStatus.Ready, session.RescueStatus);
        }
        await Escape(scene);
        await scene.SaveAsync("old");
        await using var reset = await Jump(scene, 1);
        Assert.NotEqual(RescueCheckpointStatus.Ready, reset.RescueStatus);
        await using var old = LocalGameSessionConnection.OpenDebug(AuroraFlow.Settings, normal, "aurora", "old");
        await old.SaveAsync("quicksave");
        await old.SaveAsync(SaveSlotNaming.ContinuationSlotId);
        await using var arrival = await Jump(old, null);
        await using var retry = await arrival.OpenRescueAsync();
        Assert.Equal(6, (await retry.ListScenarioPointsAsync()).LastReached);
        await using var earlier = LocalGameSessionConnection.OpenDebug(AuroraFlow.Settings, normal, "aurora", "scene");
        await Escape(earlier);
        await using var restored = LocalGameSessionConnection.OpenDebug(AuroraFlow.Settings, normal, "aurora", "quicksave");
        await using var original = await restored.OpenRescueAsync();
        Assert.Equal(6, (await original.ListScenarioPointsAsync()).LastReached);
        Assert.False(Directory.Exists(normal));
    }
}
