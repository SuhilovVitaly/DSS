using DeepSpaceSaga.Contracts;

namespace DeepSpaceSaga.Engine.Tests;

public sealed class Ep0053Us0009Tk0001Tests
{
    [Theory]
    [InlineData(23500, 9360, 20000)]
    [InlineData(34140, 20000, 30640)]
    public void OriginalSaveKeepsStationAndThreeDayJourney(int edge, int portY, int startY)
    {
        using var game = ChapterFlow.Start();
        var save = game.CaptureSaveState();
        var world = save.GameState;
        var system = world.AuroraSystem!;
        var original = system with
        {
            Belt = system.Belt with { InnerRadius = 12500, OuterRadius = edge },
            Base = new("AR-BASE", 11120, portY + 480),
            Wrecks = new("AR-WRECKS", 10012, startY + 8),
            Bodies = [.. system.Bodies.Select(b =>
            {
                double radius = b.Elements.SemiMajorAxis / 16 - (edge == 23500 && b.Kind == AuroraBodyKind.GasGiant ? 10640 : 0);
                return b with { Elements = b.Elements with { SemiMajorAxis = radius, SemiMinorAxis = radius } };
            })],
            Satellites = [.. system.Satellites.Select(m => m with
            {
                Elements = m.Elements with { SemiMajorAxis = m.Elements.SemiMajorAxis / 16, SemiMinorAxis = m.Elements.SemiMinorAxis / 16 }
            })]
        };
        game.LoadScenario(save with { GameState = world with
        {
            AuroraSystem = original,
            SpaceObjects = world.SpaceObjects.Select(o => o with { PositionX = 10000, PositionY = o.ObjectId == "SPC-0002" ? portY : startY }).ToArray()
        } }, true);
        ChapterFlow.Fly(game);
        AuroraFlow.Reload(game);
        var survey = game.CaptureSaveState().GameState.DemoCampaign!.Knowledge!;
        Assert.Equal(portY, survey.Freeport.Y);
        Assert.Equal(startY, survey.Beacon.Y);
        ChapterFlow.Arrive(game);
        Assert.Equal(259200000L, game.RescueOrigin!.ArrivalCalendarMs);
    }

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
