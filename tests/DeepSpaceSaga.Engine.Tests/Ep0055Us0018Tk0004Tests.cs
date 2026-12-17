using DeepSpaceSaga.Contracts;
using static DeepSpaceSaga.Engine.Tests.Ep0055Us0001Tk0003Tests;
using static DeepSpaceSaga.Engine.Tests.Ep0055Us0005Tk0002Tests;
using static DeepSpaceSaga.Engine.Tests.Ep0055Us0006Tk0002Tests;
using static DeepSpaceSaga.Engine.Tests.Ep0055Us0018Tk0001Tests;

namespace DeepSpaceSaga.Engine.Tests;

public sealed class Ep0055Us0018Tk0004Tests
{
    private static PlayerCommand Command(string id, FlightRequest request) => new(id, 1, "SPC-0001", "MOD-PLAYER-ENGINE-01", ShipEngineCommandTypes.FlightOrder, Flight: request);
    private static void Detour(TradingVoyageFixture f)
    {
        var port = f.Snapshot.Objects.Single(o => o.ObjectId == f.Destination);
        Assert.Equal(CommandResultStatus.Executed, f.Replay(Command("start", new(FlightModes.Route, Points: [new(port.X, port.Y)], FinalMode: FlightFinal.Stop)))?.Status);
        f.Advance(1000);
        var turn = f.Send("MOD-PLAYER-ENGINE-01", ShipEngineCommandTypes.TurnRightStep);
        Assert.NotEqual(CommandResultStatus.Rejected, turn.Result?.Status);
        Assert.Equal(FlightStatus.Paused, f.Advance(1000).Flight!.Status);
    }
    [Fact]
    public void DetourAndResume()
    {
        foreach (var pace in Paces)
        {
            using var f = TradingVoyageFixture.Create(); f.Pace = pace;
            VoyageSaveLoadContinuityTests.Depart(f);
            var trip = f.Snapshot.ActiveVoyage!;
            Detour(f);
            using var next = f.Reload();
            Assert.Equal(trip.VoyageId, next.Snapshot.ActiveVoyage!.VoyageId);
            Assert.Equal(trip.ReservedFuelKg, next.Snapshot.ActiveVoyage.ReservedFuelKg);
            Assert.Equal(f.Destination, next.Snapshot.ActiveVoyage.DestinationStationObjectId);
            Assert.Equal(FlightStatus.Paused, next.Snapshot.Flight!.Status);
            Assert.Equal(CommandResultStatus.Executed, next.Replay(Command("resume", new(FlightModes.Resume, ExpectedId: "start")))?.Status);
            Assert.Equal("start", next.Advance(1000).Flight!.Id);
            Assert.Equal(0, next.Snapshot.Flight.Index);
        }
    }

    [Fact]
    public void ReserveDebitedOnce()
    {
        foreach (var pace in Paces)
        {
            using var direct = TradingVoyageFixture.Create(); direct.Pace = pace;
            direct.FlyTo(direct.Destination);
            using var f = TradingVoyageFixture.Create(); f.Pace = pace;
            var active = VoyageSaveLoadContinuityTests.Depart(f);
            Detour(f); using var next = f.Reload();
            next.Replay(Command("resume", new(FlightModes.Resume, ExpectedId: "start"))); next.Advance(1000);
            next.FinishFlightTo(next.Destination, beforeDialogue: port =>
            {
                var instance = port.Snapshot.ActiveDialogue!.InstanceId;
                Assert.Equal(CommandResultStatus.Rejected, port.Replay(Command("blocked", new(FlightModes.SetSpeed, SpeedMps: 0)))?.Status);
                Assert.Equal(instance, port.Snapshot.ActiveDialogue!.InstanceId);
            });
            Assert.Equal(direct.CurrentStationId, next.CurrentStationId);
            var actual = next.Snapshot.LastVoyageFuelSettlement!;
            var expected = direct.Snapshot.LastVoyageFuelSettlement!;
            Assert.Equal(expected.ReservedFuelKg, actual.ReservedFuelKg);
            Assert.Equal(expected.ConsumedFuelKg, actual.ConsumedFuelKg);
            Assert.Equal(actual.ReservedFuelKg, actual.ReturnedFuelKg + actual.ConsumedFuelKg);
            Assert.Equal(actual, next.Engine.ReplayVoyageTerminalForTests(active, true));
            Assert.Single(next.Save().GameState.VoyageFuelSettlements!);
        }
    }

    [Fact]
    public void CaptureBlocksReplacement()
    {
        using var g = Demo.DemoEp0033Us0001Tk0003Tests.Demo();
        var save = Demo.DemoEp0035Us0010Tk0002Tests.ContactScenario(g);
        var gs = save.GameState;
        var group = gs.DemoCampaign!.PirateWorld!.Groups[0];
        var ship = gs.SpaceObjects.Single(o => o.ObjectId == gs.PlayerShipObjectId);
        var module = ship.Modules!.First(m => m.ModuleTypeId.StartsWith("module.engine", StringComparison.Ordinal));
        g.LoadScenario(save with { GameState = gs with { SpaceObjects = gs.SpaceObjects.Select(o => o == ship ? o with { PositionY = group.Y + 150 } : o).ToArray() } }, true);
        var hit = g.CaptureSnapshotForTests(18000000, SimulationSpeed.Speed4, 60000);
        var encounter = hit.DemoCampaign!.WorldEncounter!.Binding;
        foreach (var request in new[] { new FlightRequest(FlightModes.Resume, ExpectedId: "start"), new(FlightModes.SetSpeed, SpeedMps: 1000) })
        {
            var id = Guid.NewGuid().ToString("N");
            g.ReceiveCommand(new(id, 1, ship.ObjectId, module.ModuleId, ShipEngineCommandTypes.FlightOrder, Flight: request));
            var after = g.CaptureSnapshot();
            Assert.Contains(after.CommandResults, r => r.CommandId == id && r.Status == CommandResultStatus.Rejected);
            Assert.Equal(encounter, after.DemoCampaign!.WorldEncounter!.Binding);
        }
    }

    [Fact]
    public void CampaignLimitsEngine()
    {
        using var g = Contact(0, 300, 500);
        Send(g, Go(0, -9000));
        Send(g, Order("escape", new(FlightModes.Escape)) with { TargetObjectId = "OTHER" });
        var after = At(g, 61000);
        Assert.Equal(FlightStatus.Paused, after.Flight!.SuspendedRoute!.Status);
        g.ReceiveCommand(Order("resume", new(FlightModes.Resume, ExpectedId: "go")));
        var next = At(g, 61000);
        Assert.Equal("go", next.Flight!.Id);
        Assert.Equal(0, next.Flight.Index);
        Assert.Equal(FlightStatus.Running, next.Flight.Status);
    }
}
