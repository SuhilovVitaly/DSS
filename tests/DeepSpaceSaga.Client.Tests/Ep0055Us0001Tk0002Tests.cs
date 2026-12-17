using DeepSpaceSaga.Contracts;
using System.Text.Json;

namespace DeepSpaceSaga.Client.Tests;

public sealed class Ep0055Us0001Tk0002Tests
{
    internal static JsonElement Data(string path, [System.Runtime.CompilerServices.CallerFilePath] string source = "")
    {
        var root = Path.GetFullPath(Path.Combine(Path.GetDirectoryName(source)!, "../../src/DeepSpaceSaga.Client/Data"));
        return JsonSerializer.Deserialize<JsonElement>(File.ReadAllText(Path.Combine(root, path)));
    }

    internal static Dictionary<string, string> Strings(string language) =>
        Data("Locale/" + language + ".json").EnumerateObject().Where(x => x.Name.StartsWith("Flight.", StringComparison.Ordinal))
            .ToDictionary(x => x.Name, x => x.Value.GetString()!);

    [Fact]
    public void EngineOwnsFlightOrder()
    {
        var owner = Assert.Single(Data("module-types.json").GetProperty("moduleTypes").EnumerateArray(),
            t => t.GetProperty("commandTypeIds").EnumerateArray().Any(x => x.GetString() == ShipEngineCommandTypes.FlightOrder));
        Assert.Equal("module.engine", owner.GetProperty("typeId").GetString());
    }

    [Fact]
    public void NavigationCommandCatalog()
    {
        var entries = Data("Commands/Engine/commands.json").GetProperty("commandDefinitions").EnumerateArray().ToArray();
        foreach (string id in new[] { "engine.orbit", "engine.flightOrder" })
            Assert.Single(entries, t => t.GetProperty("typeId").GetString() == id);
        Assert.DoesNotContain(entries, t => t.GetProperty("typeId").GetString() == "navigation.approach");
    }

    [Fact]
    public void LocaleKeysPaired()
    {
        var ru = Strings("Russian");
        var en = Strings("English");
        Assert.Equal(ru.Keys.Order(), en.Keys.Order());
        Assert.Contains("{0}", ru["Flight.Error"]);
        Assert.Contains("{0}", en["Flight.Error"]);
    }

    [Fact]
    public void SingleIntentLabels()
    {
        foreach (var language in new[] { "English", "Russian" })
        {
            var text = Strings(language);
            foreach (var key in new[] { "Route", "Intercept", "Escort", "MatchVelocity", "AutoDock" })
                Assert.False(string.IsNullOrWhiteSpace(text["Flight." + key]));
        }
    }
}
