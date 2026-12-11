using DeepSpaceSaga.Client.UI.Screens.TacticalBattle;
using DeepSpaceSaga.Contracts;

namespace DeepSpaceSaga.Client.Tests;

public class DemoEp0043Us0003Tk0005Tests
{
    private static LootObjectSnapshot Pod(bool captured) => new("pod", LootSourceKinds.EscapePod, [], null, [],
        new("pilot", "Pirate", null, true, null, captured));

    [Fact]
    public void ResultsRequireCaptureBeforeExit()
    {
        var required = new LootSessionSnapshot("ambush", LootPhases.Open, [Pod(false)], false) { RequiresPrisonerBeforeExit = true };
        Assert.Equal(BattleResultsScreen.LootStep.Pilots, BattleResultsScreen.FirstStep(required));
        var after = required with { RequiresPrisonerBeforeExit = false, Objects = [Pod(true)] };
        Assert.Equal(BattleResultsScreen.LootStep.Components, BattleResultsScreen.FirstStep(after));
    }

    [Fact]
    public void EscapePodUsesExistingArrestAction()
    {
        var row = Assert.Single(BattleResultsScreen.LootRows(Pod(false)));
        Assert.Equal(BattleResultsScreen.RowKind.Pilot, row.Kind);
        Assert.True(row.Enabled);
        Assert.False(Assert.Single(BattleResultsScreen.LootRows(Pod(true))).Enabled);
    }
}
