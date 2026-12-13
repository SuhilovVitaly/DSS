using System.Text.Json;
using DeepSpaceSaga.Engine.Content;

namespace DeepSpaceSaga.Engine.Tests;

public sealed class Ep0050Us0001Tk0001ManifestTests
{
    [Fact]
    public void VerifyManifest()
    {
        var root = Directory.CreateTempSubdirectory();
        try
        {
            ScenarioContent? Read(string id, params string[] files)
            {
                var dir = root.CreateSubdirectory(id).FullName;
                foreach (string lang in new[] { "ru", "en" })
                    File.WriteAllText(Path.Combine(dir, lang + ".json"), JsonSerializer.Serialize(new Dictionary<string, string>
                    { [id] = lang, [id + "2"] = lang + "2", ["continue"] = lang + " next" }));
                File.WriteAllText(Path.Combine(dir, "ScenarioContent.json"), JsonSerializer.Serialize(new
                {
                    schemaVersion = 1,
                    scenarioId = id,
                    storyVersion = 1,
                    locales = new { ru = "ru.json", en = "en.json" },
                    dialogues = files,
                    quests = Array.Empty<string>()
                }));
                File.WriteAllText(Path.Combine(dir, "x.json"), JsonSerializer.Serialize(new
                {
                    dialogues = new[] { new { dialogueId = "x", entryNodeId = "start",
                        nodes = new[] { new { nodeId = "start", textKey = id, choices = Array.Empty<string>() } } } }
                }));
                return ScenarioContent.Load(Path.Combine(dir, "scenario.json"), id);
            }
            foreach (string id in new[] { "a", "b" })
                Assert.Equal(id, Assert.Single(Read(id, "x.json")!.Dialogues).Node("start").TextKey);
            Assert.Empty(Read("empty")!.Dialogues);
            Assert.Throws<ContentException>(() => Read("a", "x.json", "x.json"));
            foreach (string bad in new[] { "../b/x.json", "missing.json", Path.Combine(root.FullName, "a", "x.json"), "" })
                Assert.Contains("dialogues", Assert.Throws<ContentException>(() => Read("a", bad)).Message);
            Assert.Contains("scenarioId", Assert.Throws<ContentException>(() =>
                ScenarioContent.Load(Path.Combine(root.FullName, "a", "scenario.json"), "A")).Message);
        }
        finally { root.Delete(true); }
    }
}
