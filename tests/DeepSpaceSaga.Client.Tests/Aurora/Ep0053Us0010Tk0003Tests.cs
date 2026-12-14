using DeepSpaceSaga.Engine.Content;

namespace DeepSpaceSaga.Client.Tests;

public sealed class Ep0053Us0010Tk0003Tests
{
    [Fact]
    public void OfficeAcceptance()
    {
        var content = ScenarioContent.Load(Path.Combine(TestPaths.ClientOutput, "Scenarios/AuroraV2/scenario.json"), "aurora")!;
        var scene = content.Dialogues.Single(d => d.DialogueId == "security");
        Assert.Equal("asset:officer", content.Speaker("security", scene.Node("welcome")).Portrait);
        Assert.Equal("asset:generation", scene.Node("archive").PortraitBackground);
        Assert.Equal("asset:office", scene.Node("plan").PortraitBackground);
        Assert.Equal("player", content.Speaker("security", scene.Node("plan")).Source);
    }
}
