using DeepSpaceSaga.Client.Tests.TacticalBattle.View;
using DeepSpaceSaga.Client.UI.Screens.TacticalBattle;
using DeepSpaceSaga.Contracts;
using DeepSpaceSaga.Motion.TacticalBattle;

namespace DeepSpaceSaga.Client.Tests.TacticalBattle;

[Collection("InterfaceLog")]
public sealed class RearExposureTests
{
    [Fact]
    public async Task RearRequiresOneFeasibleArmedShooterPose()
    {
        await using var scene = await Ep0019Scenes.Create("1-move-no-hover");
        var battle = scene.Frame.Battle with { Anomalies = [] };
        var enemy = battle.Units.First(u => u.Kind == TacticalUnitKind.Drone && u.Side != battle.PlayerSide);
        enemy = enemy with
        {
            Speed = 0,
            Limits = new(1, 1, 0, 0, 0, 0),
            AmmoCurrent = 1,
            Build = enemy.Build! with { Range = 100, ArcDegrees = 20 },
            Pose = new(-50, 0, 359)
        };
        string? Risk(TacticalUnitSnapshot e, double course = 0) => MovementContacts.Rear(battle, new(0, 0, course), e);
        Assert.Equal("Bonus", Risk(enemy, 30));
        Assert.Equal("Rear", Risk(enemy, 31));
        Assert.Equal("Rear", Risk(enemy, 45));
        Assert.Null(Risk(enemy, 46));
        Assert.Null(Risk(enemy with { Pose = new(-50, 0, 180) }));
        Assert.Null(Risk(enemy with { Pose = new(-101, 0, 0) }));
        Assert.Null(Risk(enemy with { Jammed = true }));
        Assert.Null(Risk(enemy with { AmmoCurrent = 0 }));
        var cloud = new TacticalAnomalySnapshot("d", TacticalAnomalyKindCode.Dust, [new(0, 0, 100, 3, 3, 0)]);
        battle = battle with { Anomalies = [cloud], Rules = battle.Rules with { Anomalies = new(170, 100, 200) } };
        Assert.Equal("Bonus", Risk(enemy));
        battle = battle with { Anomalies = [cloud with { Clumps = [new(-50, 0, 100, 3, 3, 0)] }] };
        Assert.Null(Risk(enemy));
        battle = battle with { Anomalies = [cloud with { Kind = TacticalAnomalyKindCode.Heat, Clumps = [new(0, 0, 100, 1000, 1000, 0)] }] };
        Assert.Equal("Absorbed", Risk(enemy));
        Assert.Equal("Uncertain", Risk(enemy with { Speed = 2, Limits = new(1, 1, 1, 3, 1, 0) }));
    }
}
