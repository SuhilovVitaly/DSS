using System.Text.Json.Nodes;

namespace DialogueEditor;

public static class FrameInspector
{
    private static IEnumerable<string> Listeners(ScenarioWorkspace package, JsonObject node, int scene)
    {
        var cast = package.Scope.Manifest.Speakers;
        var speaker = cast.Single(s => node["speakerId"] is { } id ? s.Id == id.ToString() : s.Role == node["speakerRole"]!.ToString());
        string key = package.Scenes[scene]["dialogueId"]!.ToString();
        return cast.Where(s => s.Id != speaker.Id && speaker.Source != "neutral" && (s.Source switch
        {
            "prisoner" => key == "interrogation",
            "crew" => key is not ("security" or "shuttle"),
            "cast" or "player" => true,
            _ => false
        })).Select(s => s.Id);
    }

    internal static void Apply(ScenarioWorkspace package, JsonObject node, Edit edit)
    {
        var answers = node["choices"]!.AsArray();
        switch (edit.Op)
        {
            case "comic":
                if (edit.Value is not ("solo" or "duo" or "illustration" or "log"))
                    throw new InvalidDataException("Неизвестная композиция.");
                if (edit.Value == "log")
                {
                    node.Remove("speakerId");
                    node["speakerRole"] = "ShipLog";
                }
                else if (node["comic"]?.ToString() == "log")
                {
                    if (edit.Value != "solo") throw new InvalidDataException("Сначала выберите одного персонажа.");
                    node.Remove("speakerRole");
                    node["speakerId"] = package.Scope.Manifest.Speakers.First(s => s.Source is "cast" or "crew").Id;
                }
                if (edit.Value == "duo")
                {
                    var listener = Listeners(package, node, edit.Scene).FirstOrDefault()
                        ?? throw new InvalidDataException("Нет второго участника.");
                    node["listenerId"] = listener;
                }
                else
                {
                    node.Remove("listenerId");
                    node.Remove("listenerTextKey");
                }
                node["comic"] = edit.Value;
                break;
            case "listenerId":
                if (node["comic"]?.ToString() != "duo" || !Listeners(package, node, edit.Scene).Contains(edit.Value))
                    throw new InvalidDataException("Второй участник недоступен.");
                node["listenerId"] = edit.Value;
                break;
            case "speakerId":
            case "speakerRole":
                if (package.Scope.Manifest.Speakers.Count(s => (edit.Op == "speakerId" ? s.Id : s.Role) == edit.Value) != 1)
                    throw new InvalidDataException("Участник отсутствует или выбран неоднозначно.");
                node.Remove(edit.Op == "speakerRole" ? "speakerId" : "speakerRole");
                node[edit.Op] = edit.Value;
                if (node["listenerId"] is { } current && !Listeners(package, node, edit.Scene).Contains(current.ToString()))
                {
                    node.Remove("listenerId");
                    node.Remove("comic");
                    node.Remove("listenerTextKey");
                }
                break;
            case "background":
                if (!package.Assets.Contains(edit.Value)) throw new InvalidDataException("Фон недоступен.");
                node["portraitBackground"] = "asset:" + edit.Value;
                break;
            case "addReply":
                if (node["listenerId"] == null || node["listenerTextKey"] != null)
                    throw new InvalidDataException("Выберите второго участника без реплики.");
                string key = "line-" + Guid.NewGuid().ToString("N");
                node["listenerTextKey"] = key;
                foreach (var pair in package.Locales) pair.Value[key] = pair.Key == "ru" ? "Ответ собеседника" : "Reply";
                break;
            case "removeReply":
                node.Remove("listenerTextKey");
                break;
            case "reply":
                package.Locales[edit.Language][node["listenerTextKey"]!.ToString()] = edit.Value;
                break;
            case "line":
            case "answer":
                var record = edit.Op == "line" ? node : answers[edit.Index]!;
                package.Locales[edit.Language][record["textKey"]!.ToString()] = edit.Value;
                break;
            case "append":
                string id = "reply-" + Guid.NewGuid().ToString("N");
                answers.Add(new JsonObject { ["choiceId"] = id, ["textKey"] = id, ["endsScene"] = true });
                foreach (var (language, locale) in package.Locales) locale[id] = language == "ru" ? "Ответ" : "Answer";
                break;
            case "remove":
                answers.RemoveAt(edit.Index);
                break;
            case "up":
            case "down":
                int target = edit.Index + (edit.Op == "up" ? -1 : 1);
                if (target < 0 || target >= answers.Count) return;
                var answer = answers[edit.Index];
                answers.RemoveAt(edit.Index);
                answers.Insert(target, answer);
                break;
            default: throw new InvalidDataException("Неизвестная операция.");
        }
    }
}
