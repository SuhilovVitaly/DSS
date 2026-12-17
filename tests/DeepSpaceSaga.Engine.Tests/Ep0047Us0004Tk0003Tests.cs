using DeepSpaceSaga.Contracts;
using DeepSpaceSaga.Engine.Content;
using DeepSpaceSaga.Engine.Scenario;
namespace DeepSpaceSaga.Engine.Tests;

public sealed class Ep0047Us0004Tk0003Tests
{
    [Fact]
    public void CutsThrustAtDistance()
    {
        foreach (bool turn in new[] { false, true })
        {
            ObjectMotionSnapshot Fly(bool split)
            {
                using var e = RescueFixture.Create();
                var ship = RescueFixture.Ship(e, 1);
                e.LoadScenario(RescueFixture.World(ship));
                AuthoritativeSnapshot At(long t) => e.CaptureSnapshotForTests(t * 300, SimulationSpeed.Speed0, t);
                if (turn) e.ReceiveCommand(new("turn", 1, "escape", "rescue-engine", ShipEngineCommandTypes.TurnHold, TurnDirection: TurnDirection.Right, Active: true));
                Assert.Equal(1m, At(0).RescueShuttle!.FuelKg);
                if (split) Assert.Equal(0.1m, At(9000).RescueShuttle!.FuelKg);
                var cutoff = At(split ? 10000 : 12000);
                Assert.False(cutoff.RescueShuttle!.HasThrust);
                Assert.Equal(10000, Assert.Single(cutoff.ShipEvents.Where(ev => ev.ReasonCode == "rescue_out_of_fuel")).GameTimeMs);
                var last = At(12000);
                var pose = last.Objects.Single(o => o.ObjectId == "escape");
                Assert.Null(pose.TurnHoldRateDegPerSec);
                Assert.Equal(turn ? 120d : 0d, pose.Direction, 6);
                var save = e.CaptureSaveStateForTests(3600000, SimulationSpeed.Speed0, 12000);
                e.LoadScenario(ScenarioLoader.LoadFromJson(ScenarioLoader.Serialize(save), true), true);
                e.ReceiveCommand(new("go", 2, "escape", "rescue-engine", ShipEngineCommandTypes.FlightOrder, Flight: new(FlightModes.Route, Points: [new(0, -12000)], FinalMode: FlightFinal.Stop)));
                var failed = At(12000);
                Assert.Equal("rescue_out_of_fuel", failed.CommandResults.Last().ReasonCode);
                Assert.DoesNotContain(failed.ShipEvents, ev => ev.ReasonCode == "rescue_out_of_fuel");
                return pose;
            }
            var whole = Fly(false); var pieces = Fly(true);
            Assert.Equal(whole.X, pieces.X, 6); Assert.Equal(whole.Y, pieces.Y, 6);
        }
        using var stationary = RescueFixture.Create();
        stationary.LoadScenario(RescueFixture.World(RescueFixture.Ship(stationary, 1) with { SpeedMps = 0 }));
        stationary.ReceiveCommand(new("turn", 1, "escape", "rescue-engine", ShipEngineCommandTypes.TurnHold, TurnDirection: TurnDirection.Right, Active: true));
        stationary.CaptureSnapshotForTests();
        Assert.Equal(1m, stationary.CaptureSnapshotForTests(3600000, SimulationSpeed.Speed0, 12000).RescueShuttle!.FuelKg);
    }
}
