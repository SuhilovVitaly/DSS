using DeepSpaceSaga.Contracts;
using DeepSpaceSaga.Engine.Content;
using DeepSpaceSaga.Engine.Scenario;

namespace DeepSpaceSaga.Engine.Tests;

public sealed class Ep0053Us0022Tk0002Tests
{
    [Fact]
    public void MatrixAcceptance()
    {
        var folder = Directory.CreateDirectory(Path.Combine(Environment.GetEnvironmentVariable("DSS_VALIDATION_ROOT") ??
            Path.GetTempPath(), Guid.NewGuid().ToString("N"))).FullName;
        try
        {
            void RoundTrip(SimulationEngine engine)
            {
                string path = Path.Combine(folder, "campaign.json");
                var before = engine.CaptureSnapshot();
                var save = engine.CaptureSaveState();
                var json = ScenarioLoader.Serialize(save);
                if (save.GameState.DemoCampaign?.Knowledge != null)
                {
                    using var document = System.Text.Json.JsonDocument.Parse(json);
                    var data = document.RootElement.GetProperty("gameState").GetProperty("demoCampaign");
                    Assert.True(data.GetProperty("knowledge").GetRawText().Length > 2);
                    Assert.Equal(before.DemoCampaign!.WreckScan?.ChapterComplete == true, data.TryGetProperty("chapterComplete", out _));
                }
                File.WriteAllText(path, json);
                using var loaded = EngineContentLoader.CreateEngineFromSaveFile(AuroraFlow.Settings, path);
                var after = loaded.CaptureSnapshot();
                Assert.Equal(before.Scenario, after.Scenario);
                Assert.Equal(before.PlayerShipObjectId, after.PlayerShipObjectId);
                Assert.Equal(before.DemoCampaign?.Opening, after.DemoCampaign?.Opening);
                Assert.Equal(before.ActiveDialogue?.CurrentNodeId, after.ActiveDialogue?.CurrentNodeId);
                Assert.Equal(System.Text.Json.JsonSerializer.Serialize(before.ActiveDialogue?.Frame),
                    System.Text.Json.JsonSerializer.Serialize(after.ActiveDialogue?.Frame));
                Assert.Equal(before.PlayerCredits, after.PlayerCredits);
                Assert.Equal(before.DemoCampaign?.Lieutenant, after.DemoCampaign?.Lieutenant);
                Assert.Equal(before.DemoCampaign?.Shop?.Invitation, after.DemoCampaign?.Shop?.Invitation);
                Assert.Equal(before.DemoCampaign?.BattleResults?.BattleId, after.DemoCampaign?.BattleResults?.BattleId);
                Assert.Equal(before.DemoCampaign?.WreckScan, after.DemoCampaign?.WreckScan);
                Assert.Equal(before.Objects.Select(o => o.ObjectId), after.Objects.Select(o => o.ObjectId));
                File.WriteAllText(path, "{");
                Assert.ThrowsAny<Exception>(() => EngineContentLoader.CreateEngineFromSaveFile(AuroraFlow.Settings, path));
                Assert.Equal(before.PlayerCredits, engine.PlayerCredits);
            }
            using var old = AuroraFlow.Start();
            RoundTrip(old);
            AuroraFlow.Ready(old);
            RoundTrip(old);
            using var demo = EngineContentLoader.CreateEngineFromScenarioFile(AuroraFlow.Settings,
                AuroraFlow.Root + "Scenarios/Demo/scenario.json");
            RoundTrip(demo);
            using var game = ChapterFlow.Start();
            RoundTrip(game);
            ChapterFlow.Ready(game);
            RoundTrip(game);
            using var chapter = ChapterFlow.Start();
            ChapterFlow.Confine(chapter);
            RoundTrip(chapter);
            var slot = chapter.CaptureSaveState();
            var world = slot.GameState;
            var data = world.DemoCampaign!;
            var forged = data with { Confinement = data.Confinement! with { PrisonerId = "prisoner:another" } };
            Assert.Throws<ScenarioException>(() => chapter.LoadScenario(slot with { GameState = world with { DemoCampaign = forged } }, true));
            Assert.Equal(data.Confinement, chapter.CaptureSaveState().GameState.DemoCampaign!.Confinement);
            ChapterFlow.Choose(chapter, "wake");
            RoundTrip(chapter);
            using var port = ChapterFlow.Start();
            ChapterFlow.Freeport(port);
            RoundTrip(port);
            ChapterFlow.Trip(port);
            RoundTrip(port);
            ChapterFlow.Funds(port, 2000);
            var exchange = ChapterFlow.Order(port, "hull", ShopAction.Exchange);
            Assert.True(port.ExecuteDemoCampaign(exchange).Applied);
            RoundTrip(port);
            Assert.False(port.ExecuteDemoCampaign(exchange with { CommandId = "stale" }).Applied);
            ChapterFlow.Fit(port, "wreck");
            ChapterFlow.At(port, 160000, 490240);
            RoundTrip(port);
            var state = port.CaptureSnapshot().DemoCampaign!;
            Assert.True(port.ExecuteDemoCampaign(new ScanWrecksCommand("scan", state.Revision,
                state.WreckScan!.BeaconId, state.WreckScan.ModuleId!)).Applied);
            RoundTrip(port);
        }
        finally { Directory.Delete(folder, true); }
    }
}
