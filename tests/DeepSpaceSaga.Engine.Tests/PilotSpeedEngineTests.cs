using DeepSpaceSaga.Contracts;
using static DeepSpaceSaga.Engine.Tests.Ep0055Us0001Tk0003Tests;
using static DeepSpaceSaga.Engine.Tests.Ep0055Us0005Tk0002Tests;
using static DeepSpaceSaga.Engine.Tests.Ep0055Us0006Tk0002Tests;

namespace DeepSpaceSaga.Engine.Tests;

public sealed class PilotSpeedEngineTests
{
    private static PlayerCommand Catch => Order("catch", new(FlightModes.Intercept,
        InterceptKind: FlightRequest.CoastIntercept, PilotSpeed: true)) with { TargetObjectId = "OTHER" };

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
