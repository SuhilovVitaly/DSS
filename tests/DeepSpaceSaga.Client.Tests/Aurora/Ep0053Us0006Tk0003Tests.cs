using DeepSpaceSaga.Engine.Content;

namespace DeepSpaceSaga.Client.Tests;

public sealed class Ep0053Us0006Tk0003Tests
{
    [Fact]
    public void SilenceAcceptance()
    {
        var root = Path.Combine(TestPaths.ClientOutput, "Scenarios/AuroraV2");
        var scene = Assert.Single(DialogueContentLoader.Load(Path.Combine(root, "Dialogues/interrogation.json")));
        DialogueContentLoader.ValidateFrames(scene);
        Assert.Equal(3, scene.Nodes.Length);
        Assert.All(scene.Nodes, n => Assert.Equal("asset:cell", n.PortraitBackground));
        Assert.Equal("Prisoner", scene.Node("reply").SpeakerRole);
        Assert.Equal(2, scene.Node("reply").Choices.Length);
        Assert.All(scene.Node("reply").Choices, c => Assert.Equal("silence", c.NextNodeId));
        Assert.Equal("cell", Assert.Single(scene.Node("silence").Choices).ChoiceId);
    }
}
