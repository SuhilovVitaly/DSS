using DeepSpaceSaga.Engine.Content;

namespace DeepSpaceSaga.Client.Tests;

public sealed class Ep0053Us0010Tk0005Tests
{
    [Fact]
    public void BriefingAcceptance()
    {
        var content = ScenarioContent.Load(Path.Combine(TestPaths.ClientOutput, "Scenarios/AuroraV2/scenario.json"), "aurora")!;
        var dock = content.Dialogues.Single(d => d.DialogueId == content.Manifest.DockRequested);
        var choices = dock.Node("permit").Choices;
        Assert.True(choices.Single(c => c.ChoiceId == "refuse_fee").Effects.IsDefaultOrEmpty);
        Assert.Equal(new[] { "RemoveCredits", "AddStationCredits", "DockPlayerToStation" },
            choices.Single(c => c.ChoiceId == "accept_fee").Effects.Select(e => e.Type));
        Assert.Equal("docked", content.Graph!.Node("visit").When);
        Assert.Equal("service", content.Graph.Handler("chooseService")!.Id);
    }
}
