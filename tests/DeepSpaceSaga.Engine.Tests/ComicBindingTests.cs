using DeepSpaceSaga.Engine.Content;
using DeepSpaceSaga.Engine.Dialogue;
using DeepSpaceSaga.Engine.Scenario;

namespace DeepSpaceSaga.Engine.Tests;

public sealed class ComicBindingTests
{
    [Fact]
    public void FormerSurveyResumesAtLogWithoutAdvancingOrAcceptingAnAlteredFrame()
    {
        using var engine = ChapterFlow.Start();
        var save = engine.CaptureSaveState();
        var state = save.GameState.DialogueState!;
        var crew = engine.CaptureSnapshot().CarrierOperations!.Crew.Single(c => c.DialogueDuty == "Navigator");
        var retired = DialogueRuntime.Bind(state.ActiveDialogue! with { Revision = 1 },
            new("survey", "Navigator", "Aurora.passage.survey", [new("protocol", "Aurora.passage.survey.protocol", "beacon")], "asset:survey"),
            new(crew.Id, "Navigator", crew.DisplayName, crew.PortraitAssetId!, "crew"));
        ScenarioFile With(DeepSpaceSaga.Contracts.DialogueState active) =>
            save with { GameState = save.GameState with { DialogueState = state with { ActiveDialogue = active } } };
        Assert.Throws<ScenarioException>(() => engine.LoadScenario(With(retired with { TextKey = "wrong" }), true));
        engine.LoadScenario(With(retired), true);
        var resumed = engine.CaptureSnapshot().ActiveDialogue!;
        Assert.Equal("ShipLog", resumed.SpeakerRole);
        Assert.Equal(retired.InstanceId, resumed.InstanceId);
        Assert.Null(engine.CaptureSaveState().GameState.DemoCampaign!.Passage);
        ChapterFlow.Ready(engine);
    }

    [Fact]
    public void ChapterBindsBySceneAndNodeAndRejectsInvalidPairs()
    {
        string file = Path.Combine(TestPaths.Repository, "src/DeepSpaceSaga.Client/Scenarios/AuroraV2/scenario.json");
        var scope = ScenarioContent.Load(file, "aurora")!;
        var scene = scope.Dialogues.Single(s => s.DialogueId == "ambush");
        var call = scene.Node("call");
        Assert.Equal("Captain", scope.Comics[("ambush", "call")].Listener!.Role);
        Assert.Equal("illustration", scope.Comics[("ambush", "trail")].Layout);
        Assert.Equal("log", scope.Comics[("passage", "bridge")].Layout);
        Assert.Equal("prisoner", scope.Comics[("interrogation", "question")].Listener!.Source);
        foreach (var bad in new[] { call with { Comic = "unknown" }, call with { Comic = "solo" },
            call with { ListenerId = null }, call with { ListenerId = "missing" },
            call with { ListenerId = "CHR-PLAYER-ENGINEER" }, call with { ListenerId = "auxiliary" } })
            Assert.Contains("ambush/call", Assert.Throws<ContentException>(() => scope.ReadShot(scene, bad)).Message);
    }
}
