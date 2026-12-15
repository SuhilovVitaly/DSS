using DeepSpaceSaga.Engine.Content;

namespace DeepSpaceSaga.Engine.Tests;

public sealed class ComicBindingTests
{
    [Fact]
    public void ChapterBindsBySceneAndNodeAndRejectsInvalidPairs()
    {
        string file = Path.Combine(TestPaths.Repository, "src/DeepSpaceSaga.Client/Scenarios/AuroraV2/scenario.json");
        var scope = ScenarioContent.Load(file, "aurora")!;
        var scene = scope.Dialogues.Single(s => s.DialogueId == "ambush");
        var call = scene.Node("call");
        Assert.Equal("Navigator", scope.Comics[("ambush", "call")].Listener!.Role);
        Assert.Equal("illustration", scope.Comics[("ambush", "trail")].Layout);
        Assert.Equal("solo", scope.Comics[("passage", "bridge")].Layout);
        Assert.Equal("prisoner", scope.Comics[("interrogation", "question")].Listener!.Source);
        foreach (var bad in new[] { call with { Comic = "unknown" }, call with { Comic = "solo" },
            call with { ListenerId = null }, call with { ListenerId = "missing" },
            call with { ListenerId = call.SpeakerId }, call with { ListenerId = "auxiliary" } })
            Assert.Contains("ambush/call", Assert.Throws<ContentException>(() => scope.ReadShot(scene, bad)).Message);
    }
}
