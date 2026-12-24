using DeepSpaceSaga.Client.UI;
using static DeepSpaceSaga.Client.Tests.Demo.DemoEp0032Us0005Tk0002Tests;

namespace DeepSpaceSaga.Client.Tests;

public class Alpha5724
{
    [Fact]
    public async Task ResumeChangedRevision()
    {
        var connection = new Connection();
        await using var handle = new GameSessionHandle(connection, deferDebugTuningWrites: true);
        using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(10));
        handle.ActivateAutosave(saveInitialState: false);
        connection.Snapshots.Writer.TryWrite(Snapshot(2, 1, 2));
        while (handle.DemoCampaign?.CommitSequence != 2) await Task.Delay(10, timeout.Token);
        await handle.SuspendAutosaveAsync();
        connection.Snapshots.Writer.TryWrite(Snapshot(3, 2, 3));
        connection.Snapshots.Writer.TryWrite(Snapshot(4, 2, 4));
        while (handle.DemoCampaign?.CommitSequence != 4) await Task.Delay(10, timeout.Token);
        Assert.Equal(0, connection.Calls);
        SkiaWindow.ResumeRejectedLoad(handle);
        await connection.Called.Task.WaitAsync(timeout.Token);
        connection.Written.SetResult();
        await handle.SuspendAutosaveAsync();
        SkiaWindow.ResumeRejectedLoad(handle);
        await handle.SuspendAutosaveAsync();
        Assert.Equal(1, connection.Calls);
    }
}
