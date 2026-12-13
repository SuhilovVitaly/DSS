using System.Text.Json;
using System.Text.Json.Nodes;
using DeepSpaceSaga.Contracts;
using DeepSpaceSaga.Engine.Content;

namespace DeepSpaceSaga.Engine.Tests;

public sealed class Ep0050Us0001Tk0002LoadScopeTests
{
    [Fact]
    public void VerifyLoadScope()
    {
        using var pair = new ScenarioPair();
        foreach (string id in new[] { "a", "b" })
        {
            pair.Select(id);
            using var standard = EngineContentLoader.CreateEngineFromSettingsFile(pair.Settings);
            pair.Select(id == "a" ? "b" : "a");
            using var chosen = EngineContentLoader.CreateEngineFromScenarioFile(pair.Settings, pair.FileFor(id));
            foreach (var engine in new[] { standard, chosen })
            {
                engine.ReceiveDialogueCommand(ScenarioPair.Start);
                Assert.Equal(id, engine.CaptureSnapshotForTests().ActiveDialogue!.TextKey);
                Assert.Equal(id + "2", DialogueTests.Choose(engine, "continue").ActiveDialogue!.CurrentNodeId);
            }
        }
        pair.Select("a");
        using var active = EngineContentLoader.CreateEngineFromSettingsFile(pair.Settings);
        File.WriteAllText(pair.Manifest("b"), "{");
        Assert.Throws<ContentException>(() => EngineContentLoader.CreateEngineFromScenarioFile(pair.Settings, pair.FileFor("b")));
        active.ReceiveDialogueCommand(ScenarioPair.Start);
        Assert.Equal("a", active.CaptureSnapshotForTests().ActiveDialogue!.TextKey);
    }
}

internal sealed class ScenarioPair : IDisposable
{
    private readonly DirectoryInfo _root = Directory.CreateTempSubdirectory();
    private static readonly string Client = Path.Combine(TestPaths.Repository, "src", "DeepSpaceSaga.Client");
    public string Settings => Path.Combine(_root.FullName, "Settings.json");
    public string Folder(string id) => Path.Combine(_root.FullName, "Scenarios", id);
    public string FileFor(string id) => Path.Combine(Folder(id), "scenario.json");
    public string Manifest(string id) => Path.Combine(Folder(id), "ScenarioContent.json");
    public static DialogueCommand Start => new("start", DialogueAction.Start, "", 0,
        DialogueDefinitionId: "x", ParticipantId: "SPC-0001");

    public ScenarioPair()
    {
        foreach (string id in new[] { "a", "b" })
        {
            Directory.CreateDirectory(Folder(id));
            var source = Path.Combine(Client, "Scenarios", "PlayerShipOnly", "scenario.json");
            var world = JsonNode.Parse(File.ReadAllText(source))!;
            world["scenarioMetadata"]!["scenarioId"] = id;
            File.WriteAllText(FileFor(id), world.ToJsonString());
            foreach (string lang in new[] { "ru", "en" })
                File.WriteAllText(Path.Combine(Folder(id), lang + ".json"), JsonSerializer.Serialize(new Dictionary<string, string>
                { [id] = lang, [id + "2"] = lang + "2", ["continue"] = lang + " next" }));
            File.WriteAllText(Manifest(id), JsonSerializer.Serialize(new
            {
                schemaVersion = 1,
                scenarioId = id,
                storyVersion = 1,
                locales = new { ru = "ru.json", en = "en.json" },
                dialogues = new[] { "local.json" },
                quests = Array.Empty<string>()
            }));
            var next = id + "2";
            var choice = new DialogueChoice("continue", "continue", next, [], []);
            var entry = new DialogueNode("entry", "Captain", id, [choice]);
            var end = new DialogueNode(next, "Captain", next, []);
            var dialogue = new DialogueDefinition("x", "Test", "entry", true, [entry, end], true, []);
            File.WriteAllText(Path.Combine(Folder(id), "local.json"),
                JsonSerializer.Serialize(new { dialogues = new[] { dialogue } }, ScenarioContent.Options));
        }
        Select("a");
    }

    public void Select(string id)
    {
        var settings = JsonNode.Parse(File.ReadAllText(Path.Combine(Client, "Settings.json")))!;
        settings["defaultScenario"] = FileFor(id);
        var data = settings["typeData"]!.AsObject();
        foreach (var key in data.Select(x => x.Key).ToArray())
            data[key] = Path.Combine(Client, data[key]!.GetValue<string>());
        data["dialogues"] = "missing-global-dialogues";
        data["quests"] = "missing-global-quests";
        File.WriteAllText(Settings, settings.ToJsonString());
    }

    public void Dispose() => _root.Delete(true);
}
