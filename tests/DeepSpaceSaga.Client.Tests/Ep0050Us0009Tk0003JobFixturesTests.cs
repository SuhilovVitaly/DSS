using System.Text.Json;

namespace DeepSpaceSaga.Client.Tests;

public sealed class Ep0050Us0009Tk0003JobFixturesTests
{
    [Fact]
    public void VerifyJobFixtures()
    {
        var quests = new[] { DemoContentProbe.Quest("demo.side"), DemoContentProbe.Quest("demo.main") };
        var routes = DemoContentProbe.Find(quests, "questId", "demo.main").GetProperty("storyRoutes");
        foreach (var (job, from, to) in new[] { ("first-job", "SPC-0002", "SPC-0005"), ("dangerous-job", "SPC-0005", "SPC-0008") })
        {
            var rule = routes.GetProperty(job);
            var scene = DemoContentProbe.Dialogue(rule.GetProperty("briefingDialogueId").GetString()!);
            bool Matches(JsonElement route, string json) =>
                route.GetProperty("originStationId").GetString() == from && route.GetProperty("destinationStationId").GetString() == to &&
                !json.Contains("AddCredits", StringComparison.Ordinal);
            Assert.True(Matches(rule, scene.GetRawText()));
            using var changed = JsonDocument.Parse(rule.GetRawText().Replace(to, from));
            Assert.False(Matches(changed.RootElement, scene.GetRawText()));
            Assert.False(Matches(rule, """{"effects":[{"type":"AddCredits","amount":1}]}"""));
        }
    }
}
