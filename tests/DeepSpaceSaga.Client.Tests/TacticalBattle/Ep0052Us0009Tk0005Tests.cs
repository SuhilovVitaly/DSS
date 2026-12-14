using DeepSpaceSaga.Client.Tests.TacticalBattle.View;
using DeepSpaceSaga.Client.UI.Screens.TacticalBattle;
using DeepSpaceSaga.Contracts;
using System.Collections.Immutable;
namespace DeepSpaceSaga.Client.Tests.TacticalBattle;

[Collection("InterfaceLog")]
public class Ep0052Us0009Tk0005Tests
{
    [Fact]
    public async Task RecoveryScene()
    {
        await using var scene = await Ep0019Scenes.Create("1-move-no-hover");
        var frame = scene.Frame;
        var orders = new TacticalBattleOrders(); orders.Observe(frame.Battle);
        var m = orders.Capture(); var row = m.SelectedOrder!;
        var preview = m with { Orders = [row with { Order = row.Order with { ReturnToCarrier = true } }] };
        var zone = TacticalBattleMapRenderer.LandingZone(frame with { Movement = preview })!.Value;
        Assert.Equal(frame.View.Project(TacticalBattleOrders.Home(frame.Battle, row.Unit)!.Pose), zone.Center);
        Assert.Equal((float)(30 * frame.View.PixelsPerUnit), zone.Radius);
        Assert.Contains(row.Unit, TacticalBattleMapRenderer.VisibleUnits(frame));
    }
    [Theory]
    [InlineData("English")]
    [InlineData("Russian")]
    public async Task RecoveredResults(string locale)
    {
        using var scope = Localization.UseLocaleForTests(locale);
        await using var scene = await Ep0019Scenes.Create("5-outcome");
        var b = scene.Frame.Battle;
        var d = b.Units.First(u => u.Side == b.PlayerSide && u.Kind == TacticalUnitKind.Drone);
        var recovered = d with { State = TacticalUnitState.Recovered };
        b = b with { Units = b.Units.Replace(d, recovered) };
        Assert.DoesNotContain(recovered, TacticalBattleMapRenderer.VisibleUnits(scene.Frame with { Battle = b }));
        Assert.Equal(BattleFormat.Localize("Command.OnBoard"), PilotCardModel.State(recovered));
        var results = scene.Frame with { Battle = b, Salvo = new(false, false, [], [new(recovered, 0, 0, true)]) };
        Assert.Contains(BattleFormat.Localize("Command.OnBoard"), TacticalBattleForecastTab.BuildText(results));
        var summary = BattleResultsScreen.Summary.From(b, null, null)!;
        Assert.Contains(d.Id, summary.Recovered);
        Assert.Equal(summary, BattleResultsScreen.Summary.From(b, null, null));
        Assert.Empty(BattleResultsScreen.Summary.From(b with { Units = b.Units.Replace(recovered, d with { State = TacticalUnitState.Destroyed }) }, null, null)!.Recovered);
    }
}
