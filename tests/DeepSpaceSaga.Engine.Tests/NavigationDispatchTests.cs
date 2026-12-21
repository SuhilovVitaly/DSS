using DeepSpaceSaga.Contracts;
using static DeepSpaceSaga.Engine.Tests.Ep0055Us0001Tk0003Tests;

namespace DeepSpaceSaga.Engine.Tests;

public sealed class NavigationDispatchTests
{
    [Fact]
    public async Task ThrottleAndManualCommandsDoNotWaitForPeriodicCapture()
    {
        using var engine = CreateEngine(1000);
        await using var snapshots = engine.RunAsync().GetAsyncEnumerator();
        Assert.True(await snapshots.MoveNextAsync());
        foreach (var cmd in new[]
        {
            Order("speed", new(FlightModes.SetSpeed, SpeedMps: 1500)),
            new PlayerCommand("turn", 3, "PLAYER", "motor", ShipEngineCommandTypes.TurnHold,
                TurnDirection: TurnDirection.Left, Active: true),
            new PlayerCommand("release", 4, "PLAYER", "motor", ShipEngineCommandTypes.TurnHold,
                TurnDirection: TurnDirection.Left, Active: false),
            new PlayerCommand("stop", 5, "PLAYER", "motor", ShipEngineCommandTypes.CancelAll)
        })
        {
            engine.ReceiveCommand(cmd);
            var next = snapshots.MoveNextAsync();
            bool immediate = next.IsCompletedSuccessfully;
            Assert.True(await next);
            Assert.True(immediate, cmd.CommandType);
            Assert.Contains(snapshots.Current.CommandResults, r => r.CommandId == cmd.CommandId);
        }
    }

    [Fact]
    public async Task ResumeAndPausePublishTheirOwnClockBoundary()
    {
        using var engine = new SimulationEngine();
        await using var snapshots = engine.RunAsync().GetAsyncEnumerator();
        Assert.True(await snapshots.MoveNextAsync());
        foreach (var speed in new[] { SimulationSpeed.Speed4, SimulationSpeed.Speed0, SimulationSpeed.Speed1 })
        {
            engine.SetSpeed(speed);
            var next = snapshots.MoveNextAsync();
            bool immediate = next.IsCompletedSuccessfully;
            Assert.True(await next);
            Assert.True(immediate);
            Assert.Equal(speed, snapshots.Current.CurrentSpeed);
        }
    }
}
