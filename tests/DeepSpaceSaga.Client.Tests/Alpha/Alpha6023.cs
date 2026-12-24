using DeepSpaceSaga.Client.UI;
using DeepSpaceSaga.Contracts;
using DeepSpaceSaga.Engine;
using DeepSpaceSaga.Engine.LocalClient;
using DeepSpaceSaga.Engine.Scenario;

namespace DeepSpaceSaga.Client.Tests;

public class Alpha6023
{
    [Fact]
    public async Task AbandonAfterFailure()
    {
        await using var v = new Alpha6012.Visit();
        var order = await ChapterFaultCases.Exchange(v);
        var bytes = File.ReadAllBytes(v.Slot);
        await using var stream = v.Local.ReadSnapshotsAsync().GetAsyncEnumerator();
        Assert.True(await stream.MoveNextAsync());
        v.Local.SaveStageForTests = ChapterFaultCases.Fail;
        await Assert.ThrowsAsync<IOException>(() => v.Local.ExecuteDemoCampaignAsync(order).AsTask());
        Assert.True(v.Local.HasFailedChapterWrite);
        var save = v.Local.RequestAutosaveAsync(0).AsTask();
        v.Local.SaveStageForTests = null;
        await v.Local.AbandonFailedChapterAsync().AsTask().WaitAsync(TimeSpan.FromSeconds(10));
        Assert.True(save.IsCompleted);
        Assert.False(save.IsCompletedSuccessfully);
        _ = save.Exception;
        Assert.False(v.Local.HasFailedChapterWrite);
        await Assert.ThrowsAnyAsync<Exception>(() => v.Local.SaveAsync(ChapterFaultCases.Slot).AsTask());
        Assert.Equal(bytes, File.ReadAllBytes(v.Slot));
        Assert.False((await ChapterFaultCases.Restart(v.Slot)).DemoCampaign!.Shop!.LightCarrier);
    }

    [Fact]
    public async Task DisposeTwice()
    {
        await using var v = new Alpha6012.Visit();
        var order = await ChapterFaultCases.Exchange(v);
        v.Local.SaveStageForTests = ChapterFaultCases.Fail;
        await Assert.ThrowsAsync<IOException>(() => v.Local.ExecuteDemoCampaignAsync(order).AsTask());
        await Assert.ThrowsAnyAsync<OperationCanceledException>(() => v.Local.AbandonFailedChapterAsync(new(true)).AsTask());
        Assert.True(v.Local.HasFailedChapterWrite);
        await Task.WhenAll(v.Local.AbandonFailedChapterAsync().AsTask(), v.Local.AbandonFailedChapterAsync().AsTask());
        await v.Local.DisposeAsync();
        await v.Local.DisposeAsync();
        Assert.False((await ChapterFaultCases.Restart(v.Slot)).DemoCampaign!.Shop!.LightCarrier);
    }

    [Fact]
    public async Task SuccessfulWriteWins()
    {
        await using var v = new Alpha6012.Visit();
        var order = await ChapterFaultCases.Exchange(v);
        v.Local.SaveStageForTests = ChapterFaultCases.Fail;
        await Assert.ThrowsAsync<IOException>(() => v.Local.ExecuteDemoCampaignAsync(order).AsTask());
        v.Local.SaveStageForTests = null;
        var writing = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        var release = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        v.Local.WriteSaveTempForTests = async (path, json, token) =>
        {
            await File.WriteAllTextAsync(path, json, token);
            writing.TrySetResult();
            await release.Task.WaitAsync(TimeSpan.FromSeconds(10));
        };
        var retry = v.Local.ExecuteDemoCampaignAsync(order).AsTask();
        await writing.Task.WaitAsync(TimeSpan.FromSeconds(10));
        Assert.False(v.Local.HasFailedChapterWrite);
        var discard = v.Local.AbandonFailedChapterAsync().AsTask();
        Assert.False(discard.IsCompleted);
        release.TrySetResult();
        Assert.True((await retry).Applied);
        await Assert.ThrowsAsync<InvalidOperationException>(() => discard);
        Assert.True((await ChapterFaultCases.Restart(v.Slot)).DemoCampaign!.Shop!.LightCarrier);
        await v.Local.SaveAsync("manual");
    }
}
