using DeepSpaceSaga.Client.Tests.TacticalBattle.View;
using DeepSpaceSaga.Client.UI.Screens.TacticalBattle;
using DeepSpaceSaga.Contracts;
namespace DeepSpaceSaga.Client.Tests.TacticalBattle;

[Collection("InterfaceLog")]
public class Ep0052Us0008Tk0003Tests
{
    [Fact]
    public async Task TrackDraft()
    {
        await using var scene = await Ep0019Scenes.Create("2-fire");
        var orders = new TacticalBattleFireOrders();
        orders.Observe(scene.Frame.Battle, null);
        var row = orders.Capture().Selected!;
        Assert.True(orders.ToggleTrack());
        Assert.False(orders.ToggleAim());
        orders.Cycle(false);
        orders.Select(row.Drone.Id);
        var order = orders.BuildTargets().Single(t => t.DroneId == row.Drone.Id);
        Assert.True(order.Track);
        Assert.Equal(row.TargetId, order.TargetId);
        Assert.Equal(0, row.Drone.TrackingBonus);
        orders.Choose(null);
        Assert.False(orders.Capture().Selected!.Track);
    }
    [Theory]
    [InlineData(10, .75)]
    [InlineData(20, .8)]
    public async Task MaxBonus(double bonus, double expected)
    {
        await using var scene = await Ep0019Scenes.Create("2-fire");
        var candidate = new TacticalTargetCandidateSnapshot("t", 1, 0, false, 0, .60 + bonus / 100)
        {
            Factors = new TacticalHitFactors(60, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0) { CommandBonus = bonus }
        };
        Assert.Equal(expected, TacticalSalvoForecast.Aim(candidate, scene.Frame.Battle.Rules).Chance, 10);
    }
}
