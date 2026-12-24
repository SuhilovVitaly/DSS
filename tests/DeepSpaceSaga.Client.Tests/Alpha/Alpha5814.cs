using DeepSpaceSaga.Client.UI;
using DeepSpaceSaga.Client.UI.Screens.TacticalBattle;
using DeepSpaceSaga.Contracts;

namespace DeepSpaceSaga.Client.Tests;

public class Alpha5814
{
    [Fact]
    public void LegacyLoss()
    {
        using var game = Alpha5813.Opening(false);
        var snapshot = game.CaptureSnapshot();
        var campaign = snapshot.DemoCampaign!;
        string id = campaign.BattleResults!.BattleId;
        ScenarioView legacy = new("aurora", 1, "loaded");
        Assert.Null(BattleResultsScreen.ChapterOutcome(legacy, campaign, id));
        Assert.False(SkiaWindow.ReturnsToMenu(legacy, campaign.Aurora!.Terminal, false));
        Assert.Equal("loss", BattleResultsScreen.ChapterOutcome(snapshot.Scenario, campaign, id));
        Assert.True(SkiaWindow.ReturnsToMenu(snapshot.Scenario, campaign.Aurora.Terminal, false));
    }
}
