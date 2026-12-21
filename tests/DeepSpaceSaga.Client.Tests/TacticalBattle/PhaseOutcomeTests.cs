using DeepSpaceSaga.Client.Tests.TacticalBattle.View;
using DeepSpaceSaga.Client.UI.Screens;
using DeepSpaceSaga.Client.UI.Screens.TacticalBattle;
using DeepSpaceSaga.Contracts;
using Silk.NET.Input;

namespace DeepSpaceSaga.Client.Tests.TacticalBattle;

[Collection("InterfaceLog")]
public sealed class PhaseOutcomeTests
{
    [Fact]
    public async Task Outcome_panel_and_navigation_match_reference()
    {
        await using var scene = await Ep0019Scenes.Create("5-outcome");
        var battle = Assert.IsType<TacticalBattleSnapshot>(scene.Fixture.Engine.GetTacticalBattleState());
        var outcome = Assert.IsType<TacticalOutcomeSnapshot>(battle.Outcome);
        Assert.Equal(TacticalBattlePhase.Over, battle.Phase);
        Assert.Equal(battle.PlayerSide, outcome.Kind.ToString());
        var reason = Assert.Single(outcome.Reasons);
        Assert.Equal(TacticalOutcomeReasonCode.CarrierDestroyed, reason.Kind);
        Assert.Equal("Логово", reason.CarrierId);

        // Count launches including absorbed shots, excluding skipped fire.
        var terminal = Assert.Single(battle.Log, e => e.Kind == TacticalBattleLogKind.Outcome);
        Assert.Equal(terminal.Turn, outcome.Turns);
        var shots = battle.Log.Where(e => e.Shot != null).ToArray();
        Assert.Equal(shots.LongLength, outcome.Statistics.Shots);
        Assert.Equal(shots.LongCount(e => e.Kind is TacticalBattleLogKind.ShotHit or TacticalBattleLogKind.RearKill),
            outcome.Statistics.Hits);

        int LostDrones(string side) => battle.Units.Count(u => u.Side == side && u.Kind == TacticalUnitKind.Drone &&
            u.State is TacticalUnitState.Destroyed or TacticalUnitState.Disabled);
        var own = Assert.Single(outcome.Losses, l => l.Side == battle.PlayerSide);
        var enemy = Assert.Single(outcome.Losses, l => l.Side != battle.PlayerSide);
        Assert.Equal(LostDrones(own.Side), own.Count);
        Assert.Equal(LostDrones(enemy.Side), enemy.Count);

        using var locale = Localization.UseLocaleForTests("Russian");
        using var bitmap = scene.Render();
        var screen = scene.Screen;
        string[] expected =
        [
            "ПОБЕДА", "носитель Логово уничтожен",
            "Ходов", outcome.Turns.ToString(),
            "Выстрелов", outcome.Statistics.Shots.ToString(),
            "Попаданий", outcome.Statistics.Hits.ToString(),
            "Потери", $"свои {own.Count} · враг {enemy.Count}"
        ];
        var texts = screen.Layout.Texts.Select(t => t.Text);
        Assert.Equal(expected, texts.SkipWhile(text => text != "ПОБЕДА").Take(expected.Length));
        Assert.Contains("Результаты боя", texts);
        Assert.DoesNotContain("button:new", screen.Layout.Rects.Keys);
        var button = screen.ResultsBounds;
        Assert.False(button.IsEmpty);
        var action = screen.OnMouseDown(button.MidX, button.MidY, MouseButton.Left);
        Assert.Equal(ScreenEvent.OpenBattleResults, action);
        await scene.Fixture.Route(action);
        var results = Assert.IsType<BattleResultsScreen>(scene.Fixture.Screens.Current);
        Assert.Equal(battle.BattleId, results.Flow.State?.BattleId);
    }

    [Fact]
    public async Task Seed_one_replays_the_same_shots_and_outcome()
    {
        static async Task<(TacticalOutcomeSnapshot Outcome, TacticalShotSnapshot[] Shots)> Play()
        {
            await using var scene = await Ep0019Scenes.Create("5-outcome");
            var battle = Assert.IsType<TacticalBattleSnapshot>(scene.Fixture.Engine.GetTacticalBattleState());
            Assert.Equal(1, battle.Seed);
            var outcome = Assert.IsType<TacticalOutcomeSnapshot>(battle.Outcome);
            var shots = battle.Log.Where(e => e.Shot != null)
                .Select(e => Assert.IsType<TacticalShotSnapshot>(e.Shot!.ResolvedShot)).ToArray();
            Assert.NotEmpty(shots);
            return (outcome, shots);
        }

        var first = await Play();
        var replay = await Play();
        Assert.Equal(first.Outcome.Kind, replay.Outcome.Kind);
        Assert.Equal(first.Outcome.Turns, replay.Outcome.Turns);
        Assert.Equal(first.Outcome.RandomCalls, replay.Outcome.RandomCalls);
        Assert.Equal(first.Outcome.Reasons.AsSpan(), replay.Outcome.Reasons.AsSpan());
        Assert.Equal(first.Outcome.Losses.AsSpan(), replay.Outcome.Losses.AsSpan());
        Assert.Equal(first.Shots, replay.Shots);
    }
}
