using DeepSpaceSaga.Contracts;
using System.Text.Json;

namespace DeepSpaceSaga.Contracts.Tests.TacticalBattle;

public sealed class Ep0052Us0007Tk0001Tests
{
    [Fact]
    public void AimWire()
    {
        var normal = new TacticalFireTarget("a", "b", Decoy: true);
        var aimed = normal with { Aimed = true };
        Assert.DoesNotContain("Aimed", JsonSerializer.Serialize(normal));
        Assert.NotEqual(normal, aimed);
        Assert.Equal(aimed, JsonSerializer.Deserialize<TacticalFireTarget>(JsonSerializer.Serialize(aimed)));
    }

    [Fact]
    public void AimSnapshot()
    {
        var shot = new TacticalShotSnapshot(1, "a", "b", default, default, .75, false, 0, false, false, false)
        { Aimed = true, Factors = new TacticalHitFactors(60, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0) { CommandBonus = 15 } };
        Assert.Equal(shot, JsonSerializer.Deserialize<TacticalShotSnapshot>(JsonSerializer.Serialize(shot)));
        Assert.False(JsonSerializer.Deserialize<TacticalUnitSnapshot>("{}")!.CanAim);
    }
}
