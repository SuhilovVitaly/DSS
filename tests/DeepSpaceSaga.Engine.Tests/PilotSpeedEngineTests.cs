using DeepSpaceSaga.Contracts;
using DeepSpaceSaga.Engine.Scenario;
using static DeepSpaceSaga.Engine.Tests.Ep0055Us0001Tk0003Tests;
using static DeepSpaceSaga.Engine.Tests.Ep0055Us0005Tk0002Tests;
using static DeepSpaceSaga.Engine.Tests.Ep0055Us0006Tk0002Tests;

namespace DeepSpaceSaga.Engine.Tests;

public sealed class PilotSpeedEngineTests
{
    [Theory]
    [InlineData(FlightModes.AlignTo)]
    [InlineData(FlightModes.Route)]
    [InlineData(FlightModes.Follow)]
    [InlineData(FlightModes.KeepDistance)]
    [InlineData(FlightModes.OrbitObject)]
    public void ChangingGuidanceDoesNotDiscardPreset(string mode)
    {
        using var e = Contact(0, -2000, 500, 90, 1000, thrust: 40);
        Send(e, Order("throttle", new(FlightModes.SetSpeed, SpeedMps: 2000)));
        FlightRequest request = mode switch
        {
            FlightModes.AlignTo => new(mode, HeadingDeg: 90),
            FlightModes.Route => new(mode, Points: [new(0, -2000)], FinalMode: FlightFinal.Stop),
            FlightModes.OrbitObject => new(mode, DistanceKm: 100, Clockwise: true),
            _ => new(mode, DistanceKm: 20)
        };
        var command = Order("pilot", request with { PilotSpeed = true });
        if (mode is not (FlightModes.Route or FlightModes.AlignTo)) command = command with { TargetObjectId = "OTHER" };
        var issued = Send(e, command);
        Assert.Equal(2000, issued.Flight!.PilotTargetMps);
        Assert.Equal(1.08, At(e, 2000).Objects[0].SpeedKmS, 6);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void StopSurvivesShortFlightAndReload(bool turn)
    {
        using var e = Contact(playerSpeed: 1000, thrust: 40);
        FlightRequest request = turn ? new(FlightModes.AlignTo, HeadingDeg: 4) :
            new(FlightModes.Route, Points: [new(0, -5)], FinalMode: FlightFinal.Pass);
        Send(e, Order("short", request with { PilotSpeed = true }));
        Send(e, Order("stop", new(FlightModes.SetSpeed, SpeedMps: 0)));
        var mid = At(e, 2000);
        Assert.Equal(.92, mid.Objects[0].SpeedKmS, 6);
        var save = e.CaptureSaveStateForTests(mid.GameTimeMs, SimulationSpeed.Speed1, 2000);
        e.LoadScenario(ScenarioLoader.LoadFromJson(ScenarioLoader.Serialize(save), true, isSave: true), true);
        Assert.Equal(0, At(e, 30000).Objects[0].SpeedKmS);
        Assert.Equal(0, At(e, 65000).Objects[0].SpeedKmS);
    }

    private static PlayerCommand Catch => Order("catch", new(FlightModes.Intercept,
        InterceptKind: FlightRequest.CoastIntercept, PilotSpeed: true)) with { TargetObjectId = "OTHER" };

    [Theory]
    [InlineData(1500, 1.08)]
    [InlineData(500, .92)]
    public void InterceptInheritsThePilotsPresetEvenAfterEarlyContact(double preset, double afterTwoSeconds)
    {
        using var e = Contact(0, -5, playerSpeed: 1000, thrust: 40);
        Send(e, Order("throttle", new(FlightModes.SetSpeed, SpeedMps: preset)));
        var issued = Send(e, Catch);
        Assert.Equal(preset, issued.Flight!.PilotTargetMps);
        var after = At(e, 2000);
        Assert.Equal(afterTwoSeconds, after.Objects[0].SpeedKmS, 6);
        Assert.Equal(FlightModes.SetSpeed, after.Flight!.Request.Mode);
        Assert.Equal(preset, after.Flight.Request.SpeedMps);
        Assert.Equal(preset / 1000, At(e, 13000).Objects[0].SpeedKmS, 6);
    }

    [Theory]
    [InlineData(FlightRequest.CoastIntercept)]
    [InlineData("Match")]
    public void OppositeTurnsResumeFromSavedProgress(string kind)
    {
        using var e = Contact(50, 0, 600, 0, 1000, thrust: 40);
        var command = Order("parallel", new(FlightModes.Intercept, InterceptKind: kind, PilotSpeed: true))
            with { TargetObjectId = "OTHER" };
        Send(e, command);
        var mid = At(e, 32123);
        Assert.NotNull(mid.Flight!.CoastCourse?.Curve);
        var save = e.CaptureSaveStateForTests(mid.GameTimeMs, SimulationSpeed.Speed1, 32123);
        var expected = At(e, 110000);
        Assert.Equal(FlightStatus.Completed, expected.Flight!.Status);
        e.LoadScenario(ScenarioLoader.LoadFromJson(ScenarioLoader.Serialize(save), true, isSave: true), true);
        var loaded = e.CaptureSnapshot().Flight!;
        Assert.Equal(mid.Flight.CoastCourse, loaded.CoastCourse);
        Assert.Equal(mid.Flight.MeetingMs, loaded.MeetingMs);
        var end = At(e, 110000);
        Assert.Equal(FlightStatus.Completed, end.Flight!.Status);
        Assert.Equal(expected.Objects[0].X, end.Objects[0].X, 5);
        Assert.Equal(expected.Objects[0].Y, end.Objects[0].Y, 5);
        Assert.Equal(kind == "Match" ? .6 : 1, end.Objects[0].SpeedKmS, 6);
    }

    [Fact]
    public void MeetingRestoresRemainingTurnLockAndRejectsInvalidDuration()
    {
        using var e = Contact(-500, -1000, playerSpeed: 1000, thrust: 40);
        var command = Order("meeting", new(FlightModes.Intercept, InterceptKind: "Match", PilotSpeed: true))
            with { TargetObjectId = "OTHER" };
        Send(e, command);
        var start = At(e, 100);
        var initial = e.CaptureSaveStateForTests(start.GameTimeMs, SimulationSpeed.Speed1, 100);
        var moved = initial.GameState.SpaceObjects.Select(o => o.ObjectId == "OTHER"
            ? o with { PositionX = 500 } : o).ToArray();
        e.LoadScenario(initial with { GameState = initial.GameState with { SpaceObjects = moved } }, true);
        var mid = At(e, 2317);
        var held = Assert.IsType<MeetingTurnLock>(mid.Flight!.TurnLock);
        Assert.Equal(3683, held.RemainingMs);
        var save = e.CaptureSaveStateForTests(mid.GameTimeMs, SimulationSpeed.Speed1, 2317);
        e.LoadScenario(ScenarioLoader.LoadFromJson(ScenarioLoader.Serialize(save), true, isSave: true), true);
        Assert.Equal(held, e.CaptureSnapshot().Flight!.TurnLock);
        Assert.Equal(1, At(e, 5999).Flight!.TurnLock!.RemainingMs);
        Assert.Null(At(e, 6000).Flight!.TurnLock);
        var invalid = save.GameState.Flight! with { TurnLock = held with { RemainingMs = 5001 } };
        Assert.Throws<ScenarioException>(() => e.LoadScenario(save with
            { GameState = save.GameState with { Flight = invalid } }, true));
    }

    [Fact]
    public void MeetingTracksAnObjectAboveEngineLimitWithoutTryingToMatchIt()
    {
        using var e = Contact(700, 0, 9000, 90, 1000, thrust: 40);
        var meet = Order("meet", new(FlightModes.Intercept, InterceptKind: "Match", PilotSpeed: true))
            with { TargetObjectId = "OTHER" };
        Send(e, meet);
        var pursuit = At(e, 1375);
        Assert.Equal(FlightStatus.Running, pursuit.Flight!.Status);
        Assert.Equal("unreachable", pursuit.Flight.Reason);
        Assert.Equal(5.5, pursuit.Objects[0].Direction, 6);
        Assert.Equal(1, pursuit.Objects[0].SpeedKmS);
    }

    [Theory]
    [InlineData(FlightRequest.CoastIntercept)]
    [InlineData("Match")]
    public void RestoreInsideSteeringSamplePreservesThrustAndTurn(string kind)
    {
        using var e = Contact(700, 0, 1200, 90, 1000, thrust: 40);
        Send(e, Order("throttle", new(FlightModes.SetSpeed, SpeedMps: 2000)));
        Send(e, Order("track", new(FlightModes.Intercept, InterceptKind: kind, PilotSpeed: true))
            with { TargetObjectId = "OTHER" });
        var mid = At(e, 7317);
        var slice = Assert.IsType<GuidanceSlice>(mid.Flight!.Slice);
        Assert.Equal(17, slice.ElapsedMs);
        var save = e.CaptureSaveStateForTests(mid.GameTimeMs, SimulationSpeed.Speed1, 7317);
        var expected = At(e, 20000);
        e.LoadScenario(ScenarioLoader.LoadFromJson(ScenarioLoader.Serialize(save), true, isSave: true), true);
        Assert.Equal(slice, e.CaptureSnapshot().Flight!.Slice);
        var actual = At(e, 20000);
        Assert.Equal(expected.Objects[0].X, actual.Objects[0].X, 7);
        Assert.Equal(expected.Objects[0].Y, actual.Objects[0].Y, 7);
        Assert.Equal(expected.Objects[0].Direction, actual.Objects[0].Direction, 7);
        Assert.Equal(expected.Objects[0].SpeedKmS, actual.Objects[0].SpeedKmS, 7);
        var bad = save.GameState.Flight! with { Slice = slice with { ElapsedMs = 50 } };
        Assert.Throws<ScenarioException>(() => e.LoadScenario(save with
            { GameState = save.GameState with { Flight = bad } }, true));
    }

    [Fact]
    public void MeetingRestoresEarlyTransitionDuringTurn()
    {
        // Scale the crossing encounter to this fixture's 4 km/s engine.
        using var e = Contact(-121, 88, 2363.9242436356495, 1.4583474299805843, 1958, thrust: 20);
        Send(e, Order("throttle", new(FlightModes.SetSpeed, SpeedMps: 2950)));
        Send(e, Order("meet", new(FlightModes.Intercept, InterceptKind: "Match", PilotSpeed: true))
            with { TargetObjectId = "OTHER" });
        var mid = At(e, 1111);
        var entry = Assert.IsType<ApproachRoute>(mid.Flight!.PassRoute);
        Assert.InRange(mid.Flight.RemainingMs, 1, 10000);
        var save = e.CaptureSaveStateForTests(mid.GameTimeMs, SimulationSpeed.Speed1, 1111);
        var expected = At(e, 37000);
        Assert.Equal(FlightStatus.Completed, expected.Flight!.Status);
        e.LoadScenario(ScenarioLoader.LoadFromJson(ScenarioLoader.Serialize(save), true, isSave: true), true);
        Assert.Equal(mid.Flight.RemainingMs, e.CaptureSnapshot().Flight!.RemainingMs);
        var actual = At(e, 37000);
        Assert.Equal(expected.Flight.Status, actual.Flight!.Status);
        Assert.Equal(expected.Objects[0].X, actual.Objects[0].X, 7);
        Assert.Equal(expected.Objects[0].Y, actual.Objects[0].Y, 7);
        var invalid = save.GameState.Flight! with { RemainingMs = (long)Math.Ceiling(entry.DurationMs) };
        Assert.Throws<ScenarioException>(() => e.LoadScenario(save with
            { GameState = save.GameState with { Flight = invalid } }, true));
    }

    [Fact]
    public void MeetingRestoresShortenedBurnAndCompletesOnTheSameTick()
    {
        using var e = Contact(0, -400, 500, 0, 1000, thrust: 40);
        Send(e, Order("throttle", new(FlightModes.SetSpeed, SpeedMps: 2000)));
        Send(e, Order("meet", new(FlightModes.Intercept, InterceptKind: "Match", PilotSpeed: true))
            with { TargetObjectId = "OTHER" });
        var mid = At(e, 7317);
        var entry = Assert.IsType<ApproachRoute>(mid.Flight!.PassRoute);
        Assert.Equal(7317, entry.ElapsedMs);
        Assert.InRange(mid.Flight.PilotTargetMps!.Value, 1813, 1814);
        var save = e.CaptureSaveStateForTests(mid.GameTimeMs, SimulationSpeed.Speed1, 7317);
        var expected = At(e, 53200);
        Assert.Equal(FlightStatus.Completed, expected.Flight!.Status);
        e.LoadScenario(ScenarioLoader.LoadFromJson(ScenarioLoader.Serialize(save), true, isSave: true), true);
        Assert.Equal(entry, e.CaptureSnapshot().Flight!.PassRoute);
        Assert.Equal(FlightStatus.Running, At(e, 53199).Flight!.Status);
        var actual = At(e, 53200);
        Assert.Equal(expected.Flight.Status, actual.Flight!.Status);
        Assert.Equal(expected.Objects[0].Y, actual.Objects[0].Y, 7);
        Assert.Equal(.5, actual.Objects[0].SpeedKmS, 6);
        var invalid = save.GameState.Flight! with { PassRoute = entry with { TargetDirection = 90 } };
        Assert.Throws<ScenarioException>(() => e.LoadScenario(save with
            { GameState = save.GameState with { Flight = invalid } }, true));
    }

    [Fact]
    public void MeetingPreservesPilotThrustReacquiresAndRestoresCourse()
    {
        using var e = Contact(700, 0, 1200, 90, 1000, thrust: 40);
        Send(e, Order("throttle", new(FlightModes.SetSpeed, SpeedMps: 2000)));
        var meet = Order("meet", new(FlightModes.Intercept, InterceptKind: "Match", PilotSpeed: true))
            with { TargetObjectId = "OTHER" };
        var start = Send(e, meet);
        Assert.Equal(2000, start.Flight!.PilotTargetMps);
        var pursuit = At(e, 1000);
        Assert.Equal("unreachable", pursuit.Flight!.Reason);
        Assert.Equal(4, pursuit.Objects[0].Direction, 6);
        Assert.Equal(1.04, pursuit.Objects[0].SpeedKmS, 6);
        var fast = At(e, 26317);
        Assert.Equal("Closing", fast.Flight!.Phase);
        Assert.NotNull(fast.Flight.CoastCourse);
        var save = e.CaptureSaveStateForTests(fast.GameTimeMs, SimulationSpeed.Speed1, 26317);
        e.LoadScenario(ScenarioLoader.LoadFromJson(ScenarioLoader.Serialize(save), true, isSave: true), true);
        var loaded = e.CaptureSnapshot().Flight!;
        Assert.Equal(fast.Flight.CoastCourse, loaded.CoastCourse);
        Assert.Equal(683, loaded.RemainingMs);
        var end = At(e, 26317 + loaded.MeetingMs!.Value + 120000);
        Assert.Equal("meet", end.Flight!.Id);
        Assert.Equal(FlightStatus.Completed, end.Flight.Status);
        Assert.Equal(1.2, end.Objects[0].SpeedKmS, 6);
        Assert.Equal(90, end.Objects[0].Direction, 6);
    }

    [Fact]
    public void AccelerationDuringPursuitLeadsToAnInterceptOnTheSameOrder()
    {
        using var e = Contact(700, 0, 1200, 90, 1000, thrust: 40);
        Send(e, Order("throttle", new(FlightModes.SetSpeed, SpeedMps: 2000)));
        Send(e, Catch);
        var early = At(e, 1000);
        Assert.Equal(4, early.Objects[0].Direction, 6);
        Assert.Equal(1.04, early.Objects[0].SpeedKmS, 6);
        Assert.Equal("unreachable", early.Flight!.Reason);
        var fast = At(e, 26317);
        Assert.Equal("catch", fast.Flight!.Id);
        Assert.Equal(2, fast.Objects[0].SpeedKmS, 6);
        Assert.NotNull(fast.Flight.CoastCourse);
        Assert.Equal(683, fast.Flight.RemainingMs);
        var save = e.CaptureSaveStateForTests(fast.GameTimeMs, SimulationSpeed.Speed1, 26317);
        e.LoadScenario(ScenarioLoader.LoadFromJson(ScenarioLoader.Serialize(save), true, isSave: true), true);
        var loaded = e.CaptureSnapshot().Flight!;
        Assert.Equal(fast.Flight.CoastCourse, loaded.CoastCourse);
        Assert.Equal(683, loaded.RemainingMs);
        var end = At(e, 26317 + loaded.MeetingMs!.Value);
        Assert.Equal(FlightStatus.Completed, end.Flight!.Status);
        Assert.Equal(2, end.Objects[0].SpeedKmS, 6);
    }

    [Fact]
    public void InterceptDoesNotReleaseHeldThrust()
    {
        using var e = Contact(700, 0, 1200, 90, 1000, thrust: 40);
        Send(e, new PlayerCommand("hold", 1, "PLAYER", "motor", ShipEngineCommandTypes.SpeedHold,
            SpeedDirection: SpeedDirection.Accelerate, Active: true));
        Send(e, Catch);
        var flying = At(e, 2000);
        Assert.Equal(1.08, flying.Objects[0].SpeedKmS, 6);
        Assert.NotNull(flying.Objects[0].SpeedHoldAccelerationKmS2);
        Assert.Equal("catch", flying.Flight!.Id);
    }

    [Fact]
    public void PresetChangesSpeedWithoutReplacingInterceptAndSurvivesSave()
    {
        using var e = Contact(0, -1000, 1200, 0, 2000);
        Assert.NotNull(Send(e, Catch).Flight!.MeetingMs);
        var preset = Order("slow", new(FlightModes.SetSpeed, SpeedMps: 500));
        var pending = Send(e, preset);
        Assert.Equal("catch", pending.Flight!.Id);
        Assert.Equal(500, pending.Flight.PilotTargetMps);
        e.LoadScenario(e.CaptureSaveState(), true);
        var slow = At(e, 2000);
        Assert.Equal(.5, slow.Objects[0].SpeedKmS, 6);
        Assert.Equal("OTHER", slow.Flight!.TargetId);
        Assert.Equal("unreachable", slow.Flight.Reason);
        Assert.Equal(FlightStatus.Running, slow.Flight.Status);
        Assert.Null(slow.Flight.MeetingMs);
    }

    [Fact]
    public void FasterPresetRestoresSolutionAutomatically()
    {
        using var e = Contact(0, -1000, 1200, 0, 500);
        var waiting = Send(e, Catch);
        Assert.Equal("unreachable", waiting.Flight!.Reason);
        Send(e, Order("speed", new(FlightModes.SetSpeed, SpeedMps: 2200)));
        var resumed = At(e, 2000);
        Assert.Equal("catch", resumed.Flight!.Id);
        Assert.Null(resumed.Flight.Reason);
        Assert.Equal(2.2, resumed.Objects[0].SpeedKmS, 6);
        Assert.NotNull(resumed.Flight.MeetingMs);
    }

    [Theory]
    [InlineData(FlightModes.Route)]
    [InlineData(FlightModes.OrbitObject)]
    [InlineData(FlightModes.Follow)]
    [InlineData(FlightModes.KeepDistance)]
    [InlineData(FlightModes.Intercept)]
    [InlineData(FlightModes.AlignTo)]
    public void SpeedPresetKeepsTheCurrentCommandAndTarget(string mode)
    {
        using var e = Contact(1200, -1000, 300, 0, 1000);
        var request = mode switch
        {
            FlightModes.Route => new FlightRequest(mode, Points: [new(1200, -1000)], FinalMode: FlightFinal.Stop),
            FlightModes.AlignTo => new FlightRequest(mode),
            FlightModes.OrbitObject => new FlightRequest(mode, DistanceKm: 80, Clockwise: true),
            FlightModes.Intercept => new FlightRequest(mode, InterceptKind: "Match"),
            _ => new FlightRequest(mode, DistanceKm: 10)
        };
        var issued = Order("nav", request with { PilotSpeed = true }) with { TargetObjectId = mode == FlightModes.Route ? null : "OTHER" };
        var active = Send(e, issued).Flight!;
        Assert.Equal(FlightStatus.Running, active.Status);
        Send(e, Order("throttle", new(FlightModes.SetSpeed, SpeedMps: 1500)));
        var state = At(e, 1500);
        Assert.Equal(1.5, state.Objects[0].SpeedKmS, 6);
        Assert.Equal("nav", state.Flight!.Id);
        Assert.Equal(active.TargetId, state.Flight.TargetId);
        Assert.Equal(active.Request.Mode, state.Flight.Request.Mode);
        Assert.Equal(FlightStatus.Running, state.Flight.Status);
        e.LoadScenario(e.CaptureSaveStateForTests(450000, SimulationSpeed.Speed1, 1500), true);
        Assert.Equal("nav", e.CaptureSnapshot().Flight!.Id);
    }

    [Theory]
    [InlineData(SpeedDirection.Accelerate, 2)]
    [InlineData(SpeedDirection.Brake, 0)]
    public void ManualHoldPreservesWaypoint(SpeedDirection direction, double speed)
    {
        using var e = Contact(playerSpeed: 1000);
        var request = new FlightRequest(FlightModes.Route, Points: [new(2000, -500)],
            FinalMode: FlightFinal.Pass, PilotSpeed: true);
        Send(e, Order("via", request));
        var hold = new PlayerCommand("manual", 3, "PLAYER", "motor", ShipEngineCommandTypes.SpeedHold,
            SpeedDirection: direction, Active: true);
        Send(e, hold);
        var view = At(e, 1000);
        Assert.Equal(speed, view.Objects[0].SpeedKmS, 6);
        Assert.Equal(FlightStatus.Running, view.Flight!.Status);
        Assert.Equal("via", view.Flight.Id);
        Assert.Equal(2000, view.Flight.X);
        e.LoadScenario(e.CaptureSaveStateForTests(300000, SimulationSpeed.Speed1, 1000), true);
        Send(e, hold with { CommandId = "release", ClientSequence = 4, Active = false });
        Assert.Equal(speed, At(e, 2000).Objects[0].SpeedKmS, 6);
    }
}
