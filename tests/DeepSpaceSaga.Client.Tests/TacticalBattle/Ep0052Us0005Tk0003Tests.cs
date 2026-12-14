using System.Text.Json;
using System.Text.RegularExpressions;

namespace DeepSpaceSaga.Client.Tests.TacticalBattle;

public sealed class Ep0052Us0005Tk0003Tests
{
    private static JsonElement Read(string file) => JsonSerializer.Deserialize<JsonElement>(
        File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "Data", file)));

    [Fact]
    public void ForecastValues()
    {
        var values = Read("TacticalForecast.json");
        Assert.Equal(10, values.EnumerateObject().Count());
        Assert.Equal(new[] { 1.25, 1.6, .5, 15, 15, .75, 30, 10, 20, 30 },
            "rearKillWeight rearDisableWeight aimSpeedFraction aimTurn aimBonus aimDamageFactor trackTurn trackStep trackCap recoveryRadius"
                .Split().Select(key => values.GetProperty(key).GetDouble()));
        foreach (var (name, low, high) in new[] { ("spear.t1", 40, 60), ("sword.t1", 50, 75), ("scrap.t1", 30, 60), ("auto", 40, 70), ("heavy", 55, 80) })
        {
            var gun = Read($"TacticalBattle/Modules/Weapons/gun.{name}.json");
            Assert.Equal(low, gun.GetProperty("damageMin").GetInt32());
            Assert.Equal(high, gun.GetProperty("damageMax").GetInt32());
        }
    }

    [Fact]
    public void OutcomeLabels() => Verify("Outcomes", "Active Disabled Destroyed Conditional NoHiddenDefense Defense Risk FirstActual Skipped RearWeighted NoThreat EvadeCost DecoyCost NoCharge LowFocus");

    [Fact]
    public void CommandLocales() => Verify("Command", "Aim Normal Bonus Damage Track Tracking Lost Return CancelReturn OnBoard DefenseOnly OriginLost TooFar Arriving");

    [Fact]
    public void CommandReasons() => Verify("Command", "SpeedLimit TurnLimit BreakTurn NoContact LastDrone");

    private static void Verify(string group, string keys)
    {
        var ru = Read("Locale/Russian.json");
        var en = Read("Locale/English.json");
        foreach (string suffix in keys.Split())
        {
            string key = "TacticalBattle." + group + "." + suffix;
            var a = ru.GetProperty(key).GetString()!;
            var b = en.GetProperty(key).GetString()!;
            Assert.NotEmpty(a);
            Assert.NotEmpty(b);
            Assert.Equal(Regex.Matches(a, @"[{][0-9]+[}]").Select(m => m.Value), Regex.Matches(b, @"[{][0-9]+[}]").Select(m => m.Value));
        }
    }
}
