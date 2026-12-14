using DeepSpaceSaga.Client.Tests.TacticalBattle.View;
using DeepSpaceSaga.Client.UI.Screens.TacticalBattle;
using DeepSpaceSaga.Contracts;
using DeepSpaceSaga.Motion.TacticalBattle;

namespace DeepSpaceSaga.Client.Tests.TacticalBattle;

[Collection("InterfaceLog")]
public sealed class RearExposureTests
{
    [Fact]
    public async Task FullyCoveredMovingShooterDoesNotTriggerUnboundedRayTests()
    {
        await using var scene = await Ep0019Scenes.Create("1-move-no-hover");
        var source = scene.Frame.Battle;
        var enemy = source.Units.First(u => u.Kind == TacticalUnitKind.Drone && u.Side != source.PlayerSide);
        enemy = enemy with
        {
            Speed = 45,
            Pose = new(307.41349274343, 355.468319441004, -1.68758994079121),
            Limits = new(401, 1.8952618453865338, 45, 82.90523690773068, 17.057356608478806, 56.85785536159601),
            AmmoCurrent = 6,
            Jammed = false,
            Build = enemy.Build! with { Range = 110, ArcDegrees = 55 }
        };
        var end = new TacticalPose(345.80633965083604, 404.3453050644298, 45.72713712572869);
        var battle = source with
        {
            Anomalies = [new("cloud", TacticalAnomalyKindCode.Heat, [new(340, 385, 150, 100, 100, 0)])],
            Rules = source.Rules with { Anomalies = new(170, 100, 200) }
        };

        Assert.Equal("Uncertain", MovementContacts.Rear(battle, end, enemy));
        Assert.Equal("Rear", MovementContacts.Rear(battle with { Anomalies = [] }, end, enemy));
    }

    [Fact]
    public async Task ExhaustedExactWitnessStopsSubdivisionAndDoesNotReportSafety()
    {
        await using var scene = await Ep0019Scenes.Create("1-move-no-hover");
        var battle = scene.Frame.Battle;
        var enemy = battle.Units.First(u => u.Kind == TacticalUnitKind.Drone && u.Side != battle.PlayerSide);
        var envelope = new ManeuverEnvelope(enemy, battle.Rules);
        var exact = new HashSet<TacticalPose>();
        var result = envelope.Classify(cell =>
        {
            if (cell.Radius != 0) return Access.Unknown;
            Assert.True(exact.Add(cell.Center), "Child sampled its parent's witness again");
            return exact.Count < 11 ? Access.Impossible : Access.Unknown;
        }, witnessOnly: true);
        Assert.Equal(Access.Unknown, result);
        Assert.Equal(11, exact.Count);
    }

    [Fact]
    public async Task RayBudgetIsInclusiveAndNeverReducesTheConfiguredSampleCount()
    {
        await using var scene = await Ep0019Scenes.Create("1-move-no-hover");
        var source = scene.Frame.Battle;
        var shooter = source.Units.First(u => u.Kind == TacticalUnitKind.Drone && u.Side != source.PlayerSide);
        shooter = shooter with
        {
            Speed = 0,
            Limits = new(1, 1, 0, 0, 0, 0),
            Pose = new(-50, 0, 0),
            AmmoCurrent = 1,
            Jammed = false,
            Build = shooter.Build! with { Range = 100, ArcDegrees = 20 }
        };
        string? Check(int samples) => MovementContacts.Rear(source with
        {
            Rules = source.Rules with { Anomalies = new(170, 100, samples) },
            Anomalies = [new("heat", TacticalAnomalyKindCode.Heat, [new(0, 0, 100, 1000, 1000, 0)])]
        }, new(0, 0, 0), shooter);

        // One field evaluation is reserved for dust at the shooter's pose.
        Assert.Equal("Absorbed", Check(MovementContacts.FieldSamplesPerArc - 1));
        Assert.Equal("Uncertain", Check(MovementContacts.FieldSamplesPerArc));
    }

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
