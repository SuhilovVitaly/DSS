using DeepSpaceSaga.Client.UI.Screens;
using DeepSpaceSaga.Client.UI.Screens.TacticalBattle;
using DeepSpaceSaga.Contracts;
using DeepSpaceSaga.Motion.TacticalBattle;
using Silk.NET.Input;
using SkiaSharp;

namespace DeepSpaceSaga.Client.Tests.TacticalBattle;

[Collection("InterfaceLog")]
public sealed class ForecastTabTests
{
    [Fact]
    public async Task ForecastMarksEveryPlannedShotConditionalAndUsesNoFutureSteps()
    {
        await using var fixture = await BattleNavigationTests.Fixture.Create();
        var screen = await Start(fixture);
        for (int i = 0; i < 30 && screen.Flow.State?.Phase == TacticalBattlePhase.Move; i++)
            await fixture.Route(ScreenEvent.MoveTacticalBattle);
        fixture.AdvanceAnimation(TacticalBattleMovementAnimation.FireTransitionDurationMs);
        var frame = screen.CaptureFrame(1280, 720)!;
        string expected = TacticalBattleForecastTab.BuildText(frame);
        Assert.Contains(BattleFormat.Localize("FireConditional"), expected);
        Assert.Contains(BattleFormat.Localize("FireQueue"), expected);
        var future = new TacticalFireStepSnapshot(0, "secret-future", null, TacticalFireSkipReason.BattleEnded, null, [], [], null);
        Assert.Equal(expected, TacticalBattleForecastTab.BuildText(frame with { Battle = frame.Battle with { FireSteps = [future] } }));
        int previous = -1;
        foreach (var entry in frame.Battle.FireQueue)
        {
            int index = expected.IndexOf((entry.Index + 1) + ". " + entry.ShooterId, StringComparison.Ordinal);
            Assert.True(index > previous);
            previous = index;
        }
    }

    [Fact]
    public async Task MovementPredictionUsesSharedChanceIncludesCarrierAndSortsContacts()
    {
        await using var fixture = await BattleNavigationTests.Fixture.Create();
        var screen = await Start(fixture);
        var frame = screen.CaptureFrame(1280, 720)!;
        var order = frame.Movement!.SelectedOrder!;
        var own = order.Unit;
        var enemy = frame.Battle.Units.First(u => u.Side != frame.Battle.PlayerSide && u.Kind == TacticalUnitKind.Drone) with
        {
            Pose = new(65, 4, 180),
            Speed = 0
        };
        var carrier = frame.Battle.Units.First(u => u.Side != frame.Battle.PlayerSide && u.Kind == TacticalUnitKind.Carrier) with
        {
            Pose = new(90, 0, 0)
        };
        var battle = frame.Battle with { Units = [own, enemy, carrier] };
        var movement = frame.Movement with { Orders = [order with { Path = [new(0, 0, 0)] }] };
        var row = Assert.Single(TacticalBattleForecastTab.PredictMovement(battle, movement));
        Assert.Equal(2, row.Outgoing.Length);
        Assert.Equal(row.Outgoing.OrderByDescending(s => s.Chance), row.Outgoing);
        Assert.Equal(enemy.Id, Assert.Single(row.Incoming).Shooter);
        var expectedCarrier = row.Outgoing.Single(s => s.Target == carrier.Id);
        var gun = own.Build!;
        var h = battle.Rules.Hit;
        double expected = TacticalHitChance.Chance(new(h.Base, h.MinChance, h.MaxChance, h.RangeBonus, h.AnglePenalty, h.RearBonus, h.RearBonusArc),
            new(own.Accuracy, carrier.Maneuver, gun.HitBonus, gun.Range, gun.ArcDegrees, 90, 0, 0, false, 0, 0,
                battle.Rules.RearArc, gun.RangeBonus));
        Assert.Equal(expected, expectedCarrier.Chance);
        Assert.False(expectedCarrier.Rear);
    }



    [Fact]
    public async Task ContinuousAccessSeparatesTouchFromRangeAndAbsorption()
    {
        await using var fixture = await BattleNavigationTests.Fixture.Create();
        var frame = (await Start(fixture)).CaptureFrame(1280, 720)!;
        var row = frame.Movement!.SelectedOrder!;
        var gun = row.Unit.Build! with { Range = 100, ArcDegrees = 30 };
        row = row with { Path = [new(0, 0, 0)], Unit = row.Unit with { Build = gun, AmmoCurrent = 1 } };
        var battle = frame.Battle with { Anomalies = [] };
        var enemy = battle.Units.First(u => u.Side != battle.PlayerSide && u.Kind == TacticalUnitKind.Drone)
            with
        { Pose = new(90, 0, 0), Speed = 20, Limits = new(1, 1, 10, 30, 10, 0) };
        var touch = MovementContacts.Evaluate(battle, row, enemy);
        Assert.Equal(Access.Possible, touch.Access);
        Assert.Null(touch.Chance);
        Assert.Equal(Access.Impossible, MovementContacts.Evaluate(battle, row, enemy with { Pose = new(90.001, 0, 0) }).Access);
        enemy = enemy with { Pose = new(40, 0, 0) };
        Assert.Equal(Access.Guaranteed, MovementContacts.Evaluate(battle, row, enemy).Access);
        Assert.Equal("Empty", MovementContacts.Evaluate(battle, row with { Unit = row.Unit with { AmmoCurrent = 0 } }, enemy).Blocker);
        Assert.Equal("Jam", MovementContacts.Evaluate(battle, row with { Unit = row.Unit with { Jammed = true } }, enemy).Blocker);
        var carrier = battle.Units.First(u => u.Side != battle.PlayerSide && u.Kind == TacticalUnitKind.Carrier);
        foreach (var angle in new[] { 30.0, 30.001 })
        {
            var p = TacticalGeometry.Vec(angle, 50);
            var estimate = MovementContacts.Evaluate(battle, row, carrier with { Pose = new(p.X, p.Y, 0) });
            Assert.Equal(angle == 30 ? Access.Guaranteed : Access.Impossible, estimate.Access);
        }
        var cloud = new TacticalAnomalySnapshot("cloud", TacticalAnomalyKindCode.Heat, [new(0, 0, 100, 1000, 1000, 0)]);
        battle = battle with { Anomalies = [cloud], Rules = battle.Rules with { Anomalies = new(170, 100, 200) } };
        var absorbed = MovementContacts.Evaluate(battle, row, enemy);
        Assert.Equal(Access.Guaranteed, absorbed.Access);
        Assert.Equal(0d, absorbed.Chance);
        battle = battle with { Anomalies = [cloud with { Kind = TacticalAnomalyKindCode.Dust }] };
        Assert.Equal("Dust", MovementContacts.Evaluate(battle, row, enemy).Blocker);
    }

    private static async Task<TacticalBattleScreen> Start(BattleNavigationTests.Fixture fixture)
    {
        await fixture.Route(ScreenEvent.OpenTacticalBattle);
        var setup = Assert.IsAssignableFrom<TacticalBattleModalScreen>(fixture.Screens.Current);
        await setup.Flow.OptionsTask!;
        await fixture.Route(ScreenEvent.StartTacticalBattle);
        return Assert.IsType<TacticalBattleScreen>(fixture.Screens.Current);
    }

    private static void Save(SKBitmap bitmap)
    {
        if (Environment.GetEnvironmentVariable("DSS_VALIDATION_ROOT") is not { Length: > 0 } root) return;
        using var png = bitmap.Encode(SKEncodedImageFormat.Png, 100);
        using var file = File.Create(Path.Combine(root, "battle-forecast.png"));
        png.SaveTo(file);
    }
}
