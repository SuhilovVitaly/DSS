using DeepSpaceSaga.Contracts;
using DeepSpaceSaga.Engine.Content;
using DeepSpaceSaga.Engine.Scenario;
namespace DeepSpaceSaga.Engine.Tests;

public sealed class Ep0048Us0003Tk0004MeasureTests
{
    [Fact]
    public async Task VerifyMeasure()
    {
        foreach (int step in new[] { 200, 777, 40000 })
        {
            var root = TestPaths.Repository + "/src/DeepSpaceSaga.Client/";
            string settings = root + "Settings.json", path = root + "Scenarios/Aurora/scenario.json";
            using var e = EngineContentLoader.CreateEngineFromScenarioFile(settings, path);

            var state = e.CaptureSaveStateForTests(750000, SimulationSpeed.Speed0, 2500);
            var world = state.GameState;
            var old = world.SpaceObjects.Single(o => o.ObjectId == world.PlayerShipObjectId);
            var shuttle = e.BuildAuroraRescue(old.ObjectId, old.Crew!.Single(c => c.Role == "Captain"), 10000, 19982.5);
            var setup = world with { SpaceObjects = world.SpaceObjects.Select(o => o == old ? shuttle : o).ToArray(), DialogueState = null, DemoCampaign = world.DemoCampaign! with { Opening = null }, ScenarioContext = world.ScenarioContext! with { NodeId = null, ParticipantId = null } };
            e.LoadScenario(state with { GameState = setup }, true);
            long now = 0;
            var clock = new SimulationClock(SimulationSpeed.Speed4, () => now);
            clock.Reset(750000, SimulationSpeed.Speed4, 2500);
            await using var local = new DeepSpaceSaga.Engine.LocalClient.LocalGameSessionConnection(e);
            await local.SendCommandAsync(new("north", 1, old.ObjectId, "rescue-engine", NavigationComputerCommandTypes.Approach, TargetObjectId: "SPC-0002"));
            var accepted = e.CaptureSnapshotForTests(750000, SimulationSpeed.Speed0, 2500);
            Assert.DoesNotContain(accepted.CommandResults, c => c.Status == CommandResultStatus.Rejected);
            Assert.NotNull(accepted.Objects.Single(o => o.ObjectId == old.ObjectId).ApproachRoute);
            int active = 0;
            while (active < 40000)
            {
                int delta = Math.Min(step, 40000 - active);
                active += delta; now += delta;
                var c = clock.UpdateAndCapture();
                var snap = e.CaptureSnapshotForTests(c.GameTimeMs, c.Speed, c.MotionTimeMs);
                if (active == delta) { clock.SetSpeed(SimulationSpeed.Speed0); now += 7200; Assert.Equal(c.GameTimeMs, clock.UpdateAndCapture().GameTimeMs); clock.SetSpeed(SimulationSpeed.Speed4); }
                if (active < 40000) continue;
                Assert.Equal(300750000, c.GameTimeMs); Assert.Equal(1002500, c.MotionTimeMs);
                Assert.Equal(25m, snap.RescueShuttle!.FuelKg);
                Assert.Equal(6, snap.RescueShuttle.EmergencyRations);
                var end = e.CaptureSaveStateForTests(c.GameTimeMs, SimulationSpeed.Speed0, c.MotionTimeMs);
                Assert.Equal(c.MotionTimeMs, end.GameState.ScenarioContext!.ArrivalMotionMs);
                Assert.Equal(c.GameTimeMs, end.GameState.ScenarioContext.ArrivalCalendarMs);
                Assert.False(end.GameState.SpaceObjects.Single(o => o.ObjectId == old.ObjectId).IsDocked);
            }
        }
    }
}
