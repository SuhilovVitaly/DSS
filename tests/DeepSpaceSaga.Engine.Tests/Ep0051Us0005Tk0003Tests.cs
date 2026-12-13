using DeepSpaceSaga.Contracts;
using DeepSpaceSaga.Engine.Content;
using DeepSpaceSaga.Engine.Scenario;
using DeepSpaceSaga.Engine.Tests.Demo;
using DeepSpaceSaga.Engine.TacticalBattle;
using DeepSpaceSaga.Engine.LocalClient;
using System.Text.Json;
using System.Text.Json.Nodes;

namespace DeepSpaceSaga.Engine.Tests;

public sealed class Ep0051Us0005Tk0003Tests
{
    [Fact]
    public void FuelFoodAndArrival()
    {

        using var start = AuroraFlow.Start(); AuroraFlow.Ready(start);
        using var jump = Ep0051Us0005Tk0002Tests.Go(start, 7); using var arrival = jump.World;
        var save = arrival.CaptureSaveState();
        Assert.Equal(300750000, save.GameState.GameTimeMs);
        Assert.Equal(1002500, save.GameState.MotionTimeMs);
        Assert.Equal(25m, save.GameState.ScenarioContext!.ArrivalFuelKg);
        var snap = arrival.CaptureSnapshot(); Assert.Equal(6, snap.RescueShuttle!.EmergencyRations);
        Assert.False(snap.Objects.Single(o => o.ObjectId == snap.PlayerShipObjectId).IsDocked);
        Assert.Equal(750000, arrival.PointRescue!.GameState.GameTimeMs);
        using var rollback = Ep0051Us0005Tk0002Tests.Go(arrival, 6); using var rescue = rollback.World;
        Assert.Equal(125m, rescue.CaptureSnapshot().RescueShuttle!.FuelKg);
        Assert.False(rescue.PointOwner!.ArrivalReached);
        rescue.LoadScenario(rescue.CaptureSaveStateForTests(30750000, SimulationSpeed.Speed0, 102500), true);
        using var forward = Ep0051Us0005Tk0002Tests.Go(rescue, null); using var actual = forward.World;
        Assert.Equal(25m, actual.PointOwner!.ArrivalFuelKg);
        Assert.Equal(300750000, actual.PointOwner.ArrivalCalendarMs);
    }

    [Fact]
    public void SlowFlightUsesActualRouteDuration()
    {
        using var e = AuroraFlow.Start(); AuroraFlow.Ready(e);
        using var jump = Ep0051Us0005Tk0002Tests.Go(e, 6); using var shuttle = jump.World;
        var saved = shuttle.CaptureSaveState();
        var world = saved.GameState;
        var slow = world.SpaceObjects.Select(o => o.ObjectId == world.PlayerShipObjectId ? o with { SpeedMps = 600 } : o).ToArray();
        shuttle.LoadScenario(saved with { GameState = world with { SpaceObjects = slow } }, true);
        using var onward = Ep0051Us0005Tk0002Tests.Go(shuttle, null); using var arrival = onward.World;
        Assert.True(arrival.PointOwner!.ArrivalReached);
        Assert.InRange(arrival.PointOwner.ArrivalMotionMs!.Value, 1669166L, 1669168L);
        Assert.InRange(arrival.PointOwner.ArrivalFuelKg!.Value, 24.999m, 25.001m);
    }
}
