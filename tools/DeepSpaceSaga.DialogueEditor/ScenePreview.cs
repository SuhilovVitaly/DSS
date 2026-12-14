using DeepSpaceSaga.Client.Portraits.Packed;
using DeepSpaceSaga.Engine.Content;
using SkiaSharp;

namespace DialogueEditor;

public sealed record Reply(string Label, string? Next);
public sealed record ScenePreview(string Name, string Portrait, string Background, string Text, Reply[] Answers)
{
    public static ScenePreview At(ScenarioWorkspace workspace, int scene, string node, string language, string? actor = null)
    {
        var frame = workspace.Scenes[scene]["nodes"]!.AsArray().Single(n => n!["nodeId"]!.ToString() == node)!;
        var cast = workspace.Scope.Manifest.Speakers;
        var speaker = frame["speakerId"] is { } id ? cast.Single(s => s.Id == id.ToString())
            : actor != null ? cast.Single(s => s.Id == actor)
            : cast.Single(s => s.Role == frame["speakerRole"]!.ToString());
        string Line(string key) => workspace.Locales[language][key]?.ToString() ?? key;
        return new(speaker.Name, speaker.Portrait, frame["portraitBackground"]!.ToString(),
            Line(frame["textKey"]!.ToString()), frame["choices"]!.AsArray().Select(c =>
                new Reply(Line(c!["textKey"]!.ToString()), c["nextNodeId"]?.ToString())).ToArray());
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
        using var bitmap = W10PortraitStore.For(scope.ContentRoot)!.Decode(id);
        using var data = bitmap.Encode(SKEncodedImageFormat.Png, 100);
        return data.ToArray();
    }
}
