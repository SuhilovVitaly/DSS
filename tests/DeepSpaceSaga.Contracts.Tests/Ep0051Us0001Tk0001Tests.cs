using DeepSpaceSaga.Contracts;

namespace DeepSpaceSaga.Contracts.Tests;

public sealed class Ep0051Us0001Tk0001Tests
{
    [Fact]
    public async Task ImmutableListContract()
    {

        await using IGameSessionConnection legacy = new Legacy();
        var result = await legacy.ListScenarioPointsAsync(); Assert.Equal("unsupported", result.Error);
        Assert.Empty(result.Entries); Assert.Null(result.Next);
        var changed = result with { Entries = result.Entries.Add(new(1, "a", "b")) };
        Assert.Empty(result.Entries); Assert.Equal(1, Assert.Single(changed.Entries).Number);
        await Assert.ThrowsAnyAsync<OperationCanceledException>(() => legacy.ListScenarioPointsAsync(new CancellationToken(true)).AsTask());
    }
    internal sealed class Legacy : IGameSessionConnection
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
