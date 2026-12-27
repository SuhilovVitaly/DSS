using DeepSpaceSaga.Client.UI;
using DeepSpaceSaga.Contracts;
using DeepSpaceSaga.Engine;
using DeepSpaceSaga.Engine.LocalClient;
using DeepSpaceSaga.Engine.Scenario;

namespace DeepSpaceSaga.Client.Tests;

public class Alpha6021
{
    [Fact]
    public async Task ProfileWriteFailure()
    {
        var root = Directory.CreateTempSubdirectory();
        try
        {
            var game = Alpha5813.Opening(true);
            var command = Alpha6012.Profile(game);
            await using var local = new LocalGameSessionConnection(game, root.FullName);
            await local.SaveAsync(ChapterFaultCases.Slot);
            var file = Directory.GetFiles(root.FullName, "*.json").Single();
            var before = File.ReadAllBytes(file);
            local.WriteSaveTempForTests = async (path, json, token) =>
            {
                await File.WriteAllTextAsync(path, json[..20], token);
                throw new IOException();
            };
            await Assert.ThrowsAsync<IOException>(() => local.ExecuteDemoCampaignAsync(command).AsTask());
            Assert.Equal(before, File.ReadAllBytes(file));
            Assert.Single(Directory.GetFiles(root.FullName));
            Assert.Equal("identity", (await ChapterFaultCases.Restart(file)).ActiveDialogue!.CurrentNodeId);
            local.WriteSaveTempForTests = null;
            Assert.True((await local.ExecuteDemoCampaignAsync(command)).Applied);
            using var saved = SimulationEngine.CreateFromSaveFile(Alpha6012.Settings, file);
            Assert.Equal(command.Profile, saved.CaptureSaveState().GameState.DemoCampaign!.Lieutenant);
            Assert.NotEqual("identity", (await ChapterFaultCases.Restart(file)).ActiveDialogue?.CurrentNodeId);
        }
        finally { root.Delete(true); }
    }

    [Fact]
    public async Task ExchangeRetryOnce()
    {
        await using var v = new Alpha6012.Visit();
        var order = await ChapterFaultCases.Exchange(v);
        var previous = File.ReadAllBytes(v.Slot);
        long before = v.Game.PlayerCredits;
        v.Local.SaveStageForTests = ChapterFaultCases.Fail;
        await Assert.ThrowsAsync<IOException>(() => v.Local.ExecuteDemoCampaignAsync(order).AsTask());
        Assert.Equal(previous, File.ReadAllBytes(v.Slot));
        var old = await ChapterFaultCases.Restart(v.Slot);
        Assert.Equal(before, old.PlayerCredits);
        Assert.False(old.DemoCampaign!.Shop!.LightCarrier);
        var applied = v.Game.CaptureSnapshot();
        Assert.True(applied.PlayerCredits < before);
        v.Local.SaveStageForTests = null;
        var receipt = await v.Local.ExecuteDemoCampaignAsync(order);
        Assert.True(receipt.Applied);
        Assert.Equal(receipt, await v.Local.ExecuteDemoCampaignAsync(order));
        var after = await ChapterFaultCases.Restart(v.Slot);
        Assert.Equal(applied.PlayerCredits, after.PlayerCredits);
        Assert.True(after.DemoCampaign!.Shop!.LightCarrier);
        Assert.Equal(applied.DemoCampaign!.Shop!.Slots.ToArray(), after.DemoCampaign.Shop.Slots.ToArray());
    }

    [Fact]
    public async Task CancelledRetryPreservesStorageFailureAndExit()
    {
        await using var v = new Alpha6012.Visit();
        var order = await ChapterFaultCases.Exchange(v);
        var previous = File.ReadAllBytes(v.Slot);
        v.Local.SaveStageForTests = ChapterFaultCases.Fail;
        await Assert.ThrowsAsync<IOException>(() => v.Local.ExecuteDemoCampaignAsync(order).AsTask());
        Assert.True(v.Local.HasFailedChapterWrite);

        using var stop = new CancellationTokenSource();
        v.Local.SaveStageForTests = stage => { if (stage == "before_replace") stop.Cancel(); };
        await Assert.ThrowsAnyAsync<OperationCanceledException>(() =>
            v.Local.ExecuteDemoCampaignAsync(order, stop.Token).AsTask());
        Assert.True(v.Local.HasFailedChapterWrite);
        await v.Local.AbandonFailedChapterAsync();
        Assert.True(v.Local.ChapterAbandoned);
        Assert.Equal(previous, File.ReadAllBytes(v.Slot));
    }

    [Fact]
    public async Task ScanInterrupted()
    {
        await using var v = new Alpha6012.Visit();
        ChapterFaultCases.Apply(v.Game, await ChapterFaultCases.Exchange(v));
        ChapterFaultCases.Apply(v.Game, ChapterFaultCases.Buy(v.Game, "wreck", ShopAction.Install, "platform-1"));
        var scan = ChapterFaultCases.Scan(v.Game);
        await v.Local.SaveAsync(ChapterFaultCases.Slot);
        var old = File.ReadAllBytes(v.Slot);
        using var stop = new CancellationTokenSource();
        v.Local.SaveStageForTests = stage => { if (stage == "before_replace") stop.Cancel(); };
        await Assert.ThrowsAnyAsync<OperationCanceledException>(() => v.Local.ExecuteDemoCampaignAsync(scan, stop.Token).AsTask());
        Assert.False(v.Local.HasFailedChapterWrite);
        Assert.Equal(old, File.ReadAllBytes(v.Slot));
        Assert.False((await ChapterFaultCases.Restart(v.Slot)).DemoCampaign!.WreckScan!.ChapterComplete);
        v.Local.SaveStageForTests = ChapterFaultCases.Fail;
        await Assert.ThrowsAsync<IOException>(() => v.Local.ExecuteDemoCampaignAsync(scan).AsTask());
        Assert.Equal(old, File.ReadAllBytes(v.Slot));
        v.Local.SaveStageForTests = null;
        var receipt = await v.Local.ExecuteDemoCampaignAsync(scan);
        Assert.True(receipt.Applied);
        Assert.Equal(receipt, await v.Local.ExecuteDemoCampaignAsync(scan));
        Assert.True((await ChapterFaultCases.Restart(v.Slot)).DemoCampaign!.WreckScan!.ChapterComplete);
        Assert.False(v.Game.CanReturnToFreeport());
    }

    [Fact]
    public async Task ConflictWhilePending()
    {
        await using var v = new Alpha6012.Visit();
        var order = await ChapterFaultCases.Exchange(v);
        v.Local.SaveStageForTests = ChapterFaultCases.Fail;
        await Assert.ThrowsAsync<IOException>(() => v.Local.ExecuteDemoCampaignAsync(order).AsTask());
        long balance = v.Game.PlayerCredits;
        var conflict = await v.Local.ExecuteDemoCampaignAsync(order with { Quantity = 2 });
        Assert.Equal(DemoCampaignReasons.IdentityConflict, conflict.Reason);
        var blocked = await v.Local.ExecuteDemoCampaignAsync(order with { CommandId = "different" });
        Assert.Equal("chapter_checkpoint_pending", blocked.Reason);
        Assert.Equal(balance, v.Game.PlayerCredits);
        await Assert.ThrowsAsync<InvalidOperationException>(() => v.Local.SaveAsync("blocked").AsTask());
    }
}
