using DeepSpaceSaga.Contracts;
using static DeepSpaceSaga.Engine.Tests.Ep0055Us0001Tk0003Tests;
using static DeepSpaceSaga.Engine.Tests.Ep0055Us0005Tk0002Tests;
using static DeepSpaceSaga.Engine.Tests.Ep0055Us0006Tk0002Tests;
using DeepSpaceSaga.Engine.Scenario;

namespace DeepSpaceSaga.Engine.Tests;

public sealed class Ep0055Us0017Tk0002Tests
{
    [Fact]
    public void SupportedVersions()
    {
        using var initial = CreateEngine(1000);
        Send(initial, Pass);
        var save = initial.CaptureSaveState();
        foreach (int version in new[] { 18, 19, 20, 21, 22 })
        {
            if (version < 20)
            {
                var migrated = ScenarioLoader.LoadFromFile(Path.Combine(SaveFixturesTests.Fixtures, $"Default-Save{version}.json"), true, true);
                Assert.Equal(22, migrated.SaveFormatVersion);
                Assert.Null(migrated.GameState.Flight);
                Assert.NotEmpty(migrated.GameState.SpaceObjects);
                continue;
            }
            var old = save with { SaveFormatVersion = version, GameState = save.GameState with { Flight = null, DemoCampaign = version < 22 ? null : save.GameState.DemoCampaign } };
            var restored = ScenarioLoader.LoadFromJson(ScenarioLoader.Serialize(old), true, true);
            using var e = CreateEngine();
            e.LoadScenario(restored, true);
            var view = At(e, 1000);
            Assert.Equal(FlightFinal.Pass, view.Flight!.Request.FinalMode);
            Assert.Equal("a", view.Flight.Id);
            Assert.NotNull(view.Objects[0].NavigationTargetX);
        }
    }

    [Fact]
    public void LegacyOrbitAndApproach()
    {
        using var old = ApproachCommandTests.CreateEngine(shipX: 9000, shipY: 10500, shipSpeedMps: 3000, shipDirectionDegrees: 270, targetX: 10000, targetY: 10000, targetDirectionDegrees: 90, trailDistanceKm: 1);
        var first = Send(old, new("legacy", 1, "SHIP", "ENGINE-1", NavigationComputerCommandTypes.Approach, TargetObjectId: "TARGET"));
        var route = first.Objects.Single(o => o.ObjectId == "SHIP").ApproachRoute!;
        var saved = old.CaptureSaveStateForTests(30000, SimulationSpeed.Speed1, 100);
        using var e = ApproachCommandTests.CreateEngine(trailDistanceKm: 1);
        e.LoadScenario(ScenarioLoader.LoadFromJson(ScenarioLoader.Serialize(saved), true, true), true);
        long end = (long)Math.Ceiling(route.DurationMs) + 1000;
        Assert.Null(At(e, end).Objects.Single(o => o.ObjectId == "SHIP").ApproachRoute);
        Assert.Null(At(e, end + 1000).Flight);
        using var current = Contact();
        var reject = Send(current, Order("old", new(FlightModes.Route)) with { CommandType = NavigationComputerCommandTypes.Approach, Flight = null, TargetObjectId = "OTHER" });
        Assert.Equal(CommandResultStatus.Rejected, Assert.Single(reject.CommandResults).Status);
    }

    [Fact]
    public void MissingTarget()
    {
        using var e = Contact();
        Send(e, Order("track", new(FlightModes.Intercept)) with { TargetObjectId = "OTHER" });
        var save = e.CaptureSaveState();
        e.LoadScenario(save with { GameState = save.GameState with { SpaceObjects = save.GameState.SpaceObjects.Take(1).ToArray() } }, true);
        var lost = e.CaptureSnapshot().Flight!;
        Assert.Equal("target_lost", lost.Reason);
        Assert.Null(lost.MeetingX); Assert.Null(lost.MeetingMs);
    }

    [Fact]
    public void CorruptionIsAtomic()
    {
        using var e = Contact();
        Send(e, Go(0, -300));
        var save = e.CaptureSaveState(); var gs = save.GameState; var order = gs.Flight!;
        foreach (var bad in new[] { order with { Phase = "Permit" }, order with { Phase = "invalid" }, order with { Index = 2 }, order with { X = double.NaN }, order with { ModuleId = "Motor" }, order with { Request = order.Request with { Mode = "route" } } })
        {
            Assert.Throws<ScenarioException>(() => e.LoadScenario(save with { GameState = gs with { Flight = bad } }, true));
            var after = e.CaptureSnapshot(); Assert.Equal(order.Id, after.Flight!.Id); Assert.Equal(gs.MotionTimeMs, after.MotionTimeMs);
            Assert.Equal(gs.PlayerTokens, after.PlayerCredits);
        }
    }

    [Fact]
    public void RestoreOrderEngine()
    {
        using var e = Contact(); Send(e, Go(0, -500));
        var save = e.CaptureSaveState(); var flight = save.GameState.Flight!;
        Assert.Throws<ScenarioException>(() => e.LoadScenario(save with { GameState = save.GameState with { Flight = flight with { SuspendedRoute = flight } } }, true));
        Assert.Equal(FlightStatus.Running, e.CaptureSnapshot().Flight!.Status);
    }
}
