using DeepSpaceSaga.Contracts;
using DeepSpaceSaga.Engine.LocalClient;

namespace DeepSpaceSaga.Engine.Tests;

public sealed class MapReadConcurrencyTests
{
    [Fact]
    public async Task HudCheckpointReadDoesNotWaitForFlightIntegration()
    {
        using var engine = OrbitalSynchronizationTests.Create(42);
        await using IGameSessionConnection session = new LocalGameSessionConnection(engine);
        object worldLock = typeof(SimulationEngine)
            .GetField("_worldStateLock", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)!
            .GetValue(engine)!;
        RescueCheckpointStatus? status = null;
        var hud = new Thread(() => status = session.RescueWriteStatus) { IsBackground = true };
        bool readWhileBusy;
        lock (worldLock)
        {
            hud.Start();
            readWhileBusy = hud.Join(TimeSpan.FromSeconds(3));
        }
        hud.Join();
        Assert.True(readWhileBusy);
        Assert.Equal(RescueCheckpointStatus.Unavailable, status);
    }
}
