using DeepSpaceSaga.Contracts;
using DeepSpaceSaga.Engine.Scenario;
using static DeepSpaceSaga.Engine.Tests.Ep0055Us0001Tk0003Tests;
using static DeepSpaceSaga.Engine.Tests.Ep0055Us0005Tk0002Tests;
using static DeepSpaceSaga.Engine.Tests.Ep0055Us0006Tk0002Tests;

namespace DeepSpaceSaga.Engine.Tests;

public sealed class Ep0055ReviewTests
{
    private static PlayerCommand Target(string id, FlightRequest request) =>
        Order(id, request) with { TargetObjectId = "OTHER" };

    private static PlayerCommand Through(double x, double y, bool slow = false) =>
        Order("route", new(FlightModes.Route, Points: [new(x, y)], FinalMode: FlightFinal.Pass, SlowOnArrival: slow));

    [Theory]
    [InlineData(144)]
    [InlineData(150)]
    [InlineData(-150)]
    [InlineData(300)]
    public void LateralPassFinishes(double x)
    {
        using var e = Contact(playerSpeed: 1000);
        Send(e, Through(x, 0));
        Assert.Equal(FlightStatus.Completed, At(e, 240000).Flight!.Status);
    }

    [Fact]
    public void BehindPassFirstEntry()
    {
        using var e = Contact(playerSpeed: 1000);
        Send(e, Through(0, 5));
        Assert.Equal(FlightStatus.Running, At(e, 121082).Flight!.Status);
        Assert.Equal(FlightStatus.Completed, At(e, 121083).Flight!.Status);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void InterceptIgnoresSnapshotCadence(bool restore)
    {
        using var whole = Contact(100, -100, 500, 90, 1200, 12, 250);
        using var split = Contact(100, -100, 500, 90, 1200, 12, 250);
        var intercept = Target("catch", new(FlightModes.Intercept));
        Send(whole, intercept);
        Send(split, intercept);
        var reference = At(whole, 30000);
        if (restore)
        {
            var save = split.CaptureSaveStateForTests(15125 * 300, SimulationSpeed.Speed1, 15125);
            split.LoadScenario(ScenarioLoader.LoadFromJson(ScenarioLoader.Serialize(save), true, true), true);
        }
        else
        {
            for (long ms = 25; ms < 30000; ms += 25) At(split, ms);
        }
        var actual = At(split, 30000);
        Assert.Equal(FlightStatus.Completed, reference.Flight!.Status);
        Assert.Equal(reference.Flight.Status, actual.Flight!.Status);
        Assert.Equal(587.9305, reference.Objects[0].X, 3);
        Assert.Equal(reference.Objects[0].X, actual.Objects[0].X, 6);
        Assert.Equal(reference.Objects[0].Y, actual.Objects[0].Y, 6);
        Assert.Equal(reference.Objects[0].Direction, actual.Objects[0].Direction, 6);
        Assert.Equal(reference.Flight!.MeetingMs, actual.Flight.MeetingMs);
    }

    [Fact]
    public void InfeasibleEscortKeepsRoute()
    {
        using var e = Contact(0, -100, 1500);
        Send(e, Go(0, -5000));
        var view = Send(e, Target("bad", new(FlightModes.KeepDistance, DistanceKm: 5, LimitMps: 1000)));
        Assert.Equal("go", view.Flight!.Id);
        Assert.Equal("target_fast", Assert.Single(view.CommandResults).ReasonCode);
        Assert.True(At(e, 1000).Objects[0].Y < 0);
    }

    [Theory]
    [InlineData(FlightModes.OrbitObject, 1000)]
    [InlineData(FlightModes.OrbitObject, 1500)]
    [InlineData(FlightModes.Intercept, 1000)]
    [InlineData(FlightModes.Route, 1000)]
    public void InvalidEditIsAtomic(string mode, int limit)
    {
        using var e = Contact(0, -100, 1500);
        var command = mode switch
        {
            FlightModes.OrbitObject => Target("a", new(mode, DistanceKm: 5, Clockwise: true)),
            FlightModes.Route => Order("a", new(mode, Points: [new(0, -50), new(null, null, "OTHER")],
                FinalMode: FlightFinal.Follow, DistanceKm: 5)),
            _ => Target("a", new(mode, InterceptKind: "Match"))
        };
        var initial = Send(e, command).Flight!;
        Assert.Equal(FlightStatus.Running, initial.Status);
        var view = Send(e, Order("edit", new(FlightModes.EditLimit, LimitMps: limit, ExpectedId: "a")));
        Assert.Equal(CommandResultStatus.Rejected, Assert.Single(view.CommandResults).Status);
        Assert.Equal(initial, view.Flight);
    }

    [Theory]
    [InlineData(ShipEngineCommandTypes.SpeedSynchronization)]
    [InlineData(ShipEngineCommandTypes.DirectionSynchronization)]
    public void HiddenSynchronizationKeepsRoute(string type)
    {
        using var e = Contact();
        var save = e.CaptureSaveState();
        var objects = save.GameState.SpaceObjects.Select(o => o.ObjectId == "OTHER" ? o with { IsKnown = false } : o).ToArray();
        e.LoadScenario(save with { GameState = save.GameState with { SpaceObjects = objects } }, true);
        Send(e, Go(0, -5000));
        var view = Send(e, new("hidden", 2, "PLAYER", "motor", type, TargetObjectId: "OTHER"));
        Assert.Equal(CommandReasonCodes.UnknownTarget, Assert.Single(view.CommandResults).ReasonCode);
        Assert.Equal(FlightStatus.Running, view.Flight!.Status);
        Assert.Equal("go", view.Flight.Id);
    }

    [Fact]
    public void AuroraRejectsPrearmedStationMatch()
    {
        using var g = ChapterFlow.Start();
        ChapterFlow.Fly(g);
        g.LoadScenario(g.CaptureSaveStateForTests(850000 * 300, SimulationSpeed.Speed0, 850000), true);
        var near = new FlightRequest(FlightModes.Route, Points: [new(null, null, "SPC-0002")],
            FinalMode: FlightFinal.Near, RadiusSource: "Manual", DistanceKm: 180);
        ulong number = 0;
        foreach (var request in new[] { near, near with { Points = [new(1, 1), .. near.Points] },
            new(FlightModes.Intercept, InterceptKind: "Match"), new(FlightModes.MatchVelocity) })
        {
            string id = $"bypass-{++number}";
            var view = Send(g, new(id, number, g.PlayerShipObjectId!, "rescue-engine", ShipEngineCommandTypes.FlightOrder,
                TargetObjectId: request.Mode == FlightModes.Route ? null : "SPC-0002", Flight: request));
            Assert.Contains(view.CommandResults, r => r.CommandId == id && r.ReasonCode == "tutorial_sync");
        }
    }

    [Fact]
    public void ResumeKeepsIdAndSingleSlowdown()
    {
        using var e = Contact(playerSpeed: 1000);
        Send(e, Through(0, -200, true));
        var first = e.CaptureSnapshotForTests(9000000, SimulationSpeed.Speed4, 30000);
        Assert.True(first.Flight!.Slowed);
        e.ReceiveCommand(Order("pause", new(FlightModes.Pause, ExpectedId: "route")));
        Assert.Equal(FlightStatus.Paused, At(e, first.MotionTimeMs).Flight!.Status);
        e.ReceiveCommand(Order("resume", new(FlightModes.Resume, ExpectedId: "route")));
        var resumed = At(e, first.MotionTimeMs);
        Assert.Equal("route", resumed.Flight!.Id);
        Assert.True(resumed.Flight.Slowed);
        Assert.Contains(resumed.CommandResults, r => r.CommandId == "resume" && r.Status == CommandResultStatus.Executed);
        var save = e.CaptureSaveStateForTests(first.MotionTimeMs * 300, SimulationSpeed.Speed1, first.MotionTimeMs);
        e.LoadScenario(ScenarioLoader.LoadFromJson(ScenarioLoader.Serialize(save), true, true), true);
        var final = e.CaptureSnapshotForTests(9000000, SimulationSpeed.Speed4, 30000);
        Assert.Equal(30000, final.MotionTimeMs);
        Assert.Equal(FlightStatus.Completed, final.Flight!.Status);
    }

    [Fact]
    public void EscapeManualSaveAndReturn()
    {
        using var e = Contact(0, 300, 500);
        Send(e, Go(0, -9000));
        Send(e, Target("escape", new(FlightModes.Escape)));
        var manual = Send(e, Order("manual", new(FlightModes.SetSpeed, SpeedMps: 0)));
        Assert.Equal("go", manual.Flight!.SuspendedRoute!.Id);
        e.LoadScenario(e.CaptureSaveState(), true);
        var resumed = Send(e, Order("return", new(FlightModes.Resume, ExpectedId: "go")));
        Assert.Equal("go", resumed.Flight!.Id);
        Assert.Null(resumed.Flight.SuspendedRoute);
    }

    [Fact]
    public void SuspendedReceiptSurvivesEviction()
    {
        using var e = Contact(0, 300, 500, turn: 45);
        var route = Order("a", new(FlightModes.Route, Points: [new(0, -5), new(0, -5000)], FinalMode: FlightFinal.Stop));
        Send(e, route);
        Assert.Equal(1, At(e, 2000).Flight!.Index);
        e.ReceiveCommand(Target("away", new(FlightModes.Escape)));
        At(e, 2000);
        Assert.Equal(1, At(e, 63000).Flight!.SuspendedRoute!.Index);
        for (int i = 0; i < 4100; i++)
        {
            e.ReceiveCommand(Order($"stale-{i}", new(FlightModes.Cancel, ExpectedId: "missing")));
            if (i % 100 == 0) At(e, 63000);
        }
        At(e, 63000);
        e.ReceiveCommand(route);
        Assert.Equal(1, At(e, 63000).Flight!.SuspendedRoute!.Index);
    }

    [Fact]
    public void RejectCorruptContinuationBeforeReplacingWorld()
    {
        using var e = Contact();
        var good = Send(e, Go(0, -500)).Flight!;
        var save = e.CaptureSaveState();
        foreach (var bad in new[] { good with { Axes = FlightAxes.Heading }, good with { Phase = "Matching" },
            good with { Phase = "Leg" }, good with { InterceptHeading = 90, InterceptSpeedKmS = 1 },
            new FlightState("dock", "PLAYER", "motor", new(FlightModes.AutoDock), "OTHER", Phase: "PortApproach"),
            new FlightState("speed", "PLAYER", "motor", new(FlightModes.SetSpeed, SpeedMps: 1000), Phase: "Accelerate") })
        {
            var invalid = save with { GameState = save.GameState with { Flight = bad } };
            Assert.Throws<ScenarioException>(() => ScenarioLoader.LoadFromJson(ScenarioLoader.Serialize(invalid), true, true));
            Assert.Throws<ScenarioException>(() => e.LoadScenario(invalid, true));
            Assert.Equal(good, e.CaptureSnapshot().Flight);
        }
    }
}
