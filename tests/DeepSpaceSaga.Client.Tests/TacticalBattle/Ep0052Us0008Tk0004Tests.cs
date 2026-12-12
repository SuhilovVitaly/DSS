using DeepSpaceSaga.Client.Tests.TacticalBattle.View;
using DeepSpaceSaga.Client.UI.Screens.TacticalBattle;
using DeepSpaceSaga.Contracts;
namespace DeepSpaceSaga.Client.Tests.TacticalBattle;

[Collection("InterfaceLog")]
public class Ep0052Us0008Tk0004Tests
{
    [Fact]
    public async Task TrackingIsNotShot()
    {
        await using var scene = await Ep0019Scenes.Create("2-fire");
        var orders = new TacticalBattleFireOrders();
        orders.Observe(scene.Frame.Battle, null);
        foreach (var row in orders.Capture().Rows.Where(x => x.TargetId != null))
        {
            orders.Select(row.Drone.Id);
            Assert.True(orders.ToggleTrack());
            if (row.CanDecoy) Assert.True(orders.ToggleDecoy(row.Drone.Id));
        }
        Assert.Null(orders.Capture().SalvoForecast);
        Assert.Empty(TacticalBattleForecastTab.PredictFire(scene.Frame.Battle, orders.Capture()).Outgoing);
    }
    [Fact]
    public void TrackReplay()
    {
        using var locale = Localization.UseLocaleForTests("English");
        var step = new TacticalBattleLogEvent(1, 1, TacticalBattlePhase.Fire, TacticalBattleLogKind.FireSkipped, "pilot", "contact") { SkipReason = TacticalFireSkipReason.Tracking };
        foreach (int turn in new[] { 1, 2 }) Assert.Contains("Track → contact", BattleLogFormatter.Body(step with { Turn = turn }));
        var shot = new TacticalShotSnapshot(3, "pilot", "contact", default, default, .8, false, 0, false, false, false)
        {
            Aimed = true,
            Factors = new TacticalHitFactors(60, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0) { CommandBonus = 20 }
        };
        var last = step with { Turn = 3, Kind = TacticalBattleLogKind.ShotMissed, Shot = new(.8, false) { ResolvedShot = shot } };
        Assert.Contains("Aim", BattleLogFormatter.Body(last));
        Assert.Contains("+20", BattleLogFormatter.Body(last));
        Assert.DoesNotContain("+20", BattleLogFormatter.Body(step));
    }
}
