using DeepSpaceSaga.Client.Tests.TacticalBattle.View;
using DeepSpaceSaga.Client.UI.Screens.TacticalBattle;
using DeepSpaceSaga.Contracts;
namespace DeepSpaceSaga.Client.Tests.TacticalBattle;

[Collection("InterfaceLog")]
public sealed class Ep0052Us0007Tk0005Tests
{
    static TacticalBattleSnapshot State(TacticalBattleFrame frame)
    {
        var b = frame.Battle;
        var r = frame.FirePlan!.Selected!;
        var d = r.Drone with { CanAim = true, DecoyCharges = 2, Build = r.Drone.Build! with { DamageMin = 40, DamageMax = 60, DecoyId = "a" } };
        var target = b.Units.First(u => u.Id == r.TargetId);
        return b with { Units = [d, target], Targets = [new(d.Id, [new(target.Id, 1, 0, false, 0, .60) { Factors = new(60, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0) }], target.Id)] };
    }

    [Fact]
    public async Task AimToggle()
    {
        await using var scene = await Ep0019Scenes.Create("2-fire");
        var state = State(scene.Frame);
        var orders = new TacticalBattleFireOrders();
        orders.Observe(state, null);
        Assert.True(orders.ToggleAim());
        Assert.True(orders.ToggleDecoy(orders.Selected!));
        Assert.True(Assert.Single(orders.BuildTargets()) is { Aimed: true, Decoy: true });
        Assert.True(orders.ToggleEvade(orders.Selected!));
        Assert.False(orders.ToggleAim());
        Assert.False(orders.BuildTargets()[0].Aimed);
        orders.Observe(state with { Revision = state.Revision + 1 }, null);
        Assert.False(orders.BuildTargets()[0].Aimed);
    }

    [Fact]
    public async Task AimForecast()
    {
        await using var scene = await Ep0019Scenes.Create("2-fire");
        var b = State(scene.Frame);
        var orders = new TacticalBattleFireOrders();
        orders.Observe(b, null);
        for (int i = 0; i < 2; i++)
        {
            Assert.Equal(.60, orders.Capture().Selected!.Target!.Chance);
            Assert.True(orders.ToggleAim());
            var row = orders.Capture().Selected!;
            Assert.Equal(.75, row.Target!.Chance);
            Assert.Equal((30, 45), (row.Gun(b)!.DamageMin, row.Gun(b)!.DamageMax));
            Assert.NotNull(orders.Capture().SalvoForecast);
            Assert.True(orders.ToggleAim());
        }
        orders.Choose(null);
        Assert.False(orders.ToggleAim());
        Assert.Null(orders.Capture().SalvoForecast);
    }
}
