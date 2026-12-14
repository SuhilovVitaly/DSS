using System.Text.Json;
using System.Text.RegularExpressions;
using DeepSpaceSaga.Engine.Content;

namespace DeepSpaceSaga.Client.Tests;

public sealed class Ep0053Us0014Tk0005Tests
{
    [Fact]
    public void LabelsAcceptance()
    {
        var root = Path.Combine(TestPaths.ClientOutput, "Scenarios/AuroraV2");
        var scope = ScenarioContent.Load(Path.Combine(root, "scenario.json"), "aurora")!;
        using var shop = JsonDocument.Parse(File.ReadAllText(Path.Combine(root, scope.Manifest.Shop!)));
        var names = shop.RootElement.GetProperty("offers").EnumerateArray().Select(o => o.GetProperty("nameKey").GetString()!);
        foreach (string key in names.Concat(scope.Russian.Keys.Where(k => k.StartsWith("Aurora.Store."))))
        {
            Assert.False(string.IsNullOrWhiteSpace(scope.Russian[key]));
            Assert.False(string.IsNullOrWhiteSpace(scope.English[key]));
            Assert.Equal(Regex.Matches(scope.Russian[key], "{[^}]+}").Select(x => x.Value),
                Regex.Matches(scope.English[key], "{[^}]+}").Select(x => x.Value));
        }
    }
}
