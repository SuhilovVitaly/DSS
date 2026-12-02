using DeepSpaceSaga.Contracts;
using DeepSpaceSaga.Engine.Scenario;

namespace DeepSpaceSaga.Engine.Tests;

public class DemoEp0043Us0001Tk0002Tests
{
    [Fact]
    public void PreviousUtteranceBelongsToAcceptedNode()
    {
        using var engine = DockCommandTests.CreateEngine();
        var first = DialogueTests.Start(engine).ActiveDialogue!;
        Assert.Null(first.PreviousUtterance);
        Assert.Null(DialogueTests.Choose(engine, "invalid").ActiveDialogue!.PreviousUtterance);
        var next = DialogueTests.Choose(engine, "truthful_id").ActiveDialogue!;
        var previous = Assert.IsType<DialogueUtteranceSnapshot>(next.PreviousUtterance);
        Assert.Equal(first.TextKey, previous.TextKey);
        Assert.Equal(first.SpeakerDisplayName, previous.SpeakerDisplayName);
        Assert.Equal(first.SpeakerPortraitImage, previous.SpeakerPortraitImage);
        Assert.Equal(first.Parameters, previous.Parameters);
        Assert.NotEqual(first.TextKey, next.TextKey);
        engine.ReceiveDialogueCommand(new("stale", DialogueAction.Choose, first.InstanceId, first.Revision, "truthful_id"));
        Assert.Equal(previous, engine.CaptureSnapshotForTests().ActiveDialogue!.PreviousUtterance);
    }

    [Fact]
    public void SaveLoadKeepsBothSpeakers()
    {
        using var engine = DockCommandTests.CreateEngine();
        var first = DialogueTests.Start(engine).ActiveDialogue!;
        var second = DialogueTests.Choose(engine, "truthful_id").ActiveDialogue!;
        var save = ScenarioLoader.LoadFromJson(ScenarioLoader.Serialize(engine.CaptureSaveState()));
        using var loaded = new SimulationEngine(DockCommandTests.CreateRegistry(200));
        loaded.LoadScenario(save);
        var restored = loaded.CaptureSnapshotForTests().ActiveDialogue!;
        Assert.Equal((second.TextKey, second.SpeakerDisplayName), (restored.TextKey, restored.SpeakerDisplayName));
        Assert.Equal(first.SpeakerDisplayName, restored.PreviousUtterance!.SpeakerDisplayName);
        Assert.Equal(first.TextKey, restored.PreviousUtterance.TextKey);
        Assert.Equal(first.Parameters["portFeeCreditsPerDay"], restored.PreviousUtterance.Parameters["portFeeCreditsPerDay"]);
    }
}
