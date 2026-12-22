using DeepSpaceSaga.Contracts;
using DeepSpaceSaga.Motion;
using static DeepSpaceSaga.Engine.Tests.OrbitalSynchronizationTests;

namespace DeepSpaceSaga.Engine.Tests;

public sealed class SolarCycleTests
{
    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void PartialContactSampleSurvivesSaveAndLoad(bool route)
    {
        static SimulationEngine Create() => Ep0055Us0006Tk0002Tests.Contact(850, -4200, 1000, 22, 1800, 4, 40);
        using var engine = Create();
        var request = route
            ? new FlightRequest(FlightModes.Route, Points: [new(null, null, "OTHER")], FinalMode: FlightFinal.Near,
                DistanceKm: 70, RadiusSource: "Manual", PilotSpeed: true)
            : new FlightRequest(FlightModes.Intercept, InterceptKind: "Match");
        engine.ReceiveCommand(Ep0055Us0001Tk0003Tests.Order("go", request) with { TargetObjectId = route ? null : "OTHER" });
        At(engine, 0);
        long t = route ? 452137 : 137;
        var first = At(engine, t);
        Assert.NotNull(first.Flight?.Slice);
        var save = engine.CaptureSaveStateForTests(t * 300, SimulationSpeed.Speed0, t);
        using var restored = Create();
        restored.LoadScenario(save, isSave: true);
        var actual = At(restored, t + 386).Objects.Single(o => o.ObjectId == "PLAYER");
        var expected = At(engine, t + 386).Objects.Single(o => o.ObjectId == "PLAYER");
        Assert.Equal(expected.X, actual.X, 7);
        Assert.Equal(expected.Y, actual.Y, 7);
    }

    [Theory]
    [InlineData(ShipEngineCommandTypes.Accelerate)]
    [InlineData(ShipEngineCommandTypes.Brake)]
    [InlineData(ShipEngineCommandTypes.TurnLeftStep)]
    [InlineData(ShipEngineCommandTypes.TurnRightStep)]
    [InlineData(ShipEngineCommandTypes.SpeedSynchronization)]
    public void CalendarHoursDoNotExecutePendingCommandsEarly(string command)
    {
        using var engine = Ep0055Us0014Tk0002Tests.Port(6000);
        var save = engine.CaptureSaveState();
        engine.LoadScenario(save with
        {
            GameState = save.GameState with
            {
                SpaceObjects = save.GameState.SpaceObjects.Select(o =>
                    o.ObjectId == Ship ? o with { SpeedMps = 1800 } : o).ToArray()
            }
        }, true);
        engine.ReceiveCommand(new("once", 1, Ship, EngineId, command,
            TargetObjectId: command == ShipEngineCommandTypes.SpeedSynchronization ? Station : null));
        var first = Player(At(engine, 0));
        Assert.True(first.EngineManeuver?.CompletesOnMotionUpdate);
        var expected = new LinearMotionPredictor().Predict(first, 25000);
        var snapshot = At(engine, 25000);
        var applied = Player(snapshot);
        Assert.Equal(expected.X, applied.X, 7);
        Assert.Equal(expected.Y, applied.Y, 7);
        Assert.Contains(snapshot.CommandResults, r => r.CommandId == "once" && r.Status == CommandResultStatus.Executed);
        Assert.True(first.SpeedKmS != applied.SpeedKmS || first.Direction != applied.Direction);
    }
}
