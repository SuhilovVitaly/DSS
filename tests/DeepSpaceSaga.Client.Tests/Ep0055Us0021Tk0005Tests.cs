using DeepSpaceSaga.Contracts;
using DeepSpaceSaga.Client.UI.Screens.GameSession;
using static DeepSpaceSaga.Client.UI.Screens.GameSession.GameSessionScreen;
using DeepSpaceSaga.Motion;

namespace DeepSpaceSaga.Client.Tests;

public sealed class Ep0055Us0021Tk0005Tests
{
    private static AuthoritativeSnapshot World => new(1, 0, SimulationSpeed.Speed1, [new("p", 0, 0, 1, 0), new("s", 0, -10640, 0, 0)], "p", FlightFuel: new(125, 10, 0, BoundaryId: "s", BoundaryKm: 200));
    private static FlightFrame Frame => new(RoutePlan.Select(new("go", "p", "m", new(FlightModes.Route, Points: [new(0, -10640)], FinalMode: FlightFinal.Pass)), 0), World.Objects[0], null, 1, 1, 1, 45, 0, 0);
    [Fact]
    public void FirstArrivalCard()
    {
        var c = EstimateRoute(World, Frame);
        Assert.Equal("EstimateZone", c.Label);
        Assert.Equal(864, c.Quote.DistanceKm!.Value, 6);
        Assert.Equal(864000, c.Quote.MotionMs);
        Assert.Equal(72 * 3600000, c.Quote.CalendarMs);
        Assert.Equal(38.6m, decimal.Round(c.Quote.FreeAfterKg!.Value, 2));
    }

    [Fact]
    public void ReservedRouteReadOnly()
    {
        var b = new FlightFuelBasis(8, 10, 12, "v", "p", 90);
        var q = EstimateVoyage(b); Assert.Equal(8, q.FreeAfterKg);
        Assert.Equal(0, q.ReservedAfterKg); Assert.Equal(12, q.CostKg);
        Assert.Null(q.MotionMs); Assert.Equal(q, EstimateVoyage(b));
    }

    [Fact]
    public void StaleEstimateHidden()
    {
        var c = EstimateRoute(World, Frame);
        Assert.True(c.Matches(World, Frame.State.Request));
        Assert.False(c.Matches(World, Frame.State.Request with { Points = [new(0, -10641)] }));
        Assert.False(c.Matches(World with { SnapshotSequence = 5 }, Frame.State.Request));
        Assert.False(c.Matches(World, Frame.State.Request with { LimitMps = 10 }));
        Assert.False(c.Matches(World, Frame.State.Request with { FinalMode = FlightFinal.Stop }));
    }
}
