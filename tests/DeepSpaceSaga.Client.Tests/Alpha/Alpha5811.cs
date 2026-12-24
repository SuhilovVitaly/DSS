using System.Text.Json;
using System.Text.RegularExpressions;

namespace DeepSpaceSaga.Client.Tests;

public class Alpha5811
{
    private const string Prefix = "Aurora.Alpha.ambush.";
    private static readonly string[] Names = ["stakes", "move", "fire", "automatic", "victory", "loss", "interrogate", "menu"];

    internal static Dictionary<string, string> Read(string language) =>
        JsonSerializer.Deserialize<Dictionary<string, string>>(File.ReadAllText(Path.Combine(TestPaths.Repository,
            "src", "DeepSpaceSaga.Client", "Scenarios", "AuroraV2", "Locale", language + ".json")))!;

    internal static bool Valid(string prefix, string[] names, Dictionary<string, string> ru, Dictionary<string, string> en)
    {
        string[] Parameters(string value) => Regex.Matches(value, @"[{][^}]+[}]").Select(m => m.Value).Order().ToArray();
        foreach (var locale in new[] { ru, en })
        {
            var keys = locale.Keys.Where(k => k.StartsWith(prefix, StringComparison.Ordinal)).ToArray();
            if (!keys.Order().SequenceEqual(names.Select(n => prefix + n).Order()) ||
                keys.Select(k => locale[k]).Distinct().Count() != names.Length) return false;
        }
        return names.All(n => !string.IsNullOrWhiteSpace(ru[prefix + n]) && !string.IsNullOrWhiteSpace(en[prefix + n]) &&
            ru[prefix + n] != en[prefix + n] && Parameters(ru[prefix + n]).SequenceEqual(Parameters(en[prefix + n])));
    }

    [Fact]
    public void BothLanguagesMatch()
    {
        var ru = Alpha5811.Read("Russian");
        var en = Alpha5811.Read("English");
        Assert.True(Alpha5811.Valid(Prefix, Names, ru, en));
    }

    [Fact]
    public void MissingVariantIsDetected()
    {
        var en = Alpha5811.Read("English");
        en.Remove(Prefix + Names[^1]);
        Assert.False(Alpha5811.Valid(Prefix, Names, Alpha5811.Read("Russian"), en));
    }
}
