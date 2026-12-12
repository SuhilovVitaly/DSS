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
        Assert.True(original.Publishes("freight"));
        var alternate = original with { Radio = ["bounty"], QuestChanged = ["dangerous-job", "first-job", "captain"] };
        alternate.Validate(package);
        Assert.False(alternate.Publishes("freight"));
        Assert.True(alternate.Publishes("bounty"));
        Assert.Throws<ContentException>(() => (alternate with { Radio = ["unknown"] }).Validate(package));
        Assert.Throws<ContentException>(() => (alternate with { QuestChanged = ["captain"] }).Validate(package));
    }
}
