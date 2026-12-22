using System.Text.Json;
using System.Text.RegularExpressions;
using DeepSpaceSaga.Client.UI.Controls;
using DeepSpaceSaga.Contracts;
using DeepSpaceSaga.Engine.Content;

namespace DeepSpaceSaga.Client.Tests.Demo;

public sealed class DemoEp0040Us0005Tk0001Tests
{
    private static Dictionary<string, string> ReadLocale(string language)
    {
        using var doc = JsonDocument.Parse(File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "Data", "Locale", language + ".json")));
        return doc.RootElement.EnumerateObject().ToDictionary(p => p.Name, p => p.Value.GetString()!, StringComparer.Ordinal);
    }

    [Fact]
    public void ShippedDictionariesMatchAndAllStoryAndGuidanceKeysResolve()
    {
        var en = ReadLocale("English");
        var ru = ReadLocale("Russian");
        var scenarios = Path.Combine(AppContext.BaseDirectory, "Scenarios");
        var demo = ScenarioContent.Load(Path.Combine(scenarios, "Demo", "scenario.json"), "demo");
        Assert.NotNull(demo);
        Assert.Equal(en.Keys.Order(), ru.Keys.Order());
        Assert.Equal(demo.English.Keys.Order(), demo.Russian.Keys.Order());
        foreach (var (key, text) in demo.English)
        {
            en.Add(key, text);
            ru.Add(key, demo.Russian[key]);
        }
        foreach (var (key, value) in en)
        {
            Assert.False(string.IsNullOrWhiteSpace(value) || string.IsNullOrWhiteSpace(ru[key]), key);
            static string[] Arguments(string text) => Regex.Matches(text, @"(?<!\{)\{(\d+)(?:[^{}]*)\}(?!\})")
                .Select(m => m.Groups[1].Value).Distinct().Order().ToArray();
            Assert.True(Arguments(value).SequenceEqual(Arguments(ru[key])), key);
        }
        static IEnumerable<string> Keys(JsonElement element)
        {
            if (element.ValueKind == JsonValueKind.Array)
                foreach (var item in element.EnumerateArray()) foreach (string id in Keys(item)) yield return id;
            if (element.ValueKind != JsonValueKind.Object) yield break;
            foreach (var property in element.EnumerateObject())
            {
                if (property.Name.EndsWith("TextKey", StringComparison.OrdinalIgnoreCase) && property.Value.ValueKind == JsonValueKind.String)
                    yield return property.Value.GetString()!;
                else foreach (var id in Keys(property.Value)) yield return id;
            }
        }
        var common = Directory.GetFiles(Path.Combine(AppContext.BaseDirectory, "Data", "Demo"), "*.json", SearchOption.AllDirectories);
        Assert.NotEmpty(common);
        Assert.NotEmpty(demo.Manifest.Dialogues);
        Assert.NotEmpty(demo.Manifest.Quests);
        var imports = demo.Manifest.Dialogues.Concat(demo.Manifest.Quests).Select(name =>
            name.StartsWith("shared:", StringComparison.Ordinal)
                ? Path.Combine(scenarios, "_Shared", name["shared:".Length..])
                : Path.Combine(demo.Root, name));
        foreach (string file in common.Concat(imports))
        {
            using var doc = JsonDocument.Parse(File.ReadAllText(file));
            foreach (string id in Keys(doc.RootElement)) Assert.True(en.ContainsKey(id) && ru.ContainsKey(id), id);
        }
    }

    [Theory]
    [InlineData("English", "Day 2 · 03 h", "Paused")]
    [InlineData("Russian", "День 2 · 03 ч", "Пауза")]
    public void ToolbarCalendarFollowsSelectedLanguage(string language, string time, string pause)
    {
        using var locale = Localization.UseLocaleForTests(language);
        Assert.Equal(time, GameTimeDisplay.Hours(GameCalendar.DayMs + 3 * GameCalendar.HourMs));
        Assert.Equal(pause, GameTimeDisplay.Status(SimulationSpeed.Speed0));
    }
}
