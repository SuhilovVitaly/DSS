using DeepSpaceSaga.Contracts;
using DeepSpaceSaga.Engine.Content;
using DeepSpaceSaga.Engine.Scenario;
using DeepSpaceSaga.Engine.Tests.Demo;

namespace DeepSpaceSaga.Engine.Tests;

public sealed class Ep0050Us0002Tk0005OldStoryTests
{
    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void VerifyOldStory(bool legacy)
    {
        using var engine = DemoEp0043Us0004Tk0002Tests.Interrogation();
        var line = DialogueTests.Choose(engine, "continue").ActiveDialogue!;
        var save = engine.CaptureSaveState();
        if (legacy) save = save with { GameState = save.GameState with { ScenarioContext = null } };
        string slot = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString("N") + ".json");
        try
        {
            File.WriteAllText(slot, ScenarioLoader.Serialize(save));
            using var resumed = EngineContentLoader.CreateEngineFromSaveFile(TestPaths.Repository + "/src/DeepSpaceSaga.Client" + "/Settings.json", slot);
            var active = resumed.CaptureSnapshot().ActiveDialogue!;
            Assert.Equal((line.InstanceId, line.CurrentNodeId, line.ParticipantId, line.Revision, line.PreviousUtterance),
                (active.InstanceId, active.CurrentNodeId, active.ParticipantId, active.Revision, active.PreviousUtterance));
            var current = resumed.CaptureSaveState();
            var context = current.GameState.ScenarioContext!;
            Assert.Equal("outpost", context.NodeId);
            foreach (var invalid in new[] { context with { NodeId = "course" }, context with { ParticipantId = "other" } })
            {
                Assert.Throws<ScenarioException>(() => resumed.LoadScenario(current with
                { GameState = current.GameState with { ScenarioContext = invalid } }, true));
                Assert.Equal(active.InstanceId, resumed.CaptureSnapshot().ActiveDialogue!.InstanceId);
            }
            DialogueTests.Choose(resumed, "continue");
            var final = DialogueTests.Choose(resumed, "continue").ActiveDialogue!;
            var before = resumed.CaptureSaveState();
            resumed.LoadScenario(before with { GameState = before.GameState with { PlayerTokens = 0 } }, true);
            var blocked = DialogueTests.Choose(resumed, "reveal-outpost");
            Assert.Equal(final.InstanceId, blocked.ActiveDialogue!.InstanceId);
            Assert.Equal("opening_refuel_unavailable", Assert.Single(blocked.ActiveDialogue.Choices).DisabledReasonKey);
            Assert.Null(blocked.DemoCampaign!.Story?.OpeningInvestigation);
            resumed.LoadScenario(before, true);
            var command = new DialogueCommand("discover", DialogueAction.Choose, final.InstanceId, final.Revision, "reveal-outpost");
            resumed.ReceiveDialogueCommand(command);
            var target = resumed.CaptureSnapshot().DemoCampaign!.Story!.OpeningInvestigation!;
            var frozen = resumed.CaptureSaveState();
            resumed.LoadScenario(frozen, true);
            resumed.ReceiveDialogueCommand(command);
            Assert.Equal(target, resumed.CaptureSnapshot().DemoCampaign!.Story!.OpeningInvestigation);
            Assert.Equal(frozen.GameState.ScenarioContext!.Revision, resumed.CaptureSaveState().GameState.ScenarioContext!.Revision);
            Assert.Equal(DemoOpeningPhase.Guidance, DialogueTests.Choose(resumed, "continue").DemoCampaign!.Opening!.Phase);
        }
        finally { File.Delete(slot); }
    }
}
