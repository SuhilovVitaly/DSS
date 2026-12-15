using DeepSpaceSaga.Client.Tests.TacticalBattle.View;
using DeepSpaceSaga.Client.UI.Screens.TacticalBattle;
using DeepSpaceSaga.Contracts;

namespace DeepSpaceSaga.Client.Tests.TacticalBattle;

[Collection("InterfaceLog")]
public sealed class Ep0052Us0005Tk0005Tests
{
    [Fact]
    public async Task CardOutcomes()
    {
        await using var scene = await Ep0019Scenes.Create("2-fire");
        var battle = scene.Frame.Battle;
        var target = battle.Units.First(u => u.Side != battle.PlayerSide && u.Kind == TacticalUnitKind.Drone)
            with
        { Hull = 20, MaxHull = 40, Armor = 0 };
        var pilots = scene.Frame.FirePlan!.Rows.Take(2).ToArray();
        TacticalFirePlanRow Shot(int i, int damage)
        {
            var d = pilots[i].Drone;
            d = d with { InDust = false, Jammed = false, AmmoCurrent = 1, Build = d.Build! with { DamageMin = damage, DamageMax = damage } };
            return new(d, new(d.Id, [new(target.Id, 10, 0, false, 0, .5)], target.Id), target.Id);
        }
        var first = Shot(0, 10);
        var second = Shot(1, 20);
        battle = battle with { Units = [target], FireQueue = [new(0, first.Drone.Id, 2), new(1, second.Drone.Id, 1)] };
        TacticalSalvoForecast Forecast(int damage) => TacticalSalvoForecast.Calculate(battle, new([first, Shot(1, damage)], first.Drone.Id))!;
        Assert.Equal(new[] { 25, 75, 0 }, Forecast(10).Percentages());
        Assert.Equal(new[] { 25, 50, 25 }, Forecast(20).Percentages());
        Assert.Equal(100, new TacticalSalvoForecast(3, .666, 0, 10, .333).Percentages().Sum());
        battle = battle with { Units = [target with { Kind = TacticalUnitKind.Carrier, State = TacticalUnitState.Alive }] };
        Assert.Equal(2, Forecast(20).Lines().Count());
    }

    [Fact]
    public async Task PlanInvalidation()
    {
        await using var scene = await Ep0019Scenes.Create("2-fire");
        var orders = new TacticalBattleFireOrders();
        var state = scene.Frame.Battle;
        orders.Observe(state, null);
        var first = orders.Capture();
        Assert.NotNull(first.SalvoForecast);
        Assert.True(orders.Choose(null));
        Assert.Null(orders.Capture().SalvoForecast);
        Assert.True(orders.Choose(first.Selected!.TargetId));
        Assert.True(orders.ToggleEvade(first.Selected.Drone.Id));
        Assert.Null(orders.Capture().SalvoForecast);
        orders.Observe(state with { Revision = state.Revision + 1, FireSteps = [new(0, "secret", null, default, null, [], [], null)] }, null);
        Assert.Equal(first.SalvoForecast, orders.Capture().SalvoForecast);
    }
}
