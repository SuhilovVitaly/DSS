using System.Text.Json;
using DeepSpaceSaga.Contracts;

namespace DeepSpaceSaga.Contracts.Tests.TacticalBattle;

public sealed class Ep0052Us0006Tk0001Tests
{
    private static readonly TacticalIncomingShotSnapshot Shot = new("a", "t", .48, 10, 0, false, 0);

    [Fact]
    public void TwoRows()
    {
        var rows = new[] { Shot with { ChanceIfDecoy = .32, ChanceAsFirstWithDecoy = .32 },
            Shot with { ShooterId = "b", ChanceAsFirstWithDecoy = .32 } };
        Assert.Equal(rows, JsonSerializer.Deserialize<TacticalIncomingShotSnapshot[]>(JsonSerializer.Serialize(rows)));
        Assert.Single(rows, r => r.ChanceIfDecoy.HasValue);
    }

    [Fact]
    public void OldRow()
    {
        var json = JsonSerializer.Serialize(Shot);
        Assert.DoesNotContain("ChanceAsFirstWithDecoy", json);
        Assert.Equal(Shot, JsonSerializer.Deserialize<TacticalIncomingShotSnapshot>(json));
        var zero = Shot with { ChanceAsFirstWithDecoy = 0 };
        Assert.Equal(zero, JsonSerializer.Deserialize<TacticalIncomingShotSnapshot>(JsonSerializer.Serialize(zero)));
    }
}
