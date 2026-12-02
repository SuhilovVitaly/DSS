using System.Text.Json;

namespace DeepSpaceSaga.Contracts.Tests;

public class DemoEp0043Us0005Tk0001Tests
{
    [Fact]
    public void HiddenOutpostDoesNotAppearInOldOrPreRevealProjection()
    {
        Assert.Null(JsonSerializer.Deserialize<DemoStorySnapshot>("{}")!.OpeningInvestigation);
        Assert.Null(new DemoCampaignSnapshot(1, 1) { Opening = new(DemoOpeningPhase.Intro) }.Story);
    }

    [Fact]
    public void RevealedTargetsRoundTrip()
    {
        var target = new OpeningInvestigationSnapshot(10, -25, DemoOpeningPhase.Guidance, "station", "Transit", "goal", "refuel");
        var state = new DemoStorySnapshot { OpeningInvestigation = target };
        Assert.Equal(target, JsonSerializer.Deserialize<DemoStorySnapshot>(JsonSerializer.Serialize(state))!.OpeningInvestigation);
    }
}
