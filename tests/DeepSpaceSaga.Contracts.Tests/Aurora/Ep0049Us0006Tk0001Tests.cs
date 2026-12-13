using DeepSpaceSaga.Contracts;

namespace DeepSpaceSaga.Contracts.Tests;

public sealed class Ep0049Us0006Tk0001Tests
{
    [Fact]
    public async Task RetryContract()
    {

        await using IGameSessionConnection legacy = new Legacy();
        Assert.Equal(RescueCheckpointStatus.Unavailable, legacy.RescueStatus);
        await Assert.ThrowsAsync<NotSupportedException>(() => legacy.OpenRescueAsync().AsTask());
        await Assert.ThrowsAsync<NotSupportedException>(() => legacy.RetryRescueWriteAsync().AsTask());
        await Assert.ThrowsAnyAsync<OperationCanceledException>(() => legacy.OpenRescueAsync(new CancellationToken(true)).AsTask());
        await legacy.SetSimulationSpeedAsync(SimulationSpeed.Speed0);
    }
    private sealed class Legacy : IGameSessionConnection
    {
        public ValueTask SendDialogueCommandAsync(DialogueCommand command, CancellationToken token = default) => ValueTask.CompletedTask;
        public ValueTask SendCommandAsync(PlayerCommand command, CancellationToken token = default) => ValueTask.CompletedTask;
        public ValueTask SetSimulationSpeedAsync(SimulationSpeed speed, CancellationToken token = default) => ValueTask.CompletedTask;
        public ValueTask SetObjectInteractionStateAsync(string? activeObjectId, string? selectedObjectId, CancellationToken token = default) => ValueTask.CompletedTask;
        public async IAsyncEnumerable<AuthoritativeSnapshot> ReadSnapshotsAsync([System.Runtime.CompilerServices.EnumeratorCancellation] CancellationToken token = default) { await Task.CompletedTask; yield break; }
        public ValueTask SaveAsync(string slotId, CancellationToken token = default) => ValueTask.CompletedTask;
        public ValueTask DisposeAsync() => ValueTask.CompletedTask;
    }
}
