using System.Text.Json;

namespace DeepSpaceSaga.Contracts.Tests;

public class DemoEp0043Us0003Tk0001Tests
{
    [Fact]
    public void LegacyLootDoesNotRequirePrisoner()
    {
        var loot = JsonSerializer.Deserialize<LootSessionSnapshot>("""{"BattleId":"old","Phase":"Open","Objects":[]}""");
        Assert.False(loot!.RequiresPrisonerBeforeExit);
    }

    [Fact]
    public void MandatoryCaptureRoundTrips()
    {
        var loot = new LootSessionSnapshot("ambush", LootPhases.Open, [], false) { RequiresPrisonerBeforeExit = true };
        Assert.True(JsonSerializer.Deserialize<LootSessionSnapshot>(JsonSerializer.Serialize(loot))!.RequiresPrisonerBeforeExit);
        Assert.Equal("loot_prisoner_required", BattleLootReasons.PrisonerRequired);
    }
}
