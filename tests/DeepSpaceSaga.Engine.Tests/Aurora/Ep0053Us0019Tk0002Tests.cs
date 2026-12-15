using DeepSpaceSaga.Contracts;
using DeepSpaceSaga.Engine.LocalClient;

namespace DeepSpaceSaga.Engine.Tests;

public sealed class Ep0053Us0019Tk0002Tests
{
    [Fact]
    public async Task DetectAcceptance()
    {
        using var game = ChapterFlow.Start();
        ChapterFlow.BuyHull(game);
        ChapterFlow.Fit(game, "optical");
        Assert.Equal("scanner", game.CaptureSnapshot().DemoCampaign!.WreckScan!.Blocker);
        ChapterFlow.Fit(game, "wreck", action: ShopAction.Replace);
        var docked = game.CaptureSaveState();
        game.LoadScenario(docked with
        {
            GameState = docked.GameState with
            {
                SpaceObjects = docked.GameState.SpaceObjects.Select(o => o.ObjectId == docked.GameState.PlayerShipObjectId
                    ? o with { Modules = o.Modules!.Select(m => m.ModuleId == "platform-1" ? m with { PowerState = "Off" } : m).ToArray() }
                    : o).ToArray()
            }
        }, true);
        Assert.Equal("scanner", game.CaptureSnapshot().DemoCampaign!.WreckScan!.Blocker);
        foreach (int units in new[] { 101, 99, 100 })
        {
            game.LoadScenario(docked, true);
            ChapterFlow.At(game, 160000 + units, 490240);
            var snapshot = game.CaptureSnapshot();
            Assert.DoesNotContain(snapshot.Objects, o => o.ObjectId == "AR-WRECKS");
            var state = snapshot.DemoCampaign!.WreckScan!;
            var request = new ScanWrecksCommand("scan", snapshot.DemoCampaign.Revision, state.BeaconId, state.ModuleId!);
            Assert.False(game.ExecuteDemoCampaign(request with { CommandId = "wrong", BeaconId = "fleet-17b" }).Applied);
            Assert.False(game.ExecuteDemoCampaign(request with { CommandId = "fake", ModuleId = "platform-2" }).Applied);
            if (units == 100)
            {
                var folder = Path.Combine(Environment.GetEnvironmentVariable("DSS_VALIDATION_ROOT") ?? Path.GetTempPath(),
                    Guid.NewGuid().ToString("N"));
                Directory.CreateDirectory(folder);
                try
                {
                    await using var local = new LocalGameSessionConnection(game, folder);
                    local.SaveStageForTests = s => { if (s == "before_replace") throw new IOException(); };
                    await Assert.ThrowsAsync<IOException>(async () => await local.ExecuteDemoCampaignAsync(request));
                    local.SaveStageForTests = null;
                    Assert.True((await local.ExecuteDemoCampaignAsync(request)).Applied);
                }
                finally { Directory.Delete(folder, true); }
            }
            Assert.Equal(units <= 100, game.ExecuteDemoCampaign(request).Applied);
            if (units > 100) continue;
            AuroraFlow.Reload(game);
            Assert.True(game.ExecuteDemoCampaign(request).Applied);
            var after = game.CaptureSnapshot();
            Assert.True(after.DemoCampaign!.WreckScan!.ChapterComplete);
            Assert.Single(after.Objects, o => o.ObjectId == after.DemoCampaign.WreckScan.FieldId);
            Assert.False(game.ExecuteDemoCampaign(request with { CommandId = "again", ExpectedRevision = after.DemoCampaign.Revision }).Applied);
        }
    }
}
