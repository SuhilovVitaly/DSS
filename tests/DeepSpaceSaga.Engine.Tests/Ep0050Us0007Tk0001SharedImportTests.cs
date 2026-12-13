using System.Text.Json;
using DeepSpaceSaga.Engine.Content;

namespace DeepSpaceSaga.Engine.Tests;

public sealed class Ep0050Us0007Tk0001SharedImportTests
{
    [Fact]
    public void VerifySharedImport()
    {
        using var pair = new ScenarioPair();
        var folder = Directory.CreateDirectory(Path.Combine(pair.Folder("_Shared"), "Dialogues"));
        File.Copy(Path.Combine(pair.Folder("a"), "local.json"), Path.Combine(folder.FullName, "contact.json"));
        ScenarioContent Load(params string[] imports)
        {
            File.WriteAllText(pair.Manifest("a"), JsonSerializer.Serialize(new
            {
                schemaVersion = 1,
                scenarioId = "a",
                storyVersion = 1,
                locales = new { ru = "ru.json", en = "en.json" },
                dialogues = imports,
                quests = Array.Empty<string>()
            }));
            return ScenarioContent.Load(pair.FileFor("a"), "a")!;
        }
        Assert.Empty(Load().Dialogues);
        const string shared = "shared:Dialogues/contact.json";
        Assert.Equal("x", Assert.Single(Load(shared).Dialogues).DialogueId);
        Assert.Throws<ContentException>(() => Load("local.json", shared));
        foreach (string invalid in new[] { "../Demo/local.json", "shared:Dialogues/../../Demo/local.json",
            "shared:Quests/other.json", "shared:shared:Dialogues/contact.json" })
            Assert.Throws<ContentException>(() => Load(invalid));
        string root = SaveFixturesTests.ClientRoot;
        var registry = EngineContentLoader.LoadFromSettingsFile(Path.Combine(root, "Settings.json")).Registry;
        Assert.True(registry.Dialogues.Contains("dialogue.station-docking"));
        Assert.False(registry.Quests.Contains("quest.station-arrival"));
        var demo = EngineContentLoader.LoadFromSettingsFile(Path.Combine(root, "Settings.Public.json")).Registry;
        Assert.True(demo.Dialogues.Contains("dialogue.station-docking"));
        Assert.True(demo.Quests.Contains("quest.station-arrival"));
    }
}
