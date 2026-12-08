using System.Text.Json;
using DeepSpaceSaga.Contracts;

namespace DeepSpaceSaga.Contracts.Tests.Demo;

public sealed class DemoEp0039Us0001Tk0001Tests
{
    [Fact]
    public void Payload_RoundTrips()
    {
        var job = new FirstStoryJobSnapshot("source", "port", "item.steel", null, "contract:one", "sale", true, null);
        var story = new DemoStorySnapshot { FirstJob = job };
        Assert.Equal(story, JsonSerializer.Deserialize<DemoStorySnapshot>(JsonSerializer.Serialize(story)));
        AcceptJobOfferCommand command = new AcceptStoryJobCommand("accept", 2, "one", CampaignStoryIds.FirstJob);
        Assert.Equal("one", command.OfferId);
    }
    [Fact]
    public void LegacyPayload_UsesSafeDefaults() => Assert.Null(JsonSerializer.Deserialize<DemoStorySnapshot>("{}")!.FirstJob);

}
