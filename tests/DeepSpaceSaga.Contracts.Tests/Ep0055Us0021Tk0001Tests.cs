using System.Text.Json;

namespace DeepSpaceSaga.Contracts.Tests;

public sealed class Ep0055Us0021Tk0001Tests
{
    [Fact]
    public void FuelBasisRoundTrip()
    {
        var basis = new FlightFuelBasis(38.6m, 10, 0, BoundaryId: "port", BoundaryKm: 5);
        Assert.Equal(basis, JsonSerializer.Deserialize<FlightFuelBasis>(JsonSerializer.Serialize(basis)));
    }

    [Fact]
    public void ReservedSeparate()
    {
        var s = new AuthoritativeSnapshot(42, 0, SimulationSpeed.Speed1, [], FlightFuel: new(10, 5, 8, "trip", "port", 40));
        Assert.Equal(10m, s.FlightFuel!.FreeKg);
        Assert.Equal(8m, s.FlightFuel.ReservedKg);
        Assert.Equal("trip", s.FlightFuel.VoyageId);
    }

    [Fact]
    public void UnknownIsNull()
    {
        Assert.Null(new AuthoritativeSnapshot(1, 0, SimulationSpeed.Speed1, []).FlightFuel);
        Assert.Null(new FlightEstimate(Reason: "unknown").CostKg);
        Assert.Null(new FlightFuelBasis().ReservedKg);
        Assert.Equal(0m, new FlightFuelBasis(0).FreeKg);
    }
}
