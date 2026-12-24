namespace DeepSpaceSaga.Contracts.Tests;

public class Alpha6011
{
    [Fact]
    public void UnsupportedConnection()
    {
        IGameSessionConnection legacy = new Legacy();
        Assert.False(legacy is IFreeportRecovery);
        Assert.Equal(RescueCheckpointStatus.Unavailable, legacy.RescueStatus);
    }

    [Fact]
    public async Task CancellationPreservesOwner()
    {
        var owner = new Port();
        IFreeportRecovery port = owner;
        port.EnableFreeportRecovery();
        await Assert.ThrowsAnyAsync<OperationCanceledException>(() =>
            port.OpenFreeportAsync(new CancellationToken(true)).AsTask());
        Assert.False(owner.Disposed);
        Assert.Equal(RescueCheckpointStatus.Ready, port.FreeportStatus);
        Assert.Equal(RescueCheckpointStatus.Unavailable, ((IGameSessionConnection)owner).RescueStatus);
        Assert.Single(typeof(IFreeportRecovery).GetMethod(nameof(port.OpenFreeportAsync))!.GetParameters());
    }

    private sealed class Port : Legacy, IFreeportRecovery
    {
        public RescueCheckpointStatus FreeportStatus { get; private set; }
        public void EnableFreeportRecovery() => FreeportStatus = RescueCheckpointStatus.Ready;
        public ValueTask<IGameSessionConnection> OpenFreeportAsync(CancellationToken token = default)
            => token.IsCancellationRequested ? ValueTask.FromCanceled<IGameSessionConnection>(token)
                : ValueTask.FromResult<IGameSessionConnection>(new Port());
    }

    private class Legacy : IGameSessionConnection
    {
        public bool Disposed { get; private set; }
        public ValueTask DisposeAsync() { Disposed = true; return default; }
        public ValueTask SendDialogueCommandAsync(DialogueCommand command, CancellationToken token) => throw new NotSupportedException();
        public ValueTask SendCommandAsync(PlayerCommand command, CancellationToken token) => throw new NotSupportedException();
        public ValueTask SetSimulationSpeedAsync(SimulationSpeed speed, CancellationToken token) => throw new NotSupportedException();
        public ValueTask SetObjectInteractionStateAsync(string? active, string? selected, CancellationToken token) => throw new NotSupportedException();
        public IAsyncEnumerable<AuthoritativeSnapshot> ReadSnapshotsAsync(CancellationToken token) => throw new NotSupportedException();
        public ValueTask SaveAsync(string slot, CancellationToken token) => throw new NotSupportedException();
    }
}
