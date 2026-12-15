using DeepSpaceSaga.Client.Tests.TacticalBattle.View;
using DeepSpaceSaga.Client.UI.Screens.TacticalBattle;
using DeepSpaceSaga.Contracts;
using static DeepSpaceSaga.Client.UI.Screens.TacticalBattle.DefenseComparison;

namespace DeepSpaceSaga.Client.Tests.TacticalBattle;

[Collection("InterfaceLog")]
public sealed class Ep0052Us0006Tk0003Tests
{
    [Fact]
    public async Task FirstActual()
    {
        await using var scene = await Ep0019Scenes.Create("2-fire");
        var frame = scene.Frame;
        var own = frame.FirePlan!.Selected!.Drone with { Hull = 20, MaxHull = 40, Armor = 0 };
        var enemy = frame.Battle.Units.First(u => u.Side != own.Side && u.Kind == TacticalUnitKind.Drone);
        enemy = enemy with
        {
            InDust = false,
            Jammed = false,
            AmmoCurrent = 1,
            Build = enemy.Build! with { DamageMin = 10, DamageMax = 10 }
        };
        var shot = new TacticalIncomingShotSnapshot(enemy.Id, own.Id, .48, 0, 0, false, 0)
        { ChanceAsFirstWithDecoy = .32, ChanceIfEvading = .32, Absorption = .2 };
        var battle = frame.Battle with
        {
            Units = [own, enemy, enemy with { Id = "next" }],
            Incoming = [shot, shot with { ShooterId = "next" }]
        };
        Assert.Equal(.52 * .52, Risk(battle, own, Mode.Standard)!.Value.Active, 10);
        Assert.Equal(.68 * .52, Risk(battle, own, Mode.Decoy)!.Value.Active, 10);
        Assert.Equal(.68 * .68, Risk(battle, own, Mode.Evade)!.Value.Active, 10);
        Assert.Equal(.32, Risk(battle, own, Mode.Decoy, true)!.Value.Disabled, 10);
        battle = battle with { Incoming = [shot with { ChanceAsFirstWithDecoy = 0 }, battle.Incoming[1]] };
        Assert.Equal(.48, Risk(battle, own, Mode.Decoy)!.Value.Disabled, 10);
    }

    [Fact]
    public async Task DefenseCost()
    {
        await using var scene = await Ep0019Scenes.Create("2-fire");
        var state = scene.Frame.Battle with { Incoming = [] };
        var orders = new TacticalBattleFireOrders();
        orders.Observe(state, null);
        var before = orders.BuildTargets();
        var target = orders.Capture().Selected!.Drone with { Consciousness = 9, DecoyCharges = 0 };
        var lines = Lines(state, target).ToArray();
        Assert.Contains(BattleDesign.M("Outcomes.NoCharge"), lines);
        Assert.Contains(BattleDesign.M("Outcomes.NoThreat"), lines);
        Assert.Contains(BattleDesign.M("Outcomes.LowFocus", 10), lines);
        Assert.DoesNotContain(BattleDesign.M("Outcomes.LowFocus", 10), Lines(state, target with { Consciousness = 10 }));
        Assert.Equal(before.ToArray(), orders.BuildTargets().ToArray());
    }
}
