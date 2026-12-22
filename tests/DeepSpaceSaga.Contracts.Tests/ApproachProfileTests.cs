using System.Text.Json;
using DeepSpaceSaga.Contracts;

namespace DeepSpaceSaga.Contracts.Tests;

public sealed class ApproachProfileTests
{
    [Fact]
    public void TimedPassPreservesBoundariesAndLegacyPassOmitsNewFields()
    {
        var legacy = new ApproachRoute(10, 20, 30, 2, 4, "RSL", 20, 30, 40, 55, 96, 0,
            Track: new(33, 44, 1));
        var json = JsonSerializer.Serialize(legacy);
        Assert.DoesNotContain("Profile", json);
        Assert.DoesNotContain("Orbit", json);
        Assert.Equal(4500, legacy.DurationMs);
        Assert.Equal(legacy, JsonSerializer.Deserialize<ApproachRoute>(json));

        var timed = legacy with
        {
            Track = legacy.Track! with { Orbit = new(new(123, 100, 1111111, 15, .2, 0, "clockwise"), 150, 12, 44) },
            Profile = new(.04, 6, 400.6, 1450.33, 3945.04), ElapsedMs = 1921
        };
        var restored = JsonSerializer.Deserialize<ApproachRoute>(JsonSerializer.Serialize(timed));
        Assert.Equal(timed, restored);
        Assert.Equal(3945.04, restored!.DurationMs);
    }
}
