using DeepSpaceSaga.Client.UI.Screens.TacticalBattle;
using DeepSpaceSaga.Contracts;
using DeepSpaceSaga.Engine.Content;

namespace DeepSpaceSaga.Client.Tests;

public sealed class Ep0053Us0006Tk0004Tests
{
    [Fact]
    public void ResultAcceptance()
    {
        var package = ScenarioContent.Load(Path.Combine(TestPaths.ClientOutput, "Scenarios/AuroraV2/scenario.json"), "aurora")!;
        DemoCampaignSnapshot campaign = new(1, 1, Start: new(1, "aurora", 1, "port", [new("port", "freeport")], "research"))
        { Opening = new(DemoOpeningPhase.Loot, "opening") };
        foreach (var language in new[] { "Russian", "English" })
        {
            using var scope = Localization.UseLocaleForTests(language, language == "Russian" ? package.Russian : package.English);
            Assert.Null(BattleResultsScreen.AndroidCaption(campaign, "opening"));
            Assert.True(BattleResultsScreen.ChapterCustody(campaign, "opening"));
            Assert.False(BattleResultsScreen.ChapterCustody(campaign, "other"));
            Assert.DoesNotContain(language == "Russian" ? "андроид" : "android", Localization.Get("Aurora.Captive.Human"), StringComparison.OrdinalIgnoreCase);
        }
    }
}
