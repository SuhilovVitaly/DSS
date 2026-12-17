using DeepSpaceSaga.Client.Portraits.Packed;
using DeepSpaceSaga.Engine.Content;
using DeepSpaceSaga.Contracts;
using SkiaSharp;
using DeepSpaceSaga.Client.UI.Screens.Dialogue;
using System.Text.Json;

namespace DialogueEditor;

public sealed record Reply(string Label, string? Next);
public sealed record ScenePreview(string Name, string Portrait, string Background, string Text, Reply[] Answers)
{
    public byte[]? Comic { get; private init; }
    public string? Reply { get; private init; }
    public float[] AnswerTops { get; private init; } = [];
    public float AnswerHeight { get; private init; }
    public bool Overflow { get; private init; }
    public bool Sample { get; private init; }

    public static ScenePreview At(ScenarioWorkspace workspace, int scene, string node, string language, string? actor = null)
    {
        var frame = workspace.Scenes[scene]["nodes"]!.AsArray().Single(n => n!["nodeId"]!.ToString() == node)!;
        var cast = workspace.Scope.Manifest.Speakers;
        bool log = frame["comic"]?.ToString() == "log";
        var speaker = log ? new SceneSpeaker("ship-log", "ShipLog", "", "") : frame["speakerId"] is { } id ? cast.Single(s => s.Id == id.ToString())
            : actor != null ? cast.Single(s => s.Id == actor)
            : cast.Single(s => s.Role == frame["speakerRole"]!.ToString());
        string Line(string key) => (workspace.Locales[language][key]?.ToString() ?? key)
            .Replace("{lieutenant}", $"{LieutenantProfile.DefaultFirstName} {LieutenantProfile.DefaultLastName}", StringComparison.Ordinal);
        var result = new ScenePreview(speaker.Name, speaker.Portrait, frame["portraitBackground"]!.ToString(),
            Line(frame["textKey"]!.ToString()), frame["choices"]!.AsArray().Select(c =>
                new Reply(Line(c!["textKey"]!.ToString()), c["nextNodeId"]?.ToString())).ToArray());
        if (workspace.Scenes[scene]["dialogueId"]!.ToString() == "shuttle" && node == "identity") return result;
        string? reply = frame["listenerTextKey"] is { } key ? Line(key.ToString()) : null;
        var listener = frame["listenerId"] is { } second ? cast.Single(s => s.Id == second.ToString()) : null;
        string layout = frame["comic"]?.ToString() ?? "solo";
        string common = Path.Combine(workspace.Scope.ContentRoot, "Data", "Locale", language == "ru" ? "Russian.json" : "English.json");
        var locale = File.Exists(common) ? JsonSerializer.Deserialize<Dictionary<string, string>>(File.ReadAllText(common)) : null;
        string Caption(SceneSpeaker person)
        {
            string name = person.Name;
            if (person is { Role: "Captain", Name: "Marek Havel" } && workspace.Locales[language]["Dialogue.Name.Marek"] is { } marek)
                name = marek.ToString();
            if (person.Source == "neutral" || person is { Source: "player", Name: "Lieutenant" }) return Line("Aurora.Form.Rank");
            if (person.Source == "player") return name + " — " + Line("Aurora.Form.Rank");
            string? key = name switch { "Astrid Lind" => "Astrid", "Vera Lisova" => "Vera", "Dunkan Su" => "Dunkan", _ => null };
            if (key != null) name = locale?.GetValueOrDefault("Dialogue.Name." + key) ?? name;
            var duty = locale?.GetValueOrDefault("Dialogue.Duty." + person.Role);
            return duty == null ? name : name + " — " + duty;
        }
        SKBitmap Decode(string reference) => SKBitmap.Decode(Image(workspace, reference[6..]))
            ?? throw new InvalidDataException("Не удалось прочитать " + reference);
        using var background = Decode(result.Background);
        using var portrait = log || speaker.Source == "neutral" ? null : Decode(speaker.Portrait);
        using var other = listener == null ? null : Decode(listener.Portrait);
        var answers = result.Answers.Take(3).Select((answer, i) =>
            new ComicPanel.Answer(result.Answers.Length > 1 ? $"{i + 1}. {answer.Label}" : answer.Label)).ToArray();
        using var bitmap = new SKBitmap(ComicPanel.Width, ComicPanel.HeightFor(answers.Length));
        using var canvas = new SKCanvas(bitmap);
        var page = ComicPanel.Draw(canvas, bitmap.Width, bitmap.Height, layout, background,
            new(portrait, Caption(speaker), speaker.Role, speaker.Id),
            new(other, listener == null ? null : Caption(listener), listener?.Role, listener?.Id), result.Text, 0, answers,
            result.Answers.Length > 3 ? $"↕  1–3 / {result.Answers.Length}" : null, reply: reply, preview: true, backgroundId: result.Background);
        using var data = bitmap.Encode(SKEncodedImageFormat.Jpeg, 93);
        return result with
        {
            Comic = data.ToArray(),
            AnswerTops = answers.Select((_, i) => 100f * ComicPanel.Button(i, answers.Length).Top / bitmap.Height).ToArray(),
            AnswerHeight = 100f * ComicPanel.Button(0, 1).Height / bitmap.Height,
            Reply = reply,
            Overflow = page.Lines.Length > page.Count,
            Sample = speaker.Source is "player" or "prisoner" or "crew" || listener?.Source is "player" or "prisoner" or "crew"
        };
    }

    public static byte[] Image(ScenarioWorkspace workspace, string key)
    {
        var scope = workspace.Scope;
        string asset = scope.Manifest.Assets![key];
        if (!asset.StartsWith("shared:", StringComparison.Ordinal))
            return File.ReadAllBytes(ScenarioContent.Resolve(scope.Root, asset, key));
        string id = asset[7..];
        if (File.Exists(Path.Combine(scope.ContentRoot, id)))
            return File.ReadAllBytes(ScenarioContent.Resolve(scope.ContentRoot, id, key));
        var edition = PackedPortraitCatalog.EditionFor(id) ?? throw new InvalidDataException(id);
        using var bitmap = W10PortraitStore.For(scope.ContentRoot, edition)?.Decode(id) ?? throw new InvalidDataException(id);
        using var data = bitmap.Encode(SKEncodedImageFormat.Png, 100);
        return data.ToArray();
    }
}
