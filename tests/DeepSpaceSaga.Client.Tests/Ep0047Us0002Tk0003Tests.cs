using System.Text.Json;
using System.Text.RegularExpressions;
namespace DeepSpaceSaga.Client.Tests;

public sealed class Ep0047Us0002Tk0003Tests
{
    [Fact]
    public void ShuttleLabelsMatch()
    {
        Dictionary<string, string[]> Read(string name) => JsonSerializer.Deserialize<JsonElement>(File.ReadAllText(Path.Combine(TestPaths.ClientOutput, "Data/Locale", name + ".json"))).EnumerateObject().Where(p => p.Name.StartsWith("Ship.Rescue.", StringComparison.Ordinal)).ToDictionary(p => p.Name, p =>
        {
            string value = p.Value.GetString()!;
            Assert.False(string.IsNullOrWhiteSpace(value));
            return Regex.Matches(value, @"\{\d+\}").Select(m => m.Value).Order().ToArray();
        });
        var ru = Read("Russian"); var en = Read("English");
        Assert.Equal(8, ru.Count);
        Assert.Equal(ru.Keys.Order(), en.Keys.Order());
        foreach (var key in ru.Keys) Assert.Equal(ru[key], en[key]);
    }
}
