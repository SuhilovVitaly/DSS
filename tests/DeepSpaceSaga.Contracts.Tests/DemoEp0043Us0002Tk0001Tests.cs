using System.Text.Json;

namespace DeepSpaceSaga.Contracts.Tests;

public class DemoEp0043Us0002Tk0001Tests
{
    [Fact]
    public void LegacyCampaignHasNoOpeningPhase()
    {
        var snapshot = JsonSerializer.Deserialize<DemoCampaignSnapshot>("""{"Revision":2,"CommitSequence":3}""");
        Assert.Null(snapshot!.Opening);
    }

    [Fact]
    public void OpeningPhaseProjectsOnlyPublicState()
    {
        var opening = new DemoOpeningSnapshot(DemoOpeningPhase.Ambush, "battle");
        using var document = JsonDocument.Parse(JsonSerializer.Serialize(opening));
        Assert.Equal(new[] { "BattleId", "Phase" }, document.RootElement.EnumerateObject().Select(p => p.Name).Order());
        Assert.Equal(opening, JsonSerializer.Deserialize<DemoOpeningSnapshot>(document.RootElement));
        Assert.Null(new DemoOpeningSnapshot(DemoOpeningPhase.ReadyForAmbush).BattleId);
    }
}
