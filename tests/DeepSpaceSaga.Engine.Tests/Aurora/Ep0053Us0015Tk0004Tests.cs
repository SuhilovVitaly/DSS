using DeepSpaceSaga.Contracts;
using DeepSpaceSaga.Engine.LocalClient;
using DeepSpaceSaga.Engine.Scenario;

namespace DeepSpaceSaga.Engine.Tests;

public sealed class Ep0053Us0015Tk0004Tests
{
    [Fact]
    public async Task TransferAcceptance()
    {
        var folder = Directory.CreateDirectory(Path.Combine(Environment.GetEnvironmentVariable("DSS_VALIDATION_ROOT") ??
            Path.GetTempPath(), Guid.NewGuid().ToString("N"))).FullName;
        try
        {
            using var game = ChapterFlow.Start();
            ChapterFlow.Freeport(game);
            ChapterFlow.Trip(game);
            ChapterFlow.Funds(game, 1300);
            await using var local = new LocalGameSessionConnection(game, folder);
            var order = ChapterFlow.Order(game, "hull", ShopAction.Exchange);
            local.SaveStageForTests = stage => { if (stage == "before_replace") throw new IOException(); };
            await Assert.ThrowsAsync<IOException>(async () => await local.ExecuteDemoCampaignAsync(order));
            Assert.Empty(Directory.GetFiles(folder, "*.tmp"));
            local.SaveStageForTests = null;
            Assert.True((await local.ExecuteDemoCampaignAsync(order)).Applied);
            string path = Path.Combine(folder, SaveSlotNaming.ToFileName(SaveSlotNaming.ContinuationSlotId));
            var save = ScenarioLoader.LoadFromJson(File.ReadAllText(path), true, true);
            Assert.Equal(100, save.GameState.PlayerTokens);
            game.LoadScenario(save, true);
            Assert.Null(ChapterFlow.Store(game).Invitation);
            Assert.True(ChapterFlow.Store(game).LightCarrier);
            Assert.True((await local.ExecuteDemoCampaignAsync(order)).Applied);
            Assert.Equal(100, game.PlayerCredits);
        }
        finally { Directory.Delete(folder, true); }
    }
}
