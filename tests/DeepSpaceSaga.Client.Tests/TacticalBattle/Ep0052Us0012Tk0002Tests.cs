using DeepSpaceSaga.Client.Tests.TacticalBattle.View;
using DeepSpaceSaga.Client.UI.Screens.TacticalBattle;
using DeepSpaceSaga.Contracts;
namespace DeepSpaceSaga.Client.Tests.TacticalBattle;

[Collection("InterfaceLog")]
public class Ep0052Us0012Tk0002Tests
{
    [Theory]
    [InlineData(TacticalBattlePhase.Move, false, true)]
    [InlineData(TacticalBattlePhase.Move, true, false)]
    [InlineData(TacticalBattlePhase.Fire, false, false)]
    [InlineData(TacticalBattlePhase.Over, false, false)]
    public async Task StopMatrix(TacticalBattlePhase phase, bool shot, bool active)
    {
        await using var scene = await Ep0019Scenes.Create("1-move-no-hover");
        var b = scene.Frame.Battle; var m = scene.Frame.Movement!;
        var control = new ApproachController();
        Assert.True(control.Start(b, m)); Assert.True(control.Reserve(b, m));
        Assert.False(control.Reserve(b, m));
        var carrier = b.Units.First(u => u.Kind == TacticalUnitKind.Carrier && u.Side == b.PlayerSide);
        var next = b with
        {
            Turn = b.Turn + 1,
            Revision = b.Revision + 1,
            Phase = phase,
            FireSkipped = phase == TacticalBattlePhase.Move,
            Shots = shot ? [new(b.Turn, "enemy", carrier.Id, default, default, .4, false, 0, false, false, false)] : []
        };
        control.Observe(new(control.Pending!.CommandId, true, default, phase, next, []));
        Assert.Equal(active, control.Active);
        Assert.Null(control.Pending);
    }
    [Fact]
    public async Task LateResponse()
    {
        await using var scene = await Ep0019Scenes.Create("1-move-no-hover");
        var b = scene.Frame.Battle; var m = scene.Frame.Movement!;
        var control = new ApproachController();
        Assert.True(control.Start(b, m)); Assert.False(control.Start(b, m)); control.Stop();
        Assert.False(control.Reserve(b, m)); control.Start(b, m); control.Reserve(b, m);
        var request = control.Pending!;
        control.Stop();
        control.Observe(new(request.CommandId, true, default, b.Phase, b, []));
        Assert.False(control.Active);
        control.Start(b, m); control.Reserve(b, m);
        control.Observe(new(request.CommandId, true, default, b.Phase, b with { BattleId = "other" }, []));
        Assert.False(control.Active);
        control.Start(b, m); control.Reserve(b, m); control.Observe(null);
        Assert.False(control.Active);
    }
}
