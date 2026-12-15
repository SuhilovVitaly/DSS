using DeepSpaceSaga.Client.Tests.TacticalBattle.View;
using DeepSpaceSaga.Client.UI.Screens.TacticalBattle;
using DeepSpaceSaga.Contracts;
namespace DeepSpaceSaga.Client.Tests.TacticalBattle;

[Collection("InterfaceLog")]
public sealed class Ep0052Us0007Tk0004Tests
{
    static readonly TacticalModifierRules Rules = new(1.25, 1.6, .5, 15, 15, .75, 30, 10, 20, 30);
    [Theory]
    [InlineData(-15)]
    [InlineData(15)]
    public void AimMovement(double turn)
    {
        using var locale = Localization.UseLocaleForTests("English");
        string Hint(double v, double t) => MovementContacts.AimHint(new(1, 1, 50, 110, 5, 45), new("a", v, t), Rules);
        Assert.Contains("+15", Hint(80, turn));
        Assert.Contains("Speed", Hint(80.01, turn));
        Assert.Contains("Turn", Hint(80, turn * 1.001));
    }
    [Fact]
    public async Task AimedWeights()
    {
        await using var scene = await Ep0019Scenes.Create("2-fire");
        var gun = scene.Frame.FirePlan!.Selected!.Drone.Build! with { DamageMin = 40, DamageMax = 60 };
        var rolls = TacticalSalvoForecast.Attack(gun, .75, true, 0, .75).OnHit(50).ToArray();
        Assert.Equal(21, rolls.Length);
        Assert.Equal(2.0 / 21, rolls.Where(r => r.Damage == 35).Sum(r => r.Probability), 12);
        var aimed = TacticalSalvoForecast.Aim(new("b", 1, 0, false, 0, .48) { Factors = new(60, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, .2) },
            scene.Frame.Battle.Rules with { Modifiers = Rules });
        Assert.Equal(.60, aimed.Chance, 10);
        Assert.Contains("+15", BattleFormat.HitFactors(aimed.Factors!));
    }
}
