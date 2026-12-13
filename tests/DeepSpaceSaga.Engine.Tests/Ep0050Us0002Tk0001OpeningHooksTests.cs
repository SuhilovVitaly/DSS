using DeepSpaceSaga.Engine.Content;
using static DeepSpaceSaga.Engine.Tests.Ep0050Us0006Tk0001FlowSchemaTests;

namespace DeepSpaceSaga.Engine.Tests;

public sealed class Ep0050Us0002Tk0001OpeningHooksTests
{
    [Fact]
    public void VerifyOpeningHooks()
    {
        using var pair = new ScenarioPair();
        const string graph = """
            {"entry":"first","nodes":[
              {"id":"first","when":"start","actions":[{"type":"beginOpening","args":{"dialogueId":"x"}}],"next":"alternate"},
              {"id":"alternate","when":"choice","guard":{"type":"choice","args":{"dialogueId":"x","choiceId":"continue"}},"actions":[{"type":"enterAmbush","args":{}}]}]}
            """;
        Story(pair, "a", graph);
        using var engine = EngineContentLoader.CreateEngineFromSettingsFile(pair.Settings);
        Assert.Equal("alternate", engine.CaptureSaveState().GameState.ScenarioContext!.NodeId);
        Assert.Equal("x", engine.CaptureSnapshot().ActiveDialogue!.DialogueDefinitionId);
        Assert.Equal("Intro", DialogueTests.Choose(engine, "continue").DemoCampaign!.Opening!.Phase.ToString());
        Assert.Equal("ReadyForAmbush", DialogueTests.Choose(engine, "continue").DemoCampaign!.Opening!.Phase.ToString());
    }
}
