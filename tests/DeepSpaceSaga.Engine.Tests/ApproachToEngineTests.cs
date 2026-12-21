using DeepSpaceSaga.Contracts;
using DeepSpaceSaga.Engine.Scenario;
using static DeepSpaceSaga.Engine.Tests.Ep0055Us0001Tk0003Tests;
using static DeepSpaceSaga.Engine.Tests.Ep0055Us0005Tk0002Tests;
using static DeepSpaceSaga.Engine.Tests.Ep0055Us0006Tk0002Tests;

namespace DeepSpaceSaga.Engine.Tests;

public sealed class ApproachToEngineTests
{
    private static FlightRequest Live => new(FlightModes.Route, Points: [new(null, null, "OTHER")],
        FinalMode: FlightFinal.Pass, PilotSpeed: true);

    [Theory]
    [InlineData(1)]
    [InlineData(5)]
    public void SlowApproachToGeneratedStationSurvivesSave(int speedMps)
    {
        using var e = OrbitalSynchronizationTests.Create(1);
        const string station = OrbitalSynchronizationTests.Station;
        PlayerCommand Command(string id, FlightRequest request) => Order(id, request) with
        {
            ObjectId = OrbitalSynchronizationTests.Ship, ModuleId = OrbitalSynchronizationTests.EngineId
        };
        Send(e, Command("slow", new(FlightModes.SetSpeed, SpeedMps: speedMps)));
        var slow = At(e, 30000);
        Assert.Equal(speedMps / 1000d, OrbitalSynchronizationTests.Player(slow).SpeedKmS, 8);
        Send(e, Command("pass", Live with { Points = [new(null, null, station)] }));
        var before = At(e, 30273);
        var pass = Assert.IsType<ApproachRoute>(before.Flight!.PassRoute);
        Assert.NotNull(pass.Track!.Orbit);
        var save = e.CaptureSaveStateForTests(before.GameTimeMs, SimulationSpeed.Speed1, 30273);
        e.LoadScenario(ScenarioLoader.LoadFromJson(ScenarioLoader.Serialize(save), true, isSave: true), true);
        var resumed = At(e, 31111);
        Assert.Equal(pass with { ElapsedMs = pass.ElapsedMs + 838 }, resumed.Flight!.PassRoute);
    }

    [Fact]
    public void StraightOvertakeSurvivesSaveAndRejectsChangedTurnBoundary()
    {
        using var e = Contact(300, -2400, 1000, 0, 3000);
        var pass = Send(e, Order("live", Live)).Flight!.PassRoute!;
        long joined = (long)Math.Ceiling(pass.AlignmentMs!.Value);
        Assert.InRange(joined, 1, (long)pass.DurationMs - 2000);
        var at = At(e, joined);
        Assert.Equal(300, at.Objects[0].X, 5);
        var save = e.CaptureSaveStateForTests(at.GameTimeMs, SimulationSpeed.Speed1, joined);
        var flight = at.Flight!;
        foreach (double ms in new[] { pass.AlignmentMs.Value + 1, pass.DurationMs + 1 })
        {
            var altered = flight with { PassRoute = flight.PassRoute! with { AlignmentMs = ms } };
            var corrupt = save with { GameState = save.GameState with { Flight = altered } };
            Assert.Throws<ScenarioException>(() =>
                ScenarioLoader.LoadFromJson(ScenarioLoader.Serialize(corrupt), true, isSave: true));
        }
        e.LoadScenario(ScenarioLoader.LoadFromJson(ScenarioLoader.Serialize(save), true, isSave: true), true);
        var next = At(e, joined + 1234);
        Assert.Equal(pass with { ElapsedMs = joined + 1234 }, next.Flight!.PassRoute);
        Assert.Equal(300, next.Objects[0].X, 5);
        Assert.Equal(FlightStatus.Completed, At(e, (long)Math.Ceiling(pass.DurationMs)).Flight!.Status);
    }

    [Fact]
    public void MovingTargetIsMetOnCourseAcrossSaveAndUnevenTimeSteps()
    {
        using var e = Contact(0, -1000, 1000, 0, 3000);
        var pass = Send(e, Order("live", Live)).Flight!;
        Assert.Equal("OTHER", pass.TargetId);
        Assert.Equal(-1500, pass.PassRoute!.TargetY, 6);
        var at = At(e, 7234);
        var save = e.CaptureSaveStateForTests(at.GameTimeMs, SimulationSpeed.Speed1, 7234);
        e.LoadScenario(ScenarioLoader.LoadFromJson(ScenarioLoader.Serialize(save), true, isSave: true), true);
        Assert.Equal(at.Flight!.PassRoute, e.CaptureSnapshot().Flight!.PassRoute);
        Assert.Equal(FlightStatus.Running, At(e, 49999).Flight!.Status);
        var end = At(e, 50000);
        Assert.Equal(FlightStatus.Completed, end.Flight!.Status);
        Assert.Equal(-1500, end.Objects[0].Y, 6);
        Assert.Equal(end.Objects.Single(o => o.ObjectId == "OTHER").Y, end.Objects[0].Y, 6);
        Assert.Equal(3, end.Objects[0].SpeedKmS);
        Assert.Equal(0, end.Objects[0].Direction, 6);
    }

    [Fact]
    public void PassUsesFutureSpeedAcrossSaveBeforeTheShipOvertakesItsTarget()
    {
        using var e = Contact(1000, 0, 1200, 90, 1000, thrust: 40);
        Send(e, Order("speed", new(FlightModes.SetSpeed, SpeedMps: 1400)));
        Send(e, Order("live", Live));
        var early = At(e, 375);
        Assert.Equal(1.5, early.Objects[0].Direction, 6);
        Assert.Null(early.Flight!.Reason);
        var planned = Assert.IsType<ApproachRoute>(early.Flight.PassRoute);
        var save = e.CaptureSaveStateForTests(early.GameTimeMs, SimulationSpeed.Speed1, 375);
        var forged = planned with { Profile = planned.Profile! with { EndMs = planned.DurationMs + 1 } };
        var corrupt = save with { GameState = save.GameState with { Flight = early.Flight with { PassRoute = forged } } };
        Assert.Throws<ScenarioException>(() =>
            ScenarioLoader.LoadFromJson(ScenarioLoader.Serialize(corrupt), true, isSave: true));
        e.LoadScenario(ScenarioLoader.LoadFromJson(ScenarioLoader.Serialize(save), true, isSave: true), true);
        var later = At(e, 11000);
        Assert.Equal("live", later.Flight!.Id);
        Assert.Equal(1.4, later.Objects[0].SpeedKmS, 6);
        Assert.Equal(planned with { ElapsedMs = 11000 }, later.Flight.PassRoute);
        Assert.Null(later.Flight.Reason);
    }

    [Fact]
    public void PilotAccelerationMakesTheSameLiveOrderFeasible()
    {
        using var e = Contact(0, -1000, 1200, 0, 1000, thrust: 40);
        Assert.Equal("unreachable", Send(e, Order("live", Live)).Flight!.Reason);
        Send(e, Order("speed", new(FlightModes.SetSpeed, SpeedMps: 1400)));
        var early = At(e, 1000);
        Assert.Equal(1.04, early.Objects[0].SpeedKmS, 6);
        Assert.Null(early.Flight!.Reason);
        Assert.Equal(510000, early.Flight.PassRoute!.DurationMs, 5);
        var later = At(e, 11000);
        Assert.Equal("live", later.Flight!.Id);
        Assert.Equal(1.4, later.Objects[0].SpeedKmS, 6);
        Assert.NotNull(later.Flight.PassRoute);
        Assert.Null(later.Flight.Reason);
    }

    private static FlightRequest PassRequest => new(FlightModes.Route, Points: [new(1200, -1000)],
        FinalMode: FlightFinal.Pass, HeadingDeg: 90, PilotSpeed: true);

    [Theory]
    [InlineData(1200, 1.04, 1.08)]
    [InlineData(800, .96, .92)]
    [InlineData(0, .96, .92)]
    public void StartingAndRetargetingApproachKeepsTheSpeedOrder(double targetMps, double first, double second)
    {
        using var e = Contact(playerSpeed: 1000, thrust: 40);
        Send(e, Order("throttle", new(FlightModes.SetSpeed, SpeedMps: targetMps)));
        e.ReceiveCommand(Order("pass", PassRequest));
        var started = At(e, 1000);
        Assert.Equal(first, started.Objects[0].SpeedKmS, 7);
        Assert.Equal(targetMps, started.Flight!.PilotTargetMps);
        e.ReceiveCommand(Order("retarget", PassRequest with { Points = [new(-500, -900)] }));
        var redirected = At(e, 2000);
        Assert.Equal(second, redirected.Objects[0].SpeedKmS, 7);
        Assert.Equal("retarget", redirected.Flight!.Id);
        Assert.Equal(targetMps, redirected.Flight.PilotTargetMps);
        var end = At(e, 26000);
        Assert.Equal(targetMps / 1000, end.Objects[0].SpeedKmS, 7);
        Assert.Equal("retarget", end.Flight!.Id);
        Assert.Null(end.Flight.PilotTargetMps);
        Assert.Equal(targetMps == 0 ? "need_speed" : null, end.Flight.Reason);
    }

    [Theory]
    [InlineData(SpeedDirection.Accelerate, false, 1.08)]
    [InlineData(SpeedDirection.Accelerate, true, 1.08)]
    [InlineData(SpeedDirection.Brake, false, .92)]
    public void ApproachPreservesManualThrustUntilRelease(SpeedDirection direction, bool latched, double expected)
    {
        using var e = Contact(playerSpeed: 1000, thrust: 40);
        var hold = new PlayerCommand("hold", 1, "PLAYER", "motor", ShipEngineCommandTypes.SpeedHold,
            SpeedDirection: direction, Active: true, Latched: latched);
        Send(e, hold);
        e.ReceiveCommand(Order("pass", PassRequest));
        var started = At(e, 1000);
        Assert.Equal(latched, started.Objects[0].SpeedHoldLatched);
        Assert.NotNull(started.Objects[0].SpeedHoldAccelerationKmS2);
        e.ReceiveCommand(hold with { CommandId = "release", ClientSequence = 3, Active = false, Latched = false });
        At(e, 2000);
        var end = At(e, 3000);
        Assert.Equal(expected, end.Objects[0].SpeedKmS, 7);
        Assert.Null(end.Objects[0].SpeedHoldAccelerationKmS2);
        Assert.Equal("pass", end.Flight!.Id);
    }

    [Theory]
    [InlineData(1400, 1.08)]
    [InlineData(600, .92)]
    public void CrossingBeforeThePresetIsReachedDoesNotCutThrust(double targetMps, double intermediate)
    {
        using var e = Contact(playerSpeed: 1000, thrust: 40);
        Send(e, Order("throttle", new(FlightModes.SetSpeed, SpeedMps: targetMps)));
        Send(e, Order("pass", PassRequest with { Points = [new(0, -5)], HeadingDeg = 0 }));
        var after = At(e, 2000);
        Assert.True(after.Objects[0].Y < -5);
        Assert.Equal(intermediate, after.Objects[0].SpeedKmS, 7);
        Assert.Equal(targetMps, after.Flight!.Request.SpeedMps);
        Assert.Equal(targetMps / 1000, At(e, 11000).Objects[0].SpeedKmS, 7);
    }

    [Fact]
    public async Task ClickWakesTheSnapshotLoopWithoutWaitingForTheNextSecond()
    {
        using var e = Contact(1200, -1000, 300, 90, 1000);
        await using var snapshots = e.RunAsync().GetAsyncEnumerator();
        Assert.True(await snapshots.MoveNextAsync());
        e.ReceiveCommand(Order("pass", PassRequest));
        var next = snapshots.MoveNextAsync();
        bool immediate = next.IsCompletedSuccessfully;
        Assert.True(await next);
        Assert.True(immediate);
        Assert.Equal("pass", snapshots.Current.Flight?.Id);
        Assert.NotNull(snapshots.Current.Flight!.PassRoute);
    }

    [Fact]
    public void FixedPoseSurvivesThrottleAndSaveWithoutTrackingTheMovingObject()
    {
        using var e = Contact(1200, -1000, 300, 90, 1000);
        var order = Send(e, Order("pass", PassRequest)).Flight!;
        Assert.Null(order.TargetId);
        Send(e, Order("speed", new(FlightModes.SetSpeed, SpeedMps: 1500)));
        var curve = At(e, 1500).Flight!.PassRoute;
        Assert.NotNull(curve);
        Assert.Equal(1, curve.SpeedKmS, 6);
        Assert.Equal(1.5, curve.Profile!.CruiseKmS, 6);
        Assert.Equal(1500, curve.ElapsedMs);
        e.LoadScenario(e.CaptureSaveStateForTests(450000, SimulationSpeed.Speed1, 1500), true);
        var saved = e.CaptureSnapshot().Flight!;
        Assert.Equal("pass", saved.Id);
        Assert.Equal(curve, saved.PassRoute);
        Assert.Equal(90, saved.Request.HeadingDeg);
        Assert.Equal(new FlightPoint(1200, -1000), Assert.Single(saved.Request.Points));
        var end = At(e, 250000);
        Assert.Equal(FlightStatus.Completed, end.Flight!.Status);
        Assert.Equal(1.5, end.Objects[0].SpeedKmS, 6);
        Assert.Equal(90, end.Objects[0].Direction, 6);
        Assert.Equal(-1000, end.Objects[0].Y, 5);
        Assert.True(end.Objects[0].X > 1200);
    }

    [Fact]
    public void HeadingRequiresSinglePilotControlledPass()
    {
        foreach (var invalid in new[]
        {
            PassRequest with { HeadingDeg = -1 }, PassRequest with { HeadingDeg = 361 },
            PassRequest with { Points = [new(1, 2), new(3, 4)] },
            PassRequest with { PilotSpeed = false }, PassRequest with { FinalMode = FlightFinal.Stop }
        })
        {
            using var e = Contact(1200, -1000, 300, 90, 1000);
            Assert.Null(Send(e, Order("bad", invalid)).Flight);
        }
    }
}
