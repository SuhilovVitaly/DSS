using System.Text.Json;
namespace DeepSpaceSaga.Contracts.Tests.TacticalBattle;

public class Ep0052Us0008Tk0001Tests
{
    [Fact]
    public void TrackRoundTrip()
    {
        var track = new TacticalFireTarget("a", "b", Decoy: true) { Track = true };
        Assert.Equal(track, JsonSerializer.Deserialize<TacticalFireTarget>(JsonSerializer.Serialize(track)));
        Assert.DoesNotContain("Track", JsonSerializer.Serialize(new TacticalFireTarget("a", null)));
        Assert.False(JsonSerializer.Deserialize<TacticalFireTarget>("{}")!.Track);
    }
    [Fact]
    public void TrackBreak()
    {
        var old = JsonSerializer.Deserialize<TacticalUnitSnapshot>("{}")!;
        Assert.Null(old.TrackingTargetId);
        var tracked = old with { TrackingTargetId = "A", TrackingBonus = 10 };
        Assert.Equal(10, tracked.TrackingBonus);
        Assert.NotEqual(tracked, tracked with { TrackingTargetId = "a" });
        Assert.Equal("Turn", (tracked with { TrackingBreak = "Turn" }).TrackingBreak);
        Assert.Equal(10, (int)TacticalFireSkipReason.NoAmmo);
        Assert.Equal(11, (int)TacticalFireSkipReason.Tracking);
    }
}
