using DeepSpaceSaga.Contracts;
using DeepSpaceSaga.Engine.Scenario;
using static DeepSpaceSaga.Engine.Tests.Ep0055Us0001Tk0003Tests;
using static DeepSpaceSaga.Engine.Tests.Ep0055Us0005Tk0002Tests;

namespace DeepSpaceSaga.Engine.Tests;

public sealed class WaypointBrakeSaveTests
{
    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void ReloadDuringPassKeepsCurrentLeg(bool intermediate)
    {
        using var engine = CreateEngine(3917, 0, linearInertiaMps2: 40);
        var request = new FlightRequest(FlightModes.Route, PilotSpeed: true,
            Points: intermediate ? [new(-242, 176), new(0, 2000)] : [new(-242, 176)],
            FinalMode: intermediate ? FlightFinal.Stop : FlightFinal.Pass);
        Send(engine, Order("pass", request));
        var mid = At(engine, 5017);
        Assert.NotNull(mid.Flight!.BrakeArc);
        var save = engine.CaptureSaveStateForTests(mid.GameTimeMs, SimulationSpeed.Speed1, 5017);
        var whole = At(engine, 25000);
        engine.LoadScenario(ScenarioLoader.LoadFromJson(ScenarioLoader.Serialize(save), true, isSave: true), true);
        Assert.Equal(mid.Flight.BrakeArc, engine.CaptureSnapshot().Flight!.BrakeArc);
        At(engine, 11037);
        var resumed = At(engine, 25000);
        Assert.Equal(whole.Objects[0].X, resumed.Objects[0].X, 5);
        Assert.Equal(whole.Objects[0].Y, resumed.Objects[0].Y, 5);
    }

    [Fact]
    public void ReloadWhileBrakingKeepsCurveAndValidatesGeometry()
    {
        using var engine = CreateEngine(3527, 150, linearInertiaMps2: 40);
        var request = new FlightRequest(FlightModes.Route, PilotSpeed: true,
            Points: [new(2815 * Math.Sin(.5415), -2815 * Math.Cos(.5415))],
            FinalMode: FlightFinal.Near, DistanceKm: 100, RadiusSource: "Manual");
        Send(engine, Order("near", request));
        var mid = At(engine, 34017);
        Assert.NotNull(mid.Flight!.BrakeArc);
        var save = engine.CaptureSaveStateForTests(mid.GameTimeMs, SimulationSpeed.Speed1, 34017);
        var whole = At(engine, 200000);
        engine.LoadScenario(ScenarioLoader.LoadFromJson(ScenarioLoader.Serialize(save), true, isSave: true), true);
        Assert.Equal(mid.Flight.BrakeArc, engine.CaptureSnapshot().Flight!.BrakeArc);
        At(engine, 41117);
        var resumed = At(engine, 200000);
        Assert.Equal(FlightStatus.Completed, resumed.Flight!.Status);
        Assert.Equal(whole.Objects[0].X, resumed.Objects[0].X, 5);
        Assert.Equal(whole.Objects[0].Y, resumed.Objects[0].Y, 5);
        var invalid = save with
        {
            GameState = save.GameState with { Flight = mid.Flight with { BrakeArc = new(30, 50, 10) } }
        };
        Assert.Throws<ScenarioException>(() => engine.LoadScenario(invalid, true));
    }
}
