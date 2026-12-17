using DeepSpaceSaga.Engine.Content;

namespace DeepSpaceSaga.Client.Tests;

public sealed class Ep0053Us0005Tk0002Tests
{
    [Fact]
    public void HailAcceptance()
    {
        var root = Path.Combine(TestPaths.ClientOutput, "Scenarios/AuroraV2");
        var scope = ScenarioContent.Load(Path.Combine(root, "scenario.json"), "aurora")!;
        var scene = scope.Dialogues.Single(d => d.DialogueId == "ambush");
        Assert.Equal(4, scene.Nodes.Length);
        var callFrame = scene.Node("call");
        Assert.Equal("Navigator", callFrame.SpeakerRole);
        Assert.Equal("CHR-0001", callFrame.ListenerId);
        Assert.Contains("Лонгли", scope.Russian[callFrame.ListenerTextKey!]);
        Assert.Contains("800", scope.Russian[callFrame.TextKey]);
        Assert.Single(callFrame.Choices);
        foreach (var call in scene.Node("call").Choices)
        {
            var trail = scene.Node(call.NextNodeId!);
            Assert.Equal("trail", trail.NodeId);
            Assert.Contains("торпеду", scope.Russian[trail.TextKey]);
            Assert.Contains("Шесть малоразмерных целей", scope.Russian[trail.TextKey]);
            Assert.Equal("asset:trail", trail.PortraitBackground);
            var last = scene.Node(trail.Choices.Single().NextNodeId!);
            Assert.Equal("Captain", last.SpeakerRole);
            Assert.Contains("крыло", scope.Russian[last.TextKey]);
            Assert.Equal(scope.Graph!.Handler("enterAmbush")!.Guard!.Get("choiceId"), last.Choices.Single().ChoiceId);
        }
        foreach (var n in scene.Nodes)
        {
            Assert.DoesNotContain("пират", scope.Russian[n.TextKey], StringComparison.OrdinalIgnoreCase);
            Assert.DoesNotContain("Логово", scope.Russian[n.TextKey]);
            Assert.DoesNotContain("pirate", scope.English[n.TextKey], StringComparison.OrdinalIgnoreCase);
        }
    }
}
