using System.Text.Json;
namespace DeepSpaceSaga.Contracts.Tests.TacticalBattle;

public class Ep0052Us0009Tk0001Tests
{
    [Theory]
    [InlineData(null)]
    [InlineData(false)]
    [InlineData(true)]
    public void ReturnWire(bool? value)
    {
        var order = new TacticalDroneOrder("a", 50, 0) { ReturnToCarrier = value };
        string json = JsonSerializer.Serialize(order);
        Assert.Equal(value.HasValue, json.Contains("ReturnToCarrier", StringComparison.Ordinal));
        Assert.Equal(order, JsonSerializer.Deserialize<TacticalDroneOrder>(json));
    }
    [Fact]
    public void RecoveredState()
    {
        var unit = JsonSerializer.Deserialize<TacticalUnitSnapshot>("{}")! with { State = TacticalUnitState.Recovered, OriginCarrierId = "ship" };
        Assert.False(unit.Returning);
        Assert.Equal("ship", unit.OriginCarrierId);
        Assert.Equal(3, (int)TacticalUnitState.Alive);
        Assert.Equal(4, (int)unit.State);
    }
}
