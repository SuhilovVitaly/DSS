using DeepSpaceSaga.Engine.Content;
using DeepSpaceSaga.Contracts;
using System.Text.Json.Nodes;
using DeepSpaceSaga.Client.UI.Screens.TacticalBattle;
using DeepSpaceSaga.Client.UI.Portraits;

namespace DeepSpaceSaga.Client.Tests;

public sealed class Ep0049Us0001Tk0003Tests
{
    [Fact]
    public void SameCaptive()
    {
        var dir = Path.Combine(TestPaths.ClientOutput, "Scenarios/Aurora");
        var package = ScenarioContent.Load(Path.Combine(dir, "scenario.json"), "aurora")!;
        var campaign = new DemoCampaignSnapshot(1, 1, Start: new(1, "aurora", 1, "SPC-0002", [], "x")) { Opening = new(DemoOpeningPhase.Loot, "ambush") };
        foreach (string lang in new[] { "English", "Russian" })
        {
            using var scope = Localization.UseLocaleForTests(lang, lang == "Russian" ? package.Russian : package.English);
            Assert.Equal(lang == "Russian" ? "Андроид" : "Android", BattleResultsScreen.AndroidCaption(campaign, "ambush"));
            Assert.Null(BattleResultsScreen.AndroidCaption(campaign, "other"));
            foreach (var id in new[] { "second", "escape-pod/a" })
            {
                var pilot = new LootPilotSnapshot(id, "Vera", "Images/Persons/W10/Whole/Vera_Lisova/IVORYFLIGHT/portrait/fear.png", true, null);
                var row = Assert.Single(BattleResultsScreen.LootRows(new(id, "DisabledDrone", [], null, [], pilot)));
                Assert.Equal(id, row.Id); Assert.Equal(pilot.DisplayName, row.Name);
                using var portraits = new PrisonerPortraits(TestPaths.ClientOutput); Assert.NotNull(portraits.Get(pilot));
            }
        }
    }
}
