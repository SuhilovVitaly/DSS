using DeepSpaceSaga.Client.Tests.TacticalBattle.View;
using DeepSpaceSaga.Client.UI.Screens.TacticalBattle;
using DeepSpaceSaga.Contracts;
namespace DeepSpaceSaga.Client.Tests.TacticalBattle;

[Collection("InterfaceLog")]
public class Ep0052Us0010Tk0003Tests
{
    [Fact]
    public async Task SpearCard()
    {
        await using var scene = await Ep0019Scenes.Create("2-fire");
        var b = scene.Frame.Battle;
        var r = scene.Frame.FirePlan!.Selected!;
        var d = r.Drone with { Build = r.Drone.Build! with { DamageMin = 40, DamageMax = 60 } };
        var target = b.Units.Single(u => u.Id == r.TargetId) with { Hull = 55, MaxHull = 55, Armor = 80 };
        var row = new TacticalFirePlanRow(d, new(d.Id, [new(target.Id, 1, 0, true, 1, .6)], target.Id), target.Id);
        b = b with { Units = [d, target], FireQueue = [new(0, d.Id, 1)], Incoming = [new(d.Id, target.Id, .6, 1, 0, true, 1)] };
        Assert.True(b.Rules.RearWeighted);
        var actual = TacticalSalvoForecast.Calculate(b, new([row], d.Id))!;
        Assert.Equal(.4, actual.Active, 10);
        Assert.Equal(1.0 / 7, actual.Destroyed, 10);
        Assert.Equal(.6 - 1.0 / 7, actual.Disabled, 10);
        Assert.Equal(actual.Destroyed, DefenseComparison.Risk(b, target, DefenseComparison.Mode.Standard)!.Value.Destroyed, 10);
    }
    [Fact]
    public async Task ReplayAndLegacy()
    {
        await using var scene = await Ep0019Scenes.Create("2-fire");
        var b = scene.Frame.Battle;
        var candidate = scene.Frame.FirePlan!.Selected!.Target! with { Rear = true, RearKillChance = .123 };
        Assert.DoesNotContain("12%", TacticalBattleFirePanel.CandidateCaption(candidate, b));
        Assert.Contains("12%", TacticalBattleFirePanel.CandidateCaption(candidate, b with { Rules = b.Rules with { RearWeighted = false } }));
        await using var replay = await Ep0019Scenes.Create("4-salvo-results");
        var snapshot = replay.Frame.Battle;
        var results = new TacticalBattleResults(snapshot, snapshot.Shots, [], 0, true);
        Assert.Same(snapshot, results.Project(0)); Assert.Same(snapshot, results.Project(1000));
    }
}
