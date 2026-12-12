using DeepSpaceSaga.Engine.Content;
using DeepSpaceSaga.Engine.Scenario;
using static DeepSpaceSaga.Engine.Tests.Ep0050Us0006Tk0001FlowSchemaTests;

namespace DeepSpaceSaga.Engine.Tests;

public sealed class Ep0050Us0006Tk0002DispatchTests
{
    [Fact]
    public void VerifyBattleEvent()
    {
        using var engine = DemoEp0043Us0003Tk0002Tests.Won();
        var save = engine.CaptureSaveState();
        var context = save.GameState.ScenarioContext!;
        Assert.Equal("results", context.NodeId);
        var id = "battleResolved/" + save.GameState.DemoCampaign!.Opening!.BattleId;
        Assert.Single(context.AppliedEventIds, eventData => eventData.Id == id);
        engine.LoadScenario(save, true);
        Assert.Null(engine.CaptureSnapshot().ActiveDialogue);
        Assert.Equal(context.Revision, engine.CaptureSaveState().GameState.ScenarioContext!.Revision);
    }

    [Fact]
    public void VerifyDispatch()
    {
        using var pair = new ScenarioPair();
        const string graph = """
            {"entry":"first","nodes":[
              {"id":"first","when":"battleResolved","actions":[{"type":"pause","args":{}}],"next":"second"},
              {"id":"second","when":"immediate","actions":[{"type":"dialogue","args":{"dialogueId":"x"}}]}]}
            """;
        Story(pair, "a", graph.Replace("dialogueId", "participantId\":\"absent\",\"dialogueId"));
        using var invalid = EngineContentLoader.CreateEngineFromSettingsFile(pair.Settings);
        string before = ScenarioLoader.Serialize(invalid.CaptureSaveState());
        Assert.Equal("rejected", invalid.DispatchStory("event", "battleResolved", 0));
        Assert.Equal(before, ScenarioLoader.Serialize(invalid.CaptureSaveState()));
        Story(pair, "a", graph);
        using var engine = EngineContentLoader.CreateEngineFromSettingsFile(pair.Settings);
        Assert.Equal("waiting", engine.DispatchStory("event", "tick", 0));
        Assert.Equal("applied", engine.DispatchStory("event", "battleResolved", 0));
        Assert.Equal("duplicate", engine.DispatchStory("event", "battleResolved", 0));
        var save = engine.CaptureSaveState();
        Assert.Equal("x", save.GameState.DialogueState!.ActiveDialogue!.DialogueDefinitionId);
        Assert.Single(save.GameState.ScenarioContext!.AppliedEventIds);
        var path = Path.Combine(pair.Folder("a"), "slot.json");
        File.WriteAllText(path, ScenarioLoader.Serialize(save));
        using var loaded = EngineContentLoader.CreateEngineFromSaveFile(pair.Settings, path);
        Assert.Equal("duplicate", loaded.DispatchStory("event", "battleResolved", 0));
        Assert.Equal("rejected", loaded.DispatchStory("event", "tick", 0));
        Assert.Equal("rejected", loaded.DispatchStory("other", "battleResolved", 0));
        Assert.Single(loaded.CaptureSaveState().GameState.ScenarioContext!.AppliedEventIds);
        Assert.Equal(save.GameState.MasterSeed, loaded.CaptureSaveState().GameState.MasterSeed);
    }
}
