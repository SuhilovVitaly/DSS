using DeepSpaceSaga.Contracts;
using DeepSpaceSaga.Engine.Scenario;
using static DeepSpaceSaga.Engine.Tests.Ep0055Us0001Tk0003Tests;
using static DeepSpaceSaga.Engine.Tests.Ep0055Us0005Tk0002Tests;
using static DeepSpaceSaga.Engine.Tests.Ep0055Us0006Tk0002Tests;

namespace DeepSpaceSaga.Engine.Tests;

public sealed class TrackingSaveTests
{
    [Theory]
    [InlineData(FlightModes.Follow, true)]
    [InlineData(FlightModes.KeepDistance, false)]
    [InlineData(FlightModes.KeepDistance, true)]
    [InlineData(FlightModes.OrbitObject, true)]
    public void RestoreInsideSteeringIntervalPreservesPhysicalMotion(string mode, bool pilot)
    {
        using var engine = Contact(800, -500, 600, 40, 3000, thrust: 40);
        var request = new FlightRequest(mode, DistanceKm: 100, PilotSpeed: pilot,
            Clockwise: mode == FlightModes.OrbitObject ? true : null);
        Send(engine, Order("track", request) with { TargetObjectId = "OTHER" });
        var mid = At(engine, 173);
        Assert.NotNull(mid.Flight!.Slice);
        var save = engine.CaptureSaveStateForTests(mid.GameTimeMs, SimulationSpeed.Speed1, 173);
        var straight = At(engine, 23103);
        engine.LoadScenario(ScenarioLoader.LoadFromJson(ScenarioLoader.Serialize(save), true, isSave: true), true);
        Assert.Equal(mid.Flight.Slice, engine.CaptureSnapshot().Flight!.Slice);
        At(engine, 219);
        var resumed = At(engine, 23103);
        Assert.Equal(straight.Flight!.Phase, resumed.Flight!.Phase);
        Assert.Equal(straight.Objects[0].X, resumed.Objects[0].X, 6);
        Assert.Equal(straight.Objects[0].Y, resumed.Objects[0].Y, 6);
        Assert.Equal(straight.Objects[0].Direction, resumed.Objects[0].Direction, 6);
        Assert.Equal(straight.Objects[0].SpeedKmS, resumed.Objects[0].SpeedKmS, 7);
    }
}
