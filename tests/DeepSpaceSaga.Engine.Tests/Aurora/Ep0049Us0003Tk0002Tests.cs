using DeepSpaceSaga.Contracts;
using DeepSpaceSaga.Engine.Content;
using DeepSpaceSaga.Engine.Scenario;
using DeepSpaceSaga.Engine.Tests.Demo;
using DeepSpaceSaga.Engine.TacticalBattle;

namespace DeepSpaceSaga.Engine.Tests;

public sealed class Ep0049Us0003Tk0002Tests
{
    [Fact]
    public void RestoreFrame()
    {
        using var e = AuroraFlow.Start();
        AuroraFlow.Course(e);
        var snap = e.CaptureSnapshotForTests(900000, SimulationSpeed.Speed4, 3000);
        foreach (string frame in new[] { "captive", "explosion", "escape" })
        {
            AuroraFlow.Reload(e);
            var now = e.CaptureSnapshot();
            Assert.Equal(frame, now.DemoCampaign!.Aurora!.FrameId);
            Assert.Equal(SimulationSpeed.Speed0, now.CurrentSpeed);
            Assert.NotNull(e.TrySetSpeed(SimulationSpeed.Speed4));
            var scene = now.ActiveDialogue!;
            var save = e.CaptureSaveState(); var world = save.GameState;
            var dialog = world.DialogueState!;
            Assert.Throws<ScenarioException>(() => e.LoadScenario(save with { GameState = world with { DialogueState = dialog with { ActiveDialogue = scene with { CanAbort = true } } } }, true));
            var context = world.ScenarioContext!;
            Assert.Throws<ScenarioException>(() => e.LoadScenario(save with { GameState = world with { ScenarioContext = context with { AppliedEventIds = context.AppliedEventIds.SetItem(context.AppliedEventIds.Length - 1, new("other", "other")) } } }, true));
            Assert.Equal(frame, e.CaptureSnapshot().ActiveDialogue!.CurrentNodeId);
            Assert.Equal(now.DemoCampaign.Aurora.CaptiveId, scene.ParticipantId);
            if (frame == "escape") break;
            var next = new DialogueCommand(frame, DialogueAction.Choose, scene.InstanceId, scene.Revision, "continue");
            e.ReceiveDialogueCommand(next);
            var once = e.CaptureSnapshot().ActiveDialogue!;
            e.ReceiveDialogueCommand(next);
            Assert.Equal(once.CurrentNodeId, e.CaptureSnapshot().ActiveDialogue!.CurrentNodeId);
        }
    }
}
