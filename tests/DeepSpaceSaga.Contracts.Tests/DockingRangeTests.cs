using System.Text.Json;
using DeepSpaceSaga.Contracts;

namespace DeepSpaceSaga.Contracts.Tests;

public sealed class DockingRangeTests
{
    [Fact]
    public void OnlyAnOpenStationCarriesADockingRange()
    {
        var legacy = JsonSerializer.Deserialize<ObjectMotionSnapshot>("""{"ObjectId":"port","X":0,"Y":0,"SpeedKmS":0,"Direction":0}""")!;
        Assert.Null(legacy.DockingRangeKm);
        Assert.DoesNotContain("dockingRangeKm", JsonSerializer.Serialize(legacy));

        string json = JsonSerializer.Serialize(legacy with { DockingRangeKm = 200 });
        Assert.Contains("\"dockingRangeKm\":200", json);
        Assert.Equal(200d, JsonSerializer.Deserialize<ObjectMotionSnapshot>(json)!.DockingRangeKm);
    }
}
