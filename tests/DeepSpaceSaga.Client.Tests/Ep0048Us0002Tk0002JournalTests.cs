using DeepSpaceSaga.Client.UI.Screens.Contracts;
using DeepSpaceSaga.Client.UI.Screens.GameSession;
using DeepSpaceSaga.Contracts;
using DeepSpaceSaga.Motion;
using DeepSpaceSaga.Engine.Content;
using SkiaSharp;

namespace DeepSpaceSaga.Client.Tests;

public sealed class Ep0048Us0002Tk0002JournalTests
{
    [Fact]
    public async Task VerifyJournal()
    {
        var connection = new PoiMapSelectionTests.RecordingConnection();
        await using var handle = new GameSessionHandle(connection);
        var map = new GameSessionScreen(handle.Buffer, new LinearMotionPredictor(), handle);
        using var bitmap = new SKBitmap(1920, 1080);
        using var canvas = new SKCanvas(bitmap);
        ulong sequence = 0;
        foreach (var language in new[] { "English", "Russian" })
            foreach (bool aurora in new[] { true, false, true })
            {
                var name = aurora ? "Aurora" : "Demo";
                var package = ScenarioContent.Load(Path.Combine(TestPaths.ClientOutput, "Scenarios", name, "scenario.json"), name.ToLowerInvariant())!;
                using var locale = Localization.UseLocaleForTests(language, language == "Russian" ? package.Russian : package.English);
                var target = new OpeningInvestigationSnapshot(12000, 100, DemoOpeningPhase.Guidance, "station", aurora ? "Aurora X" : "Transit", "Demo.Opening.FindPilots", aurora ? "Aurora.Target" : "Demo.Opening.RefuelAt");
                var campaign = new DemoCampaignSnapshot(1, 1) { Story = new() { OpeningInvestigation = target } };
                var journal = new ContractsScreen(campaign: () => campaign).OpeningJournal!.Value;
                Assert.Contains(aurora ? (language == "Russian" ? "Аврора" : "Aurora") : "Transit", journal.NextStep);
                var snapshot = new AuthoritativeSnapshot(++sequence, 0, SimulationSpeed.Speed0, [new("ship", 0, 0, 0, 0, RenderObjectType: "PlayerShip"), new("station", 10000, 0, 0, 0, RenderObjectType: "Station")], "ship", DemoCampaign: campaign);
                handle.Buffer.Update(snapshot); map.Render(canvas, 1920, 1080);
                Assert.Equal(!aurora, map.OffscreenMarkerIds.Contains("demo-opening-outpost"));
                Assert.Contains("station", map.OffscreenMarkerIds);
                Assert.Equal(0, connection.Actions);
            }
    }
}
