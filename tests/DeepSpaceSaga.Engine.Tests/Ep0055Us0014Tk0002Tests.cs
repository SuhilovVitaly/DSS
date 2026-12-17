using DeepSpaceSaga.Contracts;
using static DeepSpaceSaga.Engine.Tests.OrbitalSynchronizationTests;

namespace DeepSpaceSaga.Engine.Tests;

public sealed class Ep0055Us0014Tk0002Tests
{
    internal static PlayerCommand Auto => new("auto", 1, Ship, EngineId, ShipEngineCommandTypes.FlightOrder, TargetObjectId: Station, Flight: new(FlightModes.AutoDock));
    internal static SimulationEngine Port(double distance = 100)
    {
        var e = new SimulationEngine(SeededWorldBootstrapTests.Registry());
        var s = SeededWorldBootstrapTests.Scenario();
        var port = s.GameState.SpaceObjects.Single(o => o.ObjectId == Station);
        e.LoadScenario(s with
        {
            GameState = s.GameState with
            {
                MasterSeed = 1,
                SpaceObjects = s.GameState.SpaceObjects.Select(o => o.ObjectId == Ship ?
        o with { PositionX = port.PositionX, PositionY = port.PositionY + distance, SpeedMps = 0, DirectionDegrees = 0 } : o).ToArray()
            }
        });
        return e;
    }
    [Fact]
    public void InsideAndBoundary()
    {
        foreach (double range in new[] { 1999, 2000, 2001 })
        {
            using var e = Port(range);
            e.ReceiveCommand(Auto);
            var first = At(e, 0);
            Assert.Equal(range <= 2000, first.ActiveDialogue != null);
            if (range > 2000)
            {
                Assert.Null(first.Flight!.DockRequestId);
                var later = At(e, 60000);
                Assert.NotNull(later.ActiveDialogue);
                Assert.True(Distance(later) <= 2000);
            }
        }
    }

    [Fact]
    public void WrongDestinationOrBase()
    {
        using var v = TradingVoyageFixture.Create();
        v.Send("MOD-PLAYER-BRIDGE-01", NavigationComputerCommandTypes.Undock, target: v.Destination);
        v.Engine.ReceiveCommand(Auto with { TargetObjectId = v.Origin });
        Assert.Equal(CommandReasonCodes.VoyageWrongDestination, Assert.Single(v.Capture().CommandResults).ReasonCode);
        using var ai = SeededAiBasesTests.Create();
        ai.ReceiveCommand(Auto with { TargetObjectId = ai.CaptureSnapshot().AiMap!.Bases[0].ObjectId });
        Assert.Equal("station_access_denied", Assert.Single(ai.CaptureSnapshot().CommandResults).ReasonCode);
    }

    [Fact]
    public void RejectedOnce()
    {
        using var e = Port();
        e.ReceiveCommand(Auto);
        var s = At(e, 0);
        var dialogue = s.ActiveDialogue!;
        e.ReceiveDialogueCommand(new("abort", DialogueAction.Abort, dialogue.InstanceId, dialogue.Revision));
        Assert.Equal("port_declined", At(e, 0).Flight!.Reason);
        e.ReceiveCommand(Auto);
        var after = At(e, 0);
        Assert.Null(after.ActiveDialogue);
        Assert.Equal(s.PlayerCredits, after.PlayerCredits);
    }

    [Fact]
    public void OwnerConsent()
    {
        using var e = Port();
        e.ReceiveCommand(Auto);
        var first = At(e, 0);
        Assert.False(Player(first).IsDocked);
        Assert.NotNull(first.ActiveDialogue);
        var docked = DialogueTests.PayAndFinish(e);
        Assert.True(Player(docked).IsDocked);
        Assert.Equal(FlightStatus.Completed, docked.Flight!.Status);
    }

    [Fact]
    public void OnePortRequestEngine()
    {
        using var e = Port();
        e.ReceiveCommand(Auto);
        var first = At(e, 0);
        Assert.Equal("port/auto", first.Flight!.DockRequestId);
        var save = e.CaptureSaveState();
        e.LoadScenario(save, true);
        var next = At(e, 0);
        Assert.Equal(first.ActiveDialogue!.InstanceId, next.ActiveDialogue!.InstanceId);
        Assert.Empty(next.CommandResults);
        Assert.Equal(first.Flight.DockRequestId, next.Flight!.DockRequestId);
    }
}
