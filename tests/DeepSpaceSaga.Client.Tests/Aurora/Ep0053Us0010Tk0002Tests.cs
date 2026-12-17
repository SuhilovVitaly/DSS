using DeepSpaceSaga.Engine.Content;

namespace DeepSpaceSaga.Client.Tests;

public sealed class Ep0053Us0010Tk0002Tests
{
    [Fact]
    public void SecurityAcceptance()
    {
        var content = ScenarioContent.Load(Path.Combine(TestPaths.ClientOutput, "Scenarios/AuroraV2/scenario.json"), "aurora")!;
        var scene = Assert.Single(content.Dialogues, d => d.DialogueId == "security");
        Assert.Equal(4, scene.Nodes.Length);
        foreach (var node in scene.Nodes) Assert.Equal(2, node.Choices.Length);
        foreach (var lang in new[] { content.Russian, content.English })
        {
            string term = lang == content.Russian ? "андроид" : "android";
            Assert.DoesNotContain(term, lang["Aurora.security.welcome"]);
            Assert.Contains(term, lang["Aurora.security.evidence"]);
            Assert.Contains("300", lang["Aurora.security.archive"]);
        }
        Assert.Contains("сканер сигнатур", content.Russian["Aurora.security.plan"]);
        Assert.Contains("сканер обломков", content.Russian["Aurora.security.plan"]);
    }
}
