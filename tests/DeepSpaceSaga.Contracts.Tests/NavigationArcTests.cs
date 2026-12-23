using System.Text.Json;
using DeepSpaceSaga.Contracts;

namespace DeepSpaceSaga.Contracts.Tests;

public sealed class NavigationArcTests
{
    [Fact]
    public void LegacyTangentAndOppositeTurnRoundTrip()
    {
        const string legacy = """{"DegreesPerKm":1,"TurnKm":3,"DistanceKm":8}""";
        var arc = JsonSerializer.Deserialize<WaypointBrakeArc>(legacy)!;
        Assert.False(arc.Reverse);
        Assert.Equal(legacy, JsonSerializer.Serialize(arc));
        var pair = arc with { Reverse = true };
        Assert.Equal(pair, JsonSerializer.Deserialize<WaypointBrakeArc>(JsonSerializer.Serialize(pair)));
    }
}
