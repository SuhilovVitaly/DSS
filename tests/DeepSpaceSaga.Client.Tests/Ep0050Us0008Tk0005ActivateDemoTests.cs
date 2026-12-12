using DeepSpaceSaga.Engine.Content;

namespace DeepSpaceSaga.Client.Tests;

public sealed class Ep0050Us0008Tk0005ActivateDemoTests
{
    [Fact]
    public void VerifyActivateDemo()
    {
        string root = AppContext.BaseDirectory;
        string settings = Path.Combine(root, "Settings.json");
        var data = DemoContentProbe.Read(settings).GetProperty("typeData");
        foreach (string kind in new[] { "Dialogues", "Quests" })
        {
            Assert.False(data.TryGetProperty(kind.ToLowerInvariant(), out _));
            Assert.False(Directory.Exists(Path.Combine(root, "Data", kind)));
        }
        string path = Path.Combine(root, "Scenarios/Demo/scenario.json");
        var demo = ScenarioContent.Load(path, "demo")!;
        var ids = demo.Dialogues.Select(d => d.DialogueId).ToHashSet(StringComparer.Ordinal);
        Assert.Equal(11, ids.Count);
        Assert.Equal(3, demo.Quests.Length);
        var captain = DemoContentProbe.Read(Path.Combine(root, "Data/Demo/encounters.json")).GetProperty("captain");
        Assert.Contains(captain.GetProperty("dialogueId").GetString()!, ids);
        foreach (var quest in demo.Quests)
        {
            if (quest.StoryRoutes != null)
                foreach (var route in quest.StoryRoutes.Values) Assert.Contains(route.BriefingDialogueId, ids);
            if (quest.RadioCalls != null)
                foreach (var call in quest.RadioCalls.Values) Assert.Contains(call.DialogueId, ids);
        }
        using var engine = EngineContentLoader.CreateEngineFromScenarioFile(settings, path);
        Assert.Equal("dialogue.demo-opening-ambush", engine.CaptureSnapshot().ActiveDialogue!.DialogueDefinitionId);
    }
}
