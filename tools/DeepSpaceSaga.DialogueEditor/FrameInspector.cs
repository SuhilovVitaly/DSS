using System.Text.Json.Nodes;

namespace DialogueEditor;

public static class FrameInspector
{
    internal static void Apply(ScenarioWorkspace package, JsonObject node, Edit edit)
    {
        var answers = node["choices"]!.AsArray();
        switch (edit.Op)
        {
            case "speakerId":
            case "speakerRole":
                if (package.Scope.Manifest.Speakers.Count(s => (edit.Op == "speakerId" ? s.Id : s.Role) == edit.Value) != 1)
                    throw new InvalidDataException("Участник отсутствует или выбран неоднозначно.");
                node.Remove(edit.Op == "speakerRole" ? "speakerId" : "speakerRole");
                node[edit.Op] = edit.Value;
                break;
            case "background":
                if (!package.Assets.Contains(edit.Value)) throw new InvalidDataException("Фон недоступен.");
                node["portraitBackground"] = "asset:" + edit.Value;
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
