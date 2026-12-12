using DeepSpaceSaga.Engine.Content;
using DeepSpaceSaga.Contracts;
using System.Text.Json.Nodes;
using DeepSpaceSaga.Client.UI.Screens.Contracts;
using DeepSpaceSaga.Client.UI.Screens.Dialogue;

namespace DeepSpaceSaga.Client.Tests;

public sealed class Ep0049Us0002Tk0004Tests
{
    [Fact]
    public void PausedMap()
    {
        var dir = Path.Combine(TestPaths.ClientOutput, "Scenarios/Aurora");
        var package = ScenarioContent.Load(Path.Combine(dir, "scenario.json"), "aurora")!;
        var campaign = new DemoCampaignSnapshot(1, 1) { Aurora = new("course", "SPC-0002", "android", 10000, -18000) };
        foreach (var lang in new[] { "Russian", "English" })
        {
            using var scope = Localization.UseLocaleForTests(lang, lang == "Russian" ? package.Russian : package.English);
            var screen = new ContractsScreen(campaign: () => campaign);
            var row = screen.OpeningJournal!.Value;
            Assert.Contains(lang == "Russian" ? "Аврора" : "Aurora", row.Goal);
            Assert.Contains("-18000", row.NextStep);
            Assert.DoesNotContain("Refuel", row.Goal);
            var caption = DialogueCrewCaption.For("Astrid Lind", "Navigator", []);
            Assert.NotNull(caption.Duty); Assert.NotNull(caption.Name);
        }
    }
}
