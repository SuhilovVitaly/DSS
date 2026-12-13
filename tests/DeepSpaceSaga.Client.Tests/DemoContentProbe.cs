using System.Text.Json;

namespace DeepSpaceSaga.Client.Tests;

internal static class DemoContentProbe
{
    internal static IDisposable UseLanguage(string language)
    {
        var path = Path.Combine(AppContext.BaseDirectory, "Scenarios/Demo/scenario.json");
        var package = Engine.Content.ScenarioContent.Load(path, "demo")!;
        return Localization.UseLocaleForTests(language, language == "Russian" ? package.Russian : package.English);
    }

    internal static ScenarioResources Resources()
    {
        string root = AppContext.BaseDirectory;
        using var engine = Engine.SimulationEngine.CreateFromScenarioFile(Path.Combine(root, "Settings.json"),
            Path.Combine(root, "Scenarios/Demo/scenario.json"));
        return new(engine.CaptureScenarioResources()!);
    }

    internal static JsonElement Read(string path)
    {
        using var document = JsonDocument.Parse(File.ReadAllText(path));
        return document.RootElement.Clone();
    }

    internal static JsonElement Find(IEnumerable<JsonElement> items, string field, string id) =>
        items.Single(item => item.GetProperty(field).GetString() == id);

    internal static JsonElement Dialogue(string id, string? root = null) =>
        Find(Definitions(root ?? AppContext.BaseDirectory, "Dialogues"), "dialogueId", id);

    internal static JsonElement Quest(string id, string? root = null) =>
        Find(Definitions(root ?? AppContext.BaseDirectory, "Quests"), "questId", id);

    private static IEnumerable<JsonElement> Definitions(string root, string kind)
    {
        string demo = Path.Combine(root, "Scenarios", "Demo");
        string manifest = Path.Combine(demo, "ScenarioContent.json");
        string field = kind.ToLowerInvariant();
        var files = Read(manifest).GetProperty(field).EnumerateArray().Select(x => x.GetString()!)
            .Where(name => !name.StartsWith("shared:", StringComparison.Ordinal)).Select(name => Path.Combine(demo, name));
        return files.SelectMany(file => Read(file).GetProperty(field).EnumerateArray());
    }

    internal static string Text(string language, string key, string? root = null)
    {
        root ??= AppContext.BaseDirectory;
        string demo = Path.Combine(root, "Scenarios", "Demo");
        string manifest = Path.Combine(demo, "ScenarioContent.json");
        if (File.Exists(manifest) && Read(manifest).TryGetProperty("locales", out var locales))
        {
            string name = locales.GetProperty(language == "Russian" ? "ru" : "en").GetString()!;
            if (Read(Path.Combine(demo, name)).TryGetProperty(key, out var local)) return local.GetString()!;
        }
        return Read(Path.Combine(root, "Data", "Locale", language + ".json")).GetProperty(key).GetString()!;
    }
}
