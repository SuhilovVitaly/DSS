using DeepSpaceSaga.Engine.Content;
using System.Text.RegularExpressions;

namespace DeepSpaceSaga.Client.Tests;

public sealed class Dock51Tests
{
    [Fact]
    public void SightLocalesHaveMatchingArguments()
    {
        var pack = ScenarioContent.Load(Path.Combine(TestPaths.ClientOutput, "Scenarios/AuroraV2/scenario.json"), "aurora")!;
        var keys = pack.Russian.Keys.Where(k => k.StartsWith("Aurora.Sight.", StringComparison.Ordinal)).Order().ToArray();
        Assert.Contains("Aurora.Sight.assigned", keys);
        Assert.Equal(keys, pack.English.Keys.Where(k => k.StartsWith("Aurora.Sight.", StringComparison.Ordinal)).Order());
        string[] Args(string line) => Regex.Matches(line, @"\{\w+\}").Select(x => x.Value).Order().ToArray();
        foreach (var k in keys)
        {
            Assert.False(string.IsNullOrWhiteSpace(pack.English[k]));
            Assert.False(string.IsNullOrWhiteSpace(pack.Russian[k]));
            Assert.Equal(Args(pack.Russian[k]), Args(pack.English[k]));
        }
        Assert.Contains("0.5", pack.English["Aurora.Sight.capture"]);
        Assert.Contains("B × 4", pack.Russian["Aurora.Sight.brake"].Replace("{count}", "4"));
    }
}
