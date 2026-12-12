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

    [Theory]
    [InlineData("Russian", 10)]
    [InlineData("English", 20)]
    public async Task ChangedTargetStartsNewSeriesAndTurnControlsBothPredictions(string locale, int bonus)
    {
        using var scope = Localization.UseLocaleForTests(locale);
        await using var scene = await Ep0019Scenes.Create("1-move-no-hover");
        var battle = scene.Frame.Battle with { Anomalies = [] };
        var orders = new TacticalBattleOrders();
        orders.Observe(battle);
        var movement = orders.Capture();
        var row = movement.SelectedOrder!;
        var target = battle.Units.First(u => u.Side != battle.PlayerSide && u.Kind == TacticalUnitKind.Carrier)
            with
        { Pose = new(50, 0, 0), Maneuver = 0 };
        var drone = row.Unit with
        {
            TrackingTargetId = target.Id,
            TrackingBreak = "Changed",
            TrackingBonus = bonus,
            Accuracy = 10,
            Build = row.Unit.Build! with { HitBonus = 0, RangeBonus = 0, Range = 100 }
        };
        battle = battle with { Units = [drone, target] };
        string? text = MovementContacts.Tracking(battle, drone);
        Assert.Contains(BattleFormat.Localize("Command.Changed"), text);
        Assert.Contains(bonus.ToString(), text);
        Check(30, target.Id, .60 + bonus / 100d);
        Check(-30.01, target.Id, .60);
        Check(0, "other", .60);

        void Check(double turn, string id, double expected)
        {
            var test = row with { Unit = drone with { TrackingTargetId = id }, Order = row.Order with { Turn = turn }, Path = [new(0, 0, 0)] };
            Assert.Equal(expected, MovementContacts.Evaluate(battle, test, target).Chance!.Value, 10);
            var prediction = TacticalBattleForecastTab.PredictMovement(battle, movement with { Orders = [test] });
            Assert.Equal(expected, Assert.Single(Assert.Single(prediction).Outgoing).Chance, 10);
        }
    }
}
