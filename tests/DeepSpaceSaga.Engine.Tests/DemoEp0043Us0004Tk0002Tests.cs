using DeepSpaceSaga.Contracts;
using DeepSpaceSaga.Engine.Scenario;
using DeepSpaceSaga.Engine.Tests.Demo;

namespace DeepSpaceSaga.Engine.Tests;

public class DemoEp0043Us0004Tk0002Tests
{
    internal static SimulationEngine Interrogation()
    {
        var engine = DemoEp0043Us0003Tk0002Tests.Won();
        var open = DemoEp0043Us0003Tk0003Tests.Open(engine);
        var captured = DemoEp0043Us0003Tk0003Tests.Arrest(engine, open);
        Assert.True(engine.ExecuteDemoCampaign(new AcknowledgeBattleResultsCommand("close", captured.Revision, captured.BattleResults!.BattleId, true)).Applied);
        return engine;
    }

    [Fact]
    public void InterrogationOnlyAfterSuccessfulResultsAcknowledgement()
    {
        using var engine = DemoEp0043Us0003Tk0002Tests.Won();
        var campaign = DemoEp0043Us0003Tk0003Tests.Open(engine);
        Assert.Null(engine.CaptureSnapshot().ActiveDialogue);
        var captured = DemoEp0043Us0003Tk0003Tests.Arrest(engine, campaign);
        var command = new AcknowledgeBattleResultsCommand("close", captured.Revision, captured.BattleResults!.BattleId, true);
        Assert.True(engine.ExecuteDemoCampaign(command, out _, deferBattleResultsRelease: true).Applied);
        Assert.Null(engine.CaptureSnapshot().ActiveDialogue);
        engine.SetEncounterStoragePending(false);
        Assert.Equal("Captain", engine.CaptureSnapshot().ActiveDialogue!.SpeakerRole);
    }

    [Fact]
    public void InterrogationUsesCapturedIdentityAfterLoad()
    {
        using var engine = Interrogation();
        var second = DialogueTests.Choose(engine, "continue");
        var prisoner = Assert.Single(second.DemoCampaign!.Company!.Prisoners!.Prisoners);
        Assert.Equal((prisoner.Id, prisoner.DisplayName), (second.ActiveDialogue!.ParticipantId, second.ActiveDialogue.SpeakerDisplayName));
        var saved = engine.CaptureSaveState();
        using var loaded = DemoEp0033Us0001Tk0003Tests.Demo();
        loaded.LoadScenario(ScenarioLoader.LoadFromJson(ScenarioLoader.Serialize(saved), true, true), true);
        var resumed = loaded.CaptureSnapshot().ActiveDialogue!;
        Assert.Equal(second.ActiveDialogue.CurrentNodeId, resumed.CurrentNodeId);
        Assert.Equal("Captain", resumed.PreviousUtterance!.SpeakerRole);
        Assert.Equal(prisoner.Id, resumed.ParticipantId);
    }

    [Fact]
    public void FinalLineArmsInvestigationOnce()
    {
        using var engine = Interrogation();
        for (int i = 0; i < 3; i++) DialogueTests.Choose(engine, "continue");
        var final = engine.CaptureSnapshot().ActiveDialogue!;
        var reveal = new DialogueCommand("reveal", DialogueAction.Choose, final.InstanceId, final.Revision, "reveal-outpost");
        engine.ReceiveDialogueCommand(reveal);
        var revealed = engine.CaptureSnapshot();
        Assert.Equal(DemoOpeningPhase.FuelBriefingPending, revealed.DemoCampaign!.Opening!.Phase);
        engine.ReceiveDialogueCommand(reveal);
        Assert.Equal(revealed.DemoCampaign.Opening, engine.CaptureSnapshot().DemoCampaign!.Opening);
    }
}
