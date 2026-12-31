using DeepSpaceSaga.Engine.Content;

namespace DeepSpaceSaga.Client.Tests;

public sealed class Dock11Tests
{
    [Fact]
    public void FirstCallExplainsManualEntry()
    {
        var pack = ScenarioContent.Load(Path.Combine(TestPaths.ClientOutput, "Scenarios/AuroraV2/scenario.json"), "aurora")!;
        foreach (var (lines, manual, gate) in new[] { (pack.Russian, "вручную", "шлюз"), (pack.English, "manual", "airlock") })
        {
            Assert.Contains(manual, lines["Aurora.arrival.guide"]);
            Assert.Contains(gate, lines["Aurora.Dock.Request"]);
            Assert.Contains("200", lines["Aurora.arrival.steps"]);
            Assert.Contains("{lieutenant}", lines["Aurora.arrival.hail.reply"]);
            Assert.False(string.IsNullOrWhiteSpace(lines["Aurora.freeport.permit.refuse_fee"]));
        }
    }
}
