using System.Text.Json;
using DeepSpaceSaga.Contracts;

namespace DeepSpaceSaga.Contracts.Tests.Demo;

public sealed class DemoEp0038Us0003Tk0001Tests
{
    [Fact]
    public void Payload_RoundTrips()
    {
        var pilot = new CrewMemberSnapshot("p1", "Irina", CrewGender.Female, "portrait", CrewRole.Pilot, 35, 45, 55);
        var record = new CrewHistoryEntry(pilot, 50, 2, "navigator", DeathBattleId: "sortie1",
            DeathGameTimeMs: 1200, DeathReason: CrewHistoryReasons.DroneDestroyed);
        var state = new DemoProgressionSnapshot { History = new([], [record]) };
        var restored = JsonSerializer.Deserialize<DemoProgressionSnapshot>(JsonSerializer.Serialize(state))!;
        Assert.Equal(record, Assert.Single(restored.History!.MemorialEntries));
        Assert.Empty(restored.History.LiveEntries);
    }

    [Fact]
    public void LegacyPayload_UsesSafeDefaults() =>
        Assert.Null(JsonSerializer.Deserialize<DemoProgressionSnapshot>("{}")!.History);

    [Fact]
    public void ReasonCodes_AreStable() => Assert.Equal("drone_destroyed", CrewHistoryReasons.DroneDestroyed);
}
