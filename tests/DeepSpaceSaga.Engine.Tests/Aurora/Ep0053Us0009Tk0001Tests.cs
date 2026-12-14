using DeepSpaceSaga.Contracts;

namespace DeepSpaceSaga.Engine.Tests;

public sealed class Ep0053Us0009Tk0001Tests
{
    [Fact]
    public void RouteAcceptance()
    {
        foreach (int interval in new[] { 900000, 864000, 12000 })
        {
            using var game = ChapterFlow.Start();
            ChapterFlow.Fly(game);
            var origin = game.RescueOrigin!;
            Assert.True(game.MatchesRescueOrigin("aurora", origin.CampaignRunId, origin.BranchKind, 2));
            for (long t = interval; t < 864000; t += interval)
            {
                var before = game.CaptureSaveStateForTests(t * 300, SimulationSpeed.Speed0, t);
                Assert.False(before.GameState.ScenarioContext!.ArrivalReached);
                if (t == 432000) game.LoadScenario(before, true);
            }
            int end = Math.Max(interval, 864000);
            var saved = game.CaptureSaveStateForTests(end * 300L, SimulationSpeed.Speed0, end);
            var arrival = saved.GameState.ScenarioContext!;
            Assert.Equal(864000L, arrival.ArrivalMotionMs);
            Assert.Equal(259200000L, arrival.ArrivalCalendarMs);
            Assert.Equal(34.56m, arrival.ArrivalMotionMs / 25000m);
            Assert.Equal(38.6m, arrival.ArrivalFuelKg);
            Assert.False(arrival.FirstDocked);
            game.LoadScenario(saved, true);
            Assert.False(game.MatchesRescueOrigin("aurora", origin.CampaignRunId, origin.BranchKind, 2));
            Assert.True(game.RescueOrigin!.ArrivalReached);
        }
    }
}
