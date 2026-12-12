using System.Text.Json;
using System.Text.Json.Nodes;
namespace DeepSpaceSaga.Client.Tests;

public sealed class Ep0048Us0004Tk0003TranslationsTests
{
    [Fact]
    public void VerifyTranslations()
    {
        JsonNode Read(string path) => JsonNode.Parse(File.ReadAllText(Path.Combine(TestPaths.ClientOutput, "Scenarios/Aurora", path)))!;
        var ru = Read("Locale/Russian.json").AsObject(); var en = Read("Locale/English.json").AsObject();
        Assert.Equal(ru.Select(p => p.Key).Order(), en.Select(p => p.Key).Order());
        Assert.Equal("Аврора Х", ru["Aurora.Station"]!.ToString());
        Assert.Equal("Aurora X", en["Aurora.Station"]!.ToString());
        foreach (var pair in ru)
        {
            Assert.False(string.IsNullOrWhiteSpace(pair.Value?.ToString()));
            Assert.False(string.IsNullOrWhiteSpace(en[pair.Key]?.ToString()));
            Assert.Equal(Args(pair.Value!), Args(en[pair.Key]!));
        }
        foreach (var lang in new[] { "Russian", "English" })
        {
            var common = JsonNode.Parse(File.ReadAllText(Path.Combine(TestPaths.ClientOutput, "Data/Locale", lang + ".json")))!;
            var local = Read("Locale/" + lang + ".json");
            foreach (var f in new[] { "ambush", "interrogation", "navigator" })
                foreach (var n in Read("Dialogues/" + f + ".json")["dialogues"]![0]!["nodes"]!.AsArray())
                    foreach (var line in n!["choices"]!.AsArray().Append(n))
                    {
                        string key = line!["textKey"]!.ToString();
                        Assert.NotNull(local[key] ?? common[key]);
                    }
        }
        static string[] Args(JsonNode n) => System.Text.RegularExpressions.Regex.Matches(n.ToString(), @"\{[^}]+\}").Select(m => m.Value).Order().ToArray();
    }
}
