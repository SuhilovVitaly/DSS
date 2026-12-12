using DeepSpaceSaga.Contracts;
using DeepSpaceSaga.Engine.TacticalBattle;
namespace DeepSpaceSaga.Engine.Tests.TacticalBattle;

public class Ep0052Us0009Tk0002Tests
{
    [Theory]
    [InlineData(29.99, true)]
    [InlineData(30, true)]
    [InlineData(30.01, false)]
    public void LandingBoundary(double distance, bool lands)
    {
        using var engine = SessionTests.CloseFireEngine();
        var b = engine.TacticalBattleSessionForTests!.Battle;
        var d = b.Drones[0];
        var home = b.Carriers.Single(c => c.Id == d.OriginCarrierId);
        d.Hull--; d.Returning = true;
        home.Pose = new(0, 0, 0);
        d.Pose = new(distance, 0, 0);
        b.Firing((_, _) => new(null, false));
        Assert.Equal(lands, d.Status == TacticalDroneStatus.Recovered);
        Assert.Equal(lands, b.Result is not null);
        Assert.Equal(3, TacticalBattleSnapshotBuilder.Losses(b).Single(l => l.Side == d.Side).Count);
        if (lands) { Assert.Equal(TacticalOutcomeKind.B, b.Result!.Kind); Assert.Equal(3, b.Result.Losses[0]); }
    }
    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void PersistentWing(bool destroyed)
    {
        using var fixture = new Ep0029Us0007Tk0002Tests();
        using var engine = fixture.StartBattle(out var id);
        var b = engine.TacticalBattleSessionForTests!.Battle;
        var d = b.ActiveDrones("A").First();
        var home = b.ActiveCarriers("A").Single();
        b.Movement();
        foreach (var u in b.ActiveDrones("A").Take(2))
        {
            u.Hull--; u.Returning = true; u.Pose = home.Pose; u.AmmoCurrent = 8;
        }
        b.Firing((_, _) => new(null, false));
        Assert.Equal(2, b.Drones.Count(u => u.Status == TacticalDroneStatus.Recovered));
        if (destroyed) home.Hull = 0;
        b.CheckVictory();
        Assert.Equal(destroyed, d.IsLoss);
        var exit = engine.ExitTacticalBattle(new("exit", id));
        Assert.Equal(destroyed ? 2 : 0, exit.Settlement!.LostDroneIds.Length);
        using var loaded = Ep0029Us0007Tk0002Tests.Restore(engine.CaptureSaveState());
        var unit = loaded.CaptureSnapshot().CarrierOperations!.OwnedDrones.Single(u => u.Id == d.Id);
        if (destroyed) Assert.Contains("destroyed", unit.ReadinessReasons);
        else { Assert.Equal(8, unit.AmmoCurrent); Assert.Equal(99, unit.CurrentHull); }
    }
}
