using System.Text.Json;
using DeepSpaceSaga.Contracts;

namespace DeepSpaceSaga.Contracts.Tests.TacticalBattle;

public sealed class Ep0052Us0005Tk0002Tests
{
    private static readonly TacticalForecastRules Legacy = new(new(50, 5, 95, 15, 12, 10, 30), .5, 45, 4);

    [Fact]
    public void RulesRoundTrip()
    {
        var rules = Legacy with { Modifiers = new(1.25, 1.6, .5, 15, 15, .75, 30, 10, 20, 30), RearWeighted = true };
        Assert.Equal(rules, JsonSerializer.Deserialize<TacticalForecastRules>(JsonSerializer.Serialize(rules)));
    }

    [Fact]
    public void LegacyForecast()
    {
        var json = JsonSerializer.Serialize(Legacy);
        Assert.DoesNotContain("Modifiers", json);
        Assert.DoesNotContain("RearWeighted", json);
        Assert.Equal(Legacy, JsonSerializer.Deserialize<TacticalForecastRules>(json));
    }
}
