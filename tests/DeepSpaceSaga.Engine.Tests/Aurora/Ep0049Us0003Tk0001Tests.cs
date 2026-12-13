using DeepSpaceSaga.Contracts;
using DeepSpaceSaga.Engine.Content;
using DeepSpaceSaga.Engine.Scenario;
using DeepSpaceSaga.Engine.Tests.Demo;
using DeepSpaceSaga.Engine.TacticalBattle;

namespace DeepSpaceSaga.Engine.Tests;

public sealed class Ep0049Us0003Tk0001Tests
{
    [Fact]
    public void MotionBoundary()
    {
        foreach (var (speed, elapsed) in new[] { (SimulationSpeed.Speed1, 10000), (SimulationSpeed.SpeedDouble, 5000), (SimulationSpeed.Speed4, 100) })
        {
            long now = 0;
            var clock = new SimulationClock(speed, () => now);
            now = elapsed; Assert.Equal(2500, clock.UpdateAndCapture().MotionTimeMs);
        }
        long ms = 0;
        var mixed = new SimulationClock(SimulationSpeed.Speed1, () => ms);
        ms = 4000; mixed.SetSpeed(SimulationSpeed.Speed0);
        ms = 11000; mixed.SetSpeed(SimulationSpeed.SpeedDouble);
        ms += 3000;
        Assert.Equal(2500, mixed.UpdateAndCapture().MotionTimeMs);
        foreach (int elapsed in new[] { 10001, 10003, 10007 })
        {
            using var engine = AuroraFlow.Start();
            AuroraFlow.Course(engine);
            if (elapsed == 10003) engine.CaptureSaveStateForTests(9999 * 75, SimulationSpeed.Speed1, 2499, 3);
            var eventWorld = engine.CaptureSaveStateForTests(elapsed * 75, SimulationSpeed.Speed1, elapsed / 4, elapsed % 4).GameState;
            Assert.Equal(750000, eventWorld.GameTimeMs); Assert.Equal(2500, eventWorld.MotionTimeMs); Assert.Equal(0, eventWorld.MotionQuarterRemainder);
        }
        foreach (bool split in new[] { false, true })
        {
            using var e = AuroraFlow.Start();
            AuroraFlow.Course(e);
            ScenarioFile At(long t) => e.CaptureSaveStateForTests(t * 300, SimulationSpeed.Speed0, t);
            if (split)
            {
                var at = At(1000);
                Assert.Equal(1000, at.GameState.DemoCampaign!.AuroraMotionMs);
                e.LoadScenario(at, true);
                Assert.Equal(1000, At(1000).GameState.DemoCampaign!.AuroraMotionMs);
                Assert.Null(At(2499).GameState.DialogueState?.ActiveDialogue);
            }
            var hit = At(split ? 2500 : 3000);
            Assert.Equal(750000, hit.GameState.GameTimeMs);
            Assert.Equal(2500, hit.GameState.MotionTimeMs);
            Assert.Equal(2500, hit.GameState.DemoCampaign!.AuroraMotionMs);
            Assert.Equal("Speed0", hit.GameState.CurrentSpeed);
            Assert.Equal(19982.5, hit.GameState.SpaceObjects.Single(o => o.ObjectId == hit.GameState.PlayerShipObjectId).PositionY, 5);
            Assert.Equal("captive", hit.GameState.DialogueState!.ActiveDialogue!.CurrentNodeId);
        }
    }
}
