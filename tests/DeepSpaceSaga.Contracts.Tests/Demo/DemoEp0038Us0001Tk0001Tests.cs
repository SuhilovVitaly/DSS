using System.Text.Json;
using DeepSpaceSaga.Contracts;

namespace DeepSpaceSaga.Contracts.Tests.Demo;

public sealed class DemoEp0038Us0001Tk0001Tests
{
    [Fact]
    public void Payload_RoundTrips()
    {
        var award = new PilotExperienceSnapshot("pilot-a", 20, "battle-one", 20, 50, PilotAwardReasons.Victory);
        var progression = new DemoProgressionSnapshot { Experience = [award], ParticipationXp = 10, VictoryBonusXp = 10 };
        var copy = JsonSerializer.Deserialize<DemoProgressionSnapshot>(JsonSerializer.Serialize(progression))!;
        Assert.Equal(award, Assert.Single(copy.Experience));
        Assert.Equal(10, copy.ParticipationXp);
    }

    [Fact]
    public void LegacyPayload_UsesSafeDefaults()
    {
        Assert.Empty(JsonSerializer.Deserialize<DemoProgressionSnapshot>("{}")!.Experience);
        Assert.Null(JsonSerializer.Deserialize<DemoCampaignSnapshot>("{}")!.Progression);
    }

    [Fact]
    public void ReasonCodes_AreStable()
    {
        Assert.Equal("participation", PilotAwardReasons.Participation);
        Assert.Equal("victory", PilotAwardReasons.Victory);
    }
}
