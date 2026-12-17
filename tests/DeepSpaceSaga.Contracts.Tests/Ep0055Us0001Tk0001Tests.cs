using System.Text.Json;

namespace DeepSpaceSaga.Contracts.Tests;

public sealed class Ep0055Us0001Tk0001Tests
{
    [Fact]
    public void RequestRoundTrip()
    {
        var flight = new FlightRequest("Route", Points: [new(12, -4), new(null, null, "port")],
            FinalMode: "Dock", LimitPercent: 75, SlowOnArrival: true);
        var command = new PlayerCommand("id", 1, "pilot", "engine", ShipEngineCommandTypes.FlightOrder, Flight: flight);
        string json = JsonSerializer.Serialize(command);
        var restored = JsonSerializer.Deserialize<PlayerCommand>(json)!.Flight!;
        Assert.True(restored.HasValidRoute());
        Assert.Equal(flight.Points.ToArray(), restored.Points.ToArray());
        Assert.Equal(75, restored.LimitPercent);
        Assert.True(restored.SlowOnArrival);
        Assert.Throws<ArgumentException>(() => JsonSerializer.Serialize(flight with { SpeedMps = double.NaN }));
    }

    [Fact]
    public void MissingFieldsKeepLegacyShape()
    {
        var json = JsonSerializer.Serialize(new PlayerCommand("old", 5, "p", "m", "engine.brake"));
        Assert.DoesNotContain("Flight", json);
        Assert.Null(JsonSerializer.Deserialize<PlayerCommand>(json)!.Flight);
        Assert.Null(JsonSerializer.Deserialize<AuthoritativeSnapshot>("{}")!.Flight);
        var stop = new FlightRequest("SetSpeed", 0);
        Assert.Empty(JsonSerializer.Deserialize<FlightRequest>(JsonSerializer.Serialize(stop))!.Points);
    }

    [Fact]
    public void StateSeparatesRefusal()
    {
        var active = new FlightState("a", "p", "m", new("Intercept"), "target");
        var frame = new AuthoritativeSnapshot(1, 0, SimulationSpeed.Speed0, [],
            CommandResults: [new("b", "p", "m", "engine.flightOrder", CommandResultStatus.Rejected, 0)], Flight: active);
        var restored = JsonSerializer.Deserialize<AuthoritativeSnapshot>(JsonSerializer.Serialize(frame))!;
        Assert.Equal("a", restored.Flight!.Id);
        Assert.Equal("target", restored.Flight.TargetId);
        Assert.Equal("b", Assert.Single(restored.CommandResults).CommandId);
    }

    [Fact]
    public void SingleIntentContract()
    {
        var point = new FlightPoint(0, 0);
        var port = new FlightPoint(null, null, "port");
        var route = new FlightRequest("Route", Points: [point, port], FinalMode: "Dock");
        Assert.True(route.HasValidRoute());
        Assert.False((route with { Points = [port, point] }).HasValidRoute());
        Assert.False((route with { Points = [new(0, 0, "port")] }).HasValidRoute());
        Assert.False((route with { Points = [] }).HasValidRoute());
        Assert.False((route with { FinalMode = "PassThrough" }).HasValidRoute());
    }
}
