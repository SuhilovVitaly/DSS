using System.Text.Json.Nodes;

namespace DialogueEditor;

public sealed record Edit(int Scene, string Node, string Op, int Index = 0, string Value = "", string Language = "ru");

public sealed class DialogueGraph(ScenarioWorkspace workspace)
{
    private sealed record Translation(string Language, string Key, JsonNode? Previous);
    private readonly Stack<(JsonObject Scene, JsonArray Nodes, string Selected, Translation[] Changes)> _undo = new();
    public string Apply(Edit edit)
    {
        var scene = workspace.Scenes[edit.Scene];
        var nodes = scene["nodes"]!.AsArray();
        var node = nodes.Single(n => n!["nodeId"]!.ToString() == edit.Node)!;
        if (edit.Op == "undo")
        {
            if (!_undo.TryPeek(out var before) || before.Scene != scene) throw new InvalidOperationException("Нет изменений этой сцены.");
            _undo.Pop();
            scene["nodes"] = before.Nodes;
            // Scene creation is independent of this stack. Only roll back keys owned by the edit.
            foreach (var (language, key, previous) in before.Changes)
            {
                var locale = workspace.Locales[language];
                if (previous == null) locale.Remove(key);
                else locale[key] = previous.DeepClone();
            }
            return before.Selected;
        }
        var copy = nodes.DeepClone().AsArray();
        var textCopy = workspace.Locales.ToDictionary(p => p.Key, p => p.Value.ToDictionary());
        string selected = edit.Node;
        switch (edit.Op)
        {
            case "add":
                int i = 1;
                while (nodes.Any(n => n!["nodeId"]!.ToString() == i.ToString("D2"))) i++;
                selected = i.ToString("D2");
                var added = node.DeepClone().AsObject();
                string key = scene["dialogueId"] + "." + Guid.NewGuid().ToString("N");
                added["nodeId"] = selected;
                added["textKey"] = key;
                added.Remove("listenerTextKey");
                added["choices"] = new JsonArray(new JsonObject { ["choiceId"] = "end-" + selected, ["textKey"] = key + ".end", ["endsScene"] = true });
                foreach (var (language, text) in workspace.Locales)
                {
                    text[key] = added["comic"]?.ToString() == "log"
                        ? language == "ru" ? "Бортовой журнал\nДата и время\nНовая запись" : "Ship’s log\nDate and time\nNew entry"
                        : language == "ru" ? "Новая реплика" : "New line";
                    text[key + ".end"] = language == "ru" ? "Завершить" : "Finish";
                }
                nodes.Add(added);
                break;
            case "delete":
                selected = scene["entryNodeId"]!.ToString();
                if (edit.Node == selected) throw new InvalidOperationException("Входной экран нельзя удалить.");
                nodes.Remove(node);
                break;
            case "target":
                var answer = node["choices"]![edit.Index]!.AsObject();
                if (edit.Value == "") { answer.Remove("nextNodeId"); answer["endsScene"] = true; }
                else { answer.Remove("endsScene"); answer["nextNodeId"] = edit.Value; }
                break;
            default: FrameInspector.Apply(workspace, node.AsObject(), edit); break;
        }
        var changed = workspace.Locales.SelectMany(pair => pair.Value
            .Where(p => !JsonNode.DeepEquals(p.Value, textCopy[pair.Key].GetValueOrDefault(p.Key)))
            .Select(p => new Translation(pair.Key, p.Key, textCopy[pair.Key].GetValueOrDefault(p.Key)))).ToArray();
        _undo.Push((scene, copy, edit.Node, changed));
        return selected;
    }

    public static bool Dangling(JsonObject scene, string target) =>
        !scene["nodes"]!.AsArray().Any(n => n!["nodeId"]!.ToString() == target);
}
