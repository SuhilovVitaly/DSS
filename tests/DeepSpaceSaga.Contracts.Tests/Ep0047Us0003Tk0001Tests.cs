using System.Text.Json;
using DeepSpaceSaga.Contracts;
namespace DeepSpaceSaga.Contracts.Tests;

public sealed class Ep0047Us0003Tk0001Tests
{
    [Fact]
    public void ReadsOptionalShuttle()
    {
        var snapshot = new AuthoritativeSnapshot(1, 0, SimulationSpeed.Speed0, [], "solo");
        var json = JsonSerializer.SerializeToNode(snapshot)!.AsObject();
        json.Remove("RescueShuttle");
        Assert.Null(json.Deserialize<AuthoritativeSnapshot>()!.RescueShuttle);
        var expected = new RescueShuttleSnapshot("solo", 12, 124.75m, 1247.5m, true);
        Assert.Equal(expected, JsonSerializer.Deserialize<AuthoritativeSnapshot>(JsonSerializer.Serialize(snapshot with { RescueShuttle = expected }))!.RescueShuttle);
    }
}
