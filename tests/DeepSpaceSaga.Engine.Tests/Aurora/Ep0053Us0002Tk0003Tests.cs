using DeepSpaceSaga.Contracts;
using DeepSpaceSaga.Engine.Content;
using DeepSpaceSaga.Engine.Dialogue;
using DeepSpaceSaga.Engine.Scenario;

namespace DeepSpaceSaga.Engine.Tests;

public sealed class Ep0053Us0002Tk0003Tests
{
    [Fact]
    public void ChoiceAcceptance()
    {
        DialogueNode one = new("1", "Captain", "ask", [new("a", "next", "2")], "asset:deck");
        DialogueNode two = new("2", "Navigator", "reply", [new("b", "back", "1"), new("c", "next", "3")], "asset:map");
        DialogueNode three = new("3", "Captain", "end", [new("d", "end", Effects: [new("AddCredits", 1)], EndsScene: true)], "asset:deck");
        DialogueDefinition scene = new("talk", "Talk", "1", false, [one, two, three], AllowManualStart: true);
        DialogueContentLoader.ValidateFrames(scene);
        var baseRegistry = DockCommandTests.CreateRegistry(200);
        static IEnumerable<T> All<T>(TypeRegistry<T> r) where T : ITypeDefinition => Enumerable.Range(0, r.Count).Select(r.GetDefinition);
        var registry = GameDataRegistry.Create(All(baseRegistry.ModuleCategories), All(baseRegistry.ModuleTypes), [],
            All(baseRegistry.CommandDefinitions), dialogues: [scene]);
        using var original = DockCommandTests.CreateEngine();
        using var game = new SimulationEngine(registry);
        game.LoadScenario(original.CaptureSaveState());
        game.ReceiveDialogueCommand(new("start", DialogueAction.Start, "", 0, DialogueDefinitionId: "talk", ParticipantId: "SPC-0001"));
        var entry = game.CaptureSnapshotForTests().ActiveDialogue!;
        var speaker = new SceneSpeaker("A", "Captain", "Ann", "a.png");
        var framed = DialogueRuntime.Bind(entry, one, speaker);
        Assert.Equal("A", framed.Frame!.ParticipantId);
        Assert.Equal("2", framed.Frame.Choices.Single().NextNodeId);
        DialogueTests.Choose(game, "a", "first");
        Assert.Equal("1", DialogueTests.Choose(game, "b").ActiveDialogue!.CurrentNodeId);
        using var loaded = new SimulationEngine(registry);
        loaded.LoadScenario(ScenarioLoader.LoadFromJson(ScenarioLoader.Serialize(game.CaptureSaveState())));
        loaded.ReceiveDialogueCommand(new("stale", DialogueAction.Choose, entry.InstanceId, 0, "a"));
        loaded.ReceiveDialogueCommand(new("first", DialogueAction.Choose, entry.InstanceId, 2, "a"));
        Assert.Equal(2, loaded.CaptureSnapshotForTests().ActiveDialogue!.Revision);
        Assert.Equal("2", DialogueTests.Choose(loaded, "a").ActiveDialogue!.CurrentNodeId);
        var final = DialogueTests.Choose(loaded, "c").ActiveDialogue!;
        Assert.Equal("3", final.CurrentNodeId);
        DialogueCommand done = new("done", DialogueAction.Choose, final.InstanceId, 4, "d");
        loaded.ReceiveDialogueCommand(done);
        loaded.ReceiveDialogueCommand(done);
        var snapshot = loaded.CaptureSnapshotForTests();
        Assert.Null(snapshot.ActiveDialogue);
        Assert.Equal(1001, snapshot.PlayerCredits);
    }
}
