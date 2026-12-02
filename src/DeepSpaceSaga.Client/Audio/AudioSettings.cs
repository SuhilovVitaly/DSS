using System.Text.Json;
using System.Text.Json.Nodes;

namespace DeepSpaceSaga.Client.Audio;

internal static class AudioSettings
{
    internal static DemoAudioMixer.Levels Read(string path)
    {
        var defaults = new DemoAudioMixer.Levels();
        try
        {
            var audio = JsonNode.Parse(File.ReadAllText(path))?["gameSettings"]?["audio"] as JsonObject;
            double Level(string name, double fallback) => audio?[name] is JsonValue v && v.TryGetValue<double>(out var n) && double.IsFinite(n) && n is >= 0 and <= 1 ? n : fallback;
            return new(Level("master", defaults.Master), Level("music", defaults.Music), Level("effects", defaults.Effects),
                audio?["mute"] is JsonValue mute && mute.TryGetValue<bool>(out var muted) && muted);
        }
        catch (Exception e) when (e is IOException or JsonException or InvalidOperationException or UnauthorizedAccessException) { return defaults; }
    }

    internal static bool Write(string path, DemoAudioMixer.Levels levels)
    {
        string? temporary = null;
        try
        {
            if (new[] { levels.Master, levels.Music, levels.Effects }.Any(n => !double.IsFinite(n) || n is < 0 or > 1)) return false;
            var root = File.Exists(path) ? JsonNode.Parse(File.ReadAllText(path)) as JsonObject : new JsonObject();
            if (root is null) return false;
            var game = root["gameSettings"] ??= new JsonObject();
            if (game is not JsonObject) return false;
            var audio = game["audio"] ??= new JsonObject();
            if (audio is not JsonObject) return false;
            audio["master"] = levels.Master; audio["music"] = levels.Music;
            audio["effects"] = levels.Effects; audio["mute"] = levels.Mute;
            temporary = path + "." + Guid.NewGuid().ToString("N") + ".tmp";
            using (var f = new FileStream(temporary, FileMode.CreateNew, FileAccess.Write, FileShare.None))
            {
                using var writer = new Utf8JsonWriter(f, new() { Indented = true });
                root.WriteTo(writer); writer.Flush(); f.Flush(true);
            }
            File.Move(temporary, path, true);
            temporary = null;
            return true;
        }
        catch (Exception e) when (e is IOException or JsonException or InvalidOperationException or UnauthorizedAccessException) { return false; }
        finally { if (temporary is not null) { try { File.Delete(temporary); } catch (IOException) { } catch (UnauthorizedAccessException) { } } }
    }
}
