using System.Text.Json;

namespace DeepSpaceSaga.Client;

/// <summary>
/// Resolves UI text by key from the JSON dictionary under Data\Locale\ that matches the
/// language saved in Settings.json. The settings screen publishes a new dictionary
/// after saving the player's selection.
/// </summary>
public static class Localization
{
    private sealed record Language(string Name, Dictionary<string, string> Strings);
    private static readonly Lazy<Language> Startup = new(() => Select(ReadLanguageSetting()));
    private static Language? _selected;
    private static readonly AsyncLocal<Language?> TestStrings = new();
    private static Language Select(string name) => new(name, Load(name));

    public static string Get(string key)
    {
        var language = TestStrings.Value ?? Volatile.Read(ref _selected) ?? Startup.Value;
        return ScenarioResources.Current?.Text(key, language.Name) ?? language.Strings.GetValueOrDefault(key, key);
    }

    internal static void ApplyLanguage(string language) => Volatile.Write(ref _selected, Select(language));

    internal static string StationHint(DeepSpaceSaga.Contracts.OpeningInvestigationSnapshot target) =>
        Get(target.NextStepKey).Replace("{stationName}", target.RecommendedStationName, StringComparison.Ordinal);

    internal static string FlightError(string reason) => Get("Flight." + (reason switch
    {
        "flight_payload" or "flight_route" => "NoRoute",
        "send_failed" => "SendFailed",
        "target_lost" => "TargetLost",
        "stale_flight" => "Stale",
        "speed_range" => "BadLimit",
        "first_manual" => "FirstManual",
        "threat_lost" => "EscapeLost",
        "horizon" => "Horizon",
        "unreachable" => "Unreachable",
        "objective_lost" => "ObjectiveLost",
        "target_fast" => "TargetFast",
        "no_heading" => "NoHeading",
        "out_of_fuel" or "rescue_out_of_fuel" => "OutOfFuel",
        "encounter_captured" => "Captured",
        _ => "Unavailable"
    }));

    internal static string WorldManeuverError(string reason)
    {
        string key = "World.Panel.Reason." + reason;
        string text = Get(key);
        return text == key ? Get("World.CommandRejected") : text;
    }

    internal static string WorldPanelCaption(string identity) => identity switch
    {
        "Navigation" => Get("World.Panel.Navigation"),
        "Maneuver" => Get("World.Panel.Maneuver"),
        "Engine" => Get("World.Panel.Engine"),
        "Space Control" => Get("World.Panel.SpaceControl"),
        "Player Ship" => Get("World.Panel.PlayerShip"),
        "Selected Object" => Get("World.Panel.SelectedObject"),
        _ => identity
    };

    internal static string WorldFieldLabel(string label) => label switch
    {
        "Name" => Get("World.Field.Name"),
        "Speed" => Get("World.Field.Speed"),
        "Direction" => Get("World.Field.Direction"),
        "Captain" => Get("World.Field.Captain"),
        "Distance" => Get("World.Field.Distance"),
        _ => label
    };

    /// <summary>Async-flow-local test seam using the actual locale files.</summary>
    internal static IDisposable UseLocaleForTests(string language, IReadOnlyDictionary<string, string>? local = null)
    {
        var previous = TestStrings.Value;
        TestStrings.Value = new(language, LoadLocaleFile(language) ?? throw new InvalidOperationException("Missing test locale: " + language));
        if (local != null) foreach (var pair in local) TestStrings.Value.Strings[pair.Key] = pair.Value;
        return new LocaleScope(previous);
    }
    private sealed class LocaleScope(Language? previous) : IDisposable
    {
        public void Dispose()
        {
            TestStrings.Value = previous;
        }
    }

    private static Dictionary<string, string> Load(string language)
    {
        var strings = LoadLocaleFile(language);
        if (strings is { Count: > 0 })
            return strings;

        return LoadLocaleFile("English") ?? new Dictionary<string, string>();
    }

    internal static string ReadLanguageSetting(string? settingsPath = null)
    {
        try
        {
            var path = settingsPath ?? Path.Combine(AppContext.BaseDirectory, "Settings.json");
            if (!File.Exists(path))
                return "English";

            using var doc = JsonDocument.Parse(File.ReadAllText(path));
            if (doc.RootElement.TryGetProperty("gameSettings", out var gs) &&
                gs.TryGetProperty("language", out var language))
            {
                var value = language.GetString();
                return value is "English" or "Russian" ? value : "English";
            }

            return "English";
        }
        catch
        {
            return "English";
        }
    }

    internal static Dictionary<string, string>? LoadLocaleFile(string language)
    {
        try
        {
            var path = Path.Combine(AppContext.BaseDirectory, "Data", "Locale", $"{language}.json");
            if (!File.Exists(path))
                return null;

            return JsonSerializer.Deserialize<Dictionary<string, string>>(File.ReadAllText(path));
        }
        catch
        {
            return null;
        }
    }
}
