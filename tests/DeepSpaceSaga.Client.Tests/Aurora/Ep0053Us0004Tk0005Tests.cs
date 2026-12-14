using DeepSpaceSaga.Contracts;
using DeepSpaceSaga.Engine.Content;
using DeepSpaceSaga.Engine.Scenario;

namespace DeepSpaceSaga.Client.Tests;

public sealed class Ep0053Us0004Tk0005Tests
{
    [Fact]
    public void EntryAcceptance()
    {
        var root = TestPaths.ClientOutput;
        var settings = Path.Combine(root, "Settings.json");
        string FileFor(string package) => Path.Combine(root, "Scenarios", package, "scenario.json");
        using var old = EngineContentLoader.CreateEngineFromScenarioFile(settings, FileFor("Aurora"));
        Assert.Null(old.CaptureSnapshot().ActiveDialogue!.Frame);
        foreach (string route in new[] { "check", "confirm" })
        {
            using var engine = EngineContentLoader.CreateEngineFromScenarioFile(settings, FileFor("AuroraV2"));
            DialogueState Active() => engine.CaptureSnapshotForTests().ActiveDialogue!;
            void Reload() => engine.LoadScenario(ScenarioLoader.LoadFromJson(ScenarioLoader.Serialize(engine.CaptureSaveState()), true, true), true);
            void Answer(string node, string choice)
            {
                var active = Active();
                Assert.Equal(node, active.Frame!.NodeId);
                var command = new DialogueCommand("c-" + choice, DialogueAction.Choose, active.InstanceId, active.Revision, choice);
                engine.ReceiveDialogueCommand(command);
                engine.ReceiveDialogueCommand(command);
                engine.CaptureSnapshotForTests();
            }
            Assert.Equal("CHR-PLAYER-ENGINEER", Active().Frame!.ParticipantId);
            Answer("bridge", "display");
            Answer("survey", "protocol");
            Reload();
            Answer("beacon", route);
            Assert.Equal("CHR-0001", Active().Frame!.ParticipantId);
            Reload();
            Answer("transit", "enter");
            Reload();
            var state = engine.CaptureSaveState().GameState;
            var passage = state.DemoCampaign!.Passage!;
            Assert.NotEqual(passage.Fleet.Id, passage.Local.Id);
            Assert.Equal(2, state.ScenarioContext!.Revision);
            Assert.NotEqual("passage", state.DialogueState?.ActiveDialogue?.DialogueDefinitionId);
        }
    }
}
