using DeepSpaceSaga.Contracts;
using DeepSpaceSaga.Engine.LocalClient;
using DeepSpaceSaga.Engine.Scenario;
using static DeepSpaceSaga.Engine.Tests.Ep0050Us0006Tk0001FlowSchemaTests;

namespace DeepSpaceSaga.Engine.Tests;

public sealed class Ep0050Us0006Tk0003AuthorCheckTests
{
    [Fact]
    public async Task VerifyAuthorCheck()
    {
        using var pair = new ScenarioPair();
        using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(45));
        var token = timeout.Token;
        const string graph = """
            {"entry":"begin","nodes":[
                {"id":"begin","when":"start","actions":[{"type":"dialogue","args":{"dialogueId":"x"}}],"next":"answer"},
                {"id":"answer","when":"choice","actions":[],"next":"report"},
                {"id":"report","optional":true,"when":"immediate","actions":[{"type":"dialogue","args":{"dialogueId":"x"}}]},
                {"id":"map","optional":true,"when":"immediate","actions":[{"type":"pause","args":{}}]}]}
            """;
        string map = graph.Replace("\"next\":\"report\"", "\"next\":\"map\"");
        Story(pair, "a", graph);
        Story(pair, "b", map);
        async Task Verify(string id, bool report)
        {
            string dir = pair.Folder(id);
            await using var session = LocalGameSessionConnection.CreateFromScenarioFile(pair.Settings, pair.FileFor(id), dir);
            await using var stream = session.ReadSnapshotsAsync(token).GetAsyncEnumerator();
            Assert.True(await stream.MoveNextAsync());
            var first = stream.Current.ActiveDialogue!;
            Assert.Equal(id, first.TextKey);
            await session.SendDialogueCommandAsync(new("advance", DialogueAction.Choose, first.InstanceId, first.Revision, "continue"), token);
            while (stream.Current.ActiveDialogue?.Revision == first.Revision) Assert.True(await stream.MoveNextAsync());
            var last = stream.Current.ActiveDialogue!;
            Assert.Equal(id + "2", last.CurrentNodeId);
            await session.SaveAsync("wait", token);
            await using var loaded = LocalGameSessionConnection.CreateFromSaveFile(pair.Settings, Path.Combine(dir, "wait.json"), dir);
            await using var resumed = loaded.ReadSnapshotsAsync(token).GetAsyncEnumerator();
            Assert.True(await resumed.MoveNextAsync());
            Assert.Equal(last.CurrentNodeId, resumed.Current.ActiveDialogue?.CurrentNodeId);
            var close = new DialogueCommand("close", DialogueAction.Choose, last.InstanceId, last.Revision, "continue");
            await loaded.SendDialogueCommandAsync(close, token);
            while (resumed.Current.ActiveDialogue?.InstanceId == last.InstanceId) Assert.True(await resumed.MoveNextAsync());
            Assert.Equal(report ? id : null, resumed.Current.ActiveDialogue?.TextKey);
            Assert.Equal(SimulationSpeed.Speed0, resumed.Current.CurrentSpeed);
            await loaded.SendDialogueCommandAsync(close, token);
            await loaded.SaveAsync("after", token);
            var saved = ScenarioLoader.LoadFromFile(Path.Combine(dir, "after.json"), true, true);
            Assert.Equal(2, saved.GameState.ScenarioContext!.Revision);
        }
        await Verify("a", true);
        await Verify("b", false);
        Story(pair, "a", map);
        await Verify("a", false);
        Story(pair, "a", graph.Replace("\"actions\":[],\"next\":\"report\"",
            "\"guard\":{\"type\":\"flag\",\"args\":{\"key\":\"missing\"}},\"actions\":[],\"next\":\"report\",\"onFailure\":\"map\""));
        await Verify("a", false);
    }

    [Fact]
    public void PauseTickIsAppliedOnce()
    {
        using var pair = new ScenarioPair();
        Story(pair, "a", """
            {"entry":"pause","nodes":[{"id":"pause","when":"tick","actions":[{"type":"pause","args":{}}],"next":"pause"}]}
            """);
        using var engine = SimulationEngine.CreateFromSettingsFile(pair.Settings);
        engine.SetSpeed(SimulationSpeed.Speed2);
        Assert.Equal(SimulationSpeed.Speed0, engine.CaptureSnapshotForTests(0, SimulationSpeed.Speed2).CurrentSpeed);
        engine.CaptureSnapshotForTests(0);
        Assert.Single(engine.CaptureSaveStateForTests(0, SimulationSpeed.Speed0, 0).GameState.ScenarioContext!.AppliedEventIds);
    }
}
