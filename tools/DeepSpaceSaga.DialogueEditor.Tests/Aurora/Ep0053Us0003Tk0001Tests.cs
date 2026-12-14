using DialogueEditor;
using System.Text.Json;

namespace DeepSpaceSaga.DialogueEditor.Tests;

public sealed class Ep0053Us0003Tk0001Tests
{
    [Fact]
    public void ProjectAcceptance()
    {
        using var fixture = new EditorFixture();
        var workspace = fixture.Open();
        Assert.Equal(5, workspace.Scenes.Count);
        Assert.Single(workspace.Services);
        Assert.Equal(2, workspace.Locales.Count);
        var added = workspace.Create("Встреча");
        Assert.Equal("01", added["entryNodeId"]!.GetValue<string>());
        Assert.NotEqual(added["dialogueId"]!.ToString(), workspace.Create("Встреча")["dialogueId"]!.ToString());
        Assert.Equal(7, workspace.Scenes.Count);
        Assert.Equal(5, fixture.Open().Scenes.Count);
    }
}

internal sealed class EditorFixture : IDisposable
{
    private readonly DirectoryInfo _temp = Directory.CreateTempSubdirectory();
    public string Root { get; }

    public EditorFixture()
    {
        Root = _temp.CreateSubdirectory("Scenarios/AuroraV2").FullName;
        Directory.CreateDirectory(Path.Combine(Root, "Dialogues"));
        void Write(string file, object value) => File.WriteAllText(Path.Combine(Root, file), JsonSerializer.Serialize(value));
        Write("scenario.json", new { scenarioMetadata = new { scenarioId = "aurora" } });
        Write("ScenarioContent.json", new
        {
            schemaVersion = 1,
            scenarioId = "aurora",
            storyVersion = 2,
            dialogues = new[] { "Dialogues/test.json" },
            dockRequested = "demo6",
            quests = Array.Empty<string>(),
            story = "story.json",
            capabilities = new[] { "opening", "staticSingleStation", "chapterOne" },
            speakers = new[] { new { id = "ann", role = "Captain", name = "Ann", portrait = "asset:pic" } },
            assets = new { pic = "test.png" },
            locales = new { ru = "ru.json", en = "en.json" }
        });
        File.WriteAllBytes(Path.Combine(Root, "test.png"), Convert.FromBase64String(
            "iVBORw0KGgoAAAANSUhEUgAAAAEAAAABCAQAAAC1HAwCAAAAC0lEQVR42mNk+A8AAQUBAScY42YAAAAASUVORK5CYII="));
        Write("story.json", new { entry = "start", nodes = new[] { new { id = "start", when = "start", actions = Array.Empty<string>() } } });
        Write("Dialogues/test.json", new
        {
            dialogues = Enumerable.Range(1, 6).Select(i => new
            {
                dialogueId = "demo" + i,
                displayName = "Сцена " + i,
                entryNodeId = "01",
                nodes = new[] { new { nodeId = "01", speakerRole = "Captain", textKey = "line" + i, portraitBackground = "asset:pic",
                    choices = new[] { new { choiceId = "end", textKey = "exit" + i, endsScene = true } } } }
            })
        });
        foreach (string lang in new[] { "ru", "en" })
        {
            var text = new Dictionary<string, string> { ["Aurora.Target"] = "Target", ["Aurora.Station"] = "Station" };
            for (int i = 1; i <= 6; i++) { text["line" + i] = lang + i; text["exit" + i] = "Exit"; }
            Write(lang + ".json", text);
        }
    }
    public ScenarioWorkspace Open() => new(Root);
    public void Dispose() => _temp.Delete(true);
}
