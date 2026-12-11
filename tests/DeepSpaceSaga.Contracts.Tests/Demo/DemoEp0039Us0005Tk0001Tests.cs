using System.Text.Json;
using DeepSpaceSaga.Contracts;

namespace DeepSpaceSaga.Contracts.Tests.Demo;

public sealed class DemoEp0039Us0005Tk0001Tests
{
    [Fact]
    public void Payload_RoundTrips()
    {
        var intro = new AcknowledgeIntroCommand("read", 12, true);
        Assert.Equal(intro, JsonSerializer.Deserialize<AcknowledgeIntroCommand>(JsonSerializer.Serialize(intro)));
        var goal = new StoryObjectiveSnapshot(CampaignStoryIds.MainQuest, CampaignStoryIds.FirstJob, "active", "Demo.FirstJob.Goal");
        var story = new DemoStorySnapshot { Objective = goal };
        Assert.Equal(story, JsonSerializer.Deserialize<DemoStorySnapshot>(JsonSerializer.Serialize(story)));
    }

    [Fact]
    public void LegacyPayload_UsesSafeDefaults() => Assert.Null(JsonSerializer.Deserialize<DemoStorySnapshot>("{}")!.Objective);

    [Fact]
    public void ReasonCodes_AreStable() => Assert.Equal("story_intro_seen", CampaignStoryReasons.AlreadySeen);
}
