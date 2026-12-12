using DeepSpaceSaga.Client.Tests.TacticalBattle.View;
using DeepSpaceSaga.Client.UI.Screens.TacticalBattle;
using DeepSpaceSaga.Contracts;
using DeepSpaceSaga.Motion.TacticalBattle;
using SkiaSharp;

namespace DeepSpaceSaga.Client.Tests.TacticalBattle;

[Collection("InterfaceLog")]
public sealed class EnemyReachTests
{
    [Fact]
    public async Task EveryEdgeUsesCurrentThrustAndSpeedSpecificTurn()
    {
        await using var scene = await Ep0019Scenes.Create("1-move-no-hover");
        var battle = scene.Frame.Battle;
        var drone = battle.Units.First(u => u.Kind == TacticalUnitKind.Drone) with
        {
            Pose = new(0, 0, 179),
            Speed = 80,
            Limits = new(100, 1, 50, 110, 15, 60)
        };
        var domain = new ManeuverEnvelope(drone, battle.Rules);
        Assert.Equal(65, domain.Low);
        Assert.Equal(95, domain.High);
        Assert.True(domain.Limit(95) < domain.Limit(65));
        Assert.Contains(domain.Outline(), p => p.Speed == 65 && p.Turn == -domain.Limit(65));
        Assert.Contains(domain.Outline(), p => p.Speed == 95 && p.Turn == domain.Limit(95));
        foreach (var p in domain.Outline())
        {
            Assert.InRange(Math.Abs(p.Turn), 0, domain.Limit(p.Speed));
            Assert.Equal(TacticalGeometry.Path(new(0, 0, 179), p.Speed, p.Turn, battle.Rules.Substeps)[^1], p.Pose);
            Assert.True(p.Pose.X < -30);
        }
        var damaged = new ManeuverEnvelope(drone with { Limits = drone.Limits with { MaxSpeed = 60, Change = 0, Turn = 0 } }, battle.Rules);
        Assert.Equal(60, damaged.Straight.Speed);
        Assert.Equal(damaged.Straight, Assert.Single(damaged.Outline().Distinct()));
    }

    [Fact]
    public async Task OnlyCurrentEnemyHoverPaintsWithoutChangingOrders()
    {
        await using var scene = await Ep0019Scenes.Create("1-move-no-hover");
        var f = scene.Frame;
        var drone = f.Battle.Units.First(u => u.Kind == TacticalUnitKind.Drone && u.Side != f.Battle.PlayerSide);
        var hover = f with { HoverUnitId = drone.Id, HoverPoint = f.View.Project(drone.Pose) };
        var reach = Assert.IsType<ManeuverEnvelope>(ManeuverEnvelope.Hovered(hover));
        Assert.Null(ManeuverEnvelope.Hovered(hover with { Pending = true }));
        Assert.Null(ManeuverEnvelope.Hovered(hover with { HoverPoint = null }));
        Assert.Null(ManeuverEnvelope.Hovered(hover with { Movement = null }));
        Assert.Null(ManeuverEnvelope.Hovered(hover with { HoverUnitId = f.Movement!.Selected }));
        Assert.Null(ManeuverEnvelope.Hovered(hover with { Battle = f.Battle with { Phase = TacticalBattlePhase.Fire } }));
        Assert.Equal(reach.Outline(), ManeuverEnvelope.Hovered(hover with { Battle = f.Battle with { Suggestions = [], FireSteps = [] } })!.Outline());
        using var bitmap = new SKBitmap(1280, 720);
        using var canvas = new SKCanvas(bitmap);
        var layout = new BattleLayout();
        BattleDesign.Recording = layout;
        try { TacticalBattleMapRenderer.Draw(canvas, hover); }
        finally { BattleDesign.Recording = null; }
        Assert.True(layout.Rects["enemy-reach"].Width > 0);
        Assert.Same(f.Movement, scene.Frame.Movement);
    }
}
