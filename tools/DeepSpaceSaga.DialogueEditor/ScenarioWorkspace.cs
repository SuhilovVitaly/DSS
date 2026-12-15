using System.Text.Json.Nodes;
using DeepSpaceSaga.Engine.Content;

namespace DialogueEditor;

public sealed class ScenarioWorkspace
{
    internal Dictionary<string, byte[]> Originals { get; } = new(StringComparer.OrdinalIgnoreCase);
    internal string Root { get; }
    internal ScenarioContent Scope { get; }
    internal JsonObject Manifest { get; }
    internal Dictionary<string, JsonObject> Files { get; } = new(StringComparer.OrdinalIgnoreCase);
    public Dictionary<string, JsonObject> Locales { get; }
    public List<JsonObject> Scenes { get; } = [];
    public List<string> Services { get; } = [];
    public string[] BoundChoices => Scope.Graph!.Nodes.Where(n => n.Guard?.Type == "choice")
        .Select(n => n.Guard!.Get("dialogueId") + "/" + n.Guard.Get("choiceId")).ToArray();
    public string[] Assets => Scope.Manifest.Assets!.Keys.ToArray();
    public object Speakers => Scope.Manifest.Speakers;

    public ScenarioWorkspace(string directory)
    {
        Root = Path.TrimEndingDirectorySeparator(Path.GetFullPath(directory));
        PackageWriter.Recover(Root);
        string file = ScenarioContent.Resolve(Root, "scenario.json", "scenario");
        var id = JsonNode.Parse(File.ReadAllText(file))!["scenarioMetadata"]!["scenarioId"]!.GetValue<string>();
        Scope = ScenarioContent.Load(file, id) ?? throw new InvalidDataException("Нет пакета сценария.");
        if (!Scope.HasFrames || Scope.Manifest.Speakers.IsDefaultOrEmpty || Scope.Manifest.Assets == null)
            throw new InvalidDataException("Нужен пакет с кадрами и участниками Aurora v2.");
        JsonObject Read(string name)
        {
            byte[] bytes = File.ReadAllBytes(ScenarioContent.Resolve(Root, name, name));
            Originals.Add(name, bytes);
            var obj = JsonNode.Parse(System.Text.Encoding.UTF8.GetString(bytes).TrimStart('\uFEFF'))!.AsObject();
            Files.Add(name, obj);
            return obj;
        }
        Manifest = Read("ScenarioContent.json");
        Originals.Add(Scope.Manifest.Story!, File.ReadAllBytes(ScenarioContent.Resolve(Root, Scope.Manifest.Story!, "story")));
        Locales = Scope.Manifest.Locales!.ToDictionary(p => p.Key, p => Read(p.Value));
        foreach (var name in Scope.Manifest.Dialogues)
        {
            if (name.StartsWith("shared:", StringComparison.Ordinal)) { Services.Add(name); continue; }
            foreach (var item in Read(name)["dialogues"]!.AsArray())
            {
                string key = item!["dialogueId"]!.GetValue<string>();
                if (key == Scope.Manifest.DockRequested || key == Scope.Manifest.SensorContact ||
                    id == "aurora" && Scope.Manifest.StoryVersion == 2 && key is "buyers" or "collector")
                    Services.Add(key);
                else Scenes.Add(item.AsObject());
            }
        }
    }

    public JsonObject Create(string title)
    {
        if (string.IsNullOrWhiteSpace(title)) throw new InvalidDataException("Введите название сцены.");
        string id = "scene-" + Guid.NewGuid().ToString("N");
        string name = $"Dialogues/{id}.json";
        var speaker = Scope.Manifest.Speakers.First(s => s.Source is "cast" or "crew");
        var node = new JsonObject
        {
            ["nodeId"] = "01",
            ["speakerId"] = speaker.Id,
            ["textKey"] = id + ".01",
            ["portraitBackground"] = Scenes[0]["nodes"]![0]!["portraitBackground"]!.DeepClone(),
            ["choices"] = new JsonArray(new JsonObject { ["choiceId"] = "close", ["textKey"] = id + ".end", ["endsScene"] = true })
        };
        var scene = new JsonObject
        {
            ["dialogueId"] = id,
            ["displayName"] = title.Trim(),
            ["entryNodeId"] = "01",
            ["canAbort"] = false,
            ["nodes"] = new JsonArray(node)
        };
        foreach (var (lang, locale) in Locales)
        {
            locale[id + ".01"] = title.Trim();
            locale[id + ".end"] = lang == "ru" ? "Завершить" : "Finish";
        }
        Manifest["dialogues"]!.AsArray().Add(name);
        Files.Add(name, new JsonObject { ["dialogues"] = new JsonArray(scene) });
        Scenes.Add(scene);
        return scene;
    }
}
