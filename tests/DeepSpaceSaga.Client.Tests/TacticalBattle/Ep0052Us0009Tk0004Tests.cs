using DeepSpaceSaga.Client.Tests.TacticalBattle.View;
using DeepSpaceSaga.Client.UI.Screens.TacticalBattle;
using DeepSpaceSaga.Contracts;
using System.Collections.Immutable;
namespace DeepSpaceSaga.Client.Tests.TacticalBattle;

[Collection("InterfaceLog")]
public class Ep0052Us0009Tk0004Tests
{
    [Fact]
    public async Task ReturnDraft()
    {
        await using var scene = await Ep0019Scenes.Create("1-move-no-hover");
        var b = scene.Frame.Battle;
        var orders = new TacticalBattleOrders();
        orders.Observe(b);
        Assert.False(orders.ToggleReturn());
        var id = orders.Selected;
        orders.Observe(b with { Revision = b.Revision + 1, Units = b.Units.Select(u => u.Id == id ? u with { Hull = u.Hull - 1 } : u).ToImmutableArray() });
        Assert.True(orders.ToggleReturn());
        Assert.True(Assert.Single(orders.EditedOrders()).ReturnToCarrier);
        orders.Adjust(1, 1);
        Assert.True(orders.Capture().SelectedOrder!.Returning);
        Assert.True(orders.ToggleReturn());
        Assert.False(Assert.Single(orders.EditedOrders()).ReturnToCarrier);
        orders.RejectReturn();
        Assert.Null(orders.Capture().SelectedOrder!.Order.ReturnToCarrier);
    }
    [Fact]
    public async Task LastWingWarning()
    {
        await using var scene = await Ep0019Scenes.Create("1-move-no-hover");
        var b = scene.Frame.Battle;
        var orders = new TacticalBattleOrders(); orders.Observe(b);
        var frame = orders.Capture();
        var home = TacticalBattleOrders.Home(b, frame.Orders[0].Unit)!;
        var group = frame with { Orders = frame.Orders.Select(r => r with { Path = [home.Pose], Order = r.Order with { ReturnToCarrier = true } }).ToImmutableArray() };
        Assert.True(group.LastLanding(b));
        var first = group.Orders[0];
        Assert.False((group with { Orders = group.Orders.SetItem(0, first with { Path = [home.Pose, new(home.Pose.X + 31, home.Pose.Y, 0)] }) }).LastLanding(b));
    }
}
