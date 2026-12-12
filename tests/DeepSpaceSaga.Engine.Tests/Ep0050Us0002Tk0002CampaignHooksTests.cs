using DeepSpaceSaga.Engine.Content;
using DeepSpaceSaga.Engine.Tests.Demo;

namespace DeepSpaceSaga.Engine.Tests;

public sealed class Ep0050Us0002Tk0002CampaignHooksTests
{
    [Fact]
    public void VerifyCampaignHooks()
    {
        var path = TestPaths.Repository + "/src/DeepSpaceSaga.Client" + "/Scenarios/Demo/scenario.json";
        var package = ScenarioContent.Load(path, "demo")!;
        var original = package.Graph!.Campaign!;
        var finale = package.Dialogues.Single(d => d.DialogueId == original.EncounterClosed);
        var index = finale.Nodes.IndexOf(finale.Node("victory"));
        var renamed = finale with { Nodes = finale.Nodes.SetItem(index, finale.Nodes[index] with { NodeId = "victory_alt" }) };
        var custom = original with { Outcome = original.Outcome.SetItem("victory", "victory_alt") };
        custom.Validate(package with { Dialogues = package.Dialogues.Replace(finale, renamed) });
        DemoCampaignDefinitions.ValidateOutcomeNodes(renamed, custom);
        Assert.Throws<Scenario.ScenarioException>(() => DemoCampaignDefinitions.ValidateOutcomeNodes(renamed, original));
        Assert.True(original.Publishes("freight"));
        var alternate = original with { Radio = ["bounty"], QuestChanged = ["dangerous-job", "first-job", "captain"] };
        alternate.Validate(package);
        Assert.False(alternate.Publishes("freight"));
        Assert.True(alternate.Publishes("bounty"));
        Assert.Throws<ContentException>(() => (alternate with { Radio = ["unknown"] }).Validate(package));
        Assert.Throws<ContentException>(() => (alternate with { QuestChanged = ["captain"] }).Validate(package));
    }
}
