using DeepSpaceSaga.Contracts;
using DeepSpaceSaga.Client.UI.Screens.GameSession;
using static DeepSpaceSaga.Client.UI.Screens.GameSession.GameSessionScreen;

namespace DeepSpaceSaga.Client.Tests;

public sealed class Ep0055Us0019Tk0004Tests
{
    [Fact]
    public void RadiusPicker()
    {
        var p = new FlightPoint(20, 30);
        foreach (double radius in new[] { 5d, 10 })
        {
            var order = NearRequest(p, 8, new("id", "point", "", 20, 30, radius));
            Assert.Equal(radius, order.DistanceKm); Assert.Equal("Objective", order.RadiusSource);
            Assert.True(order.HasValidRoute());
        }
        Assert.Equal(8, NearRequest(p, 8).DistanceKm);
        Assert.Equal(FlightFinal.Stop, FreezePoint(p).FinalMode);
    }

    [Fact]
    public void MeetingVsFast()
    {
        Assert.Equal("Match", MeetingRequest().InterceptKind);
        Assert.Null(MeetingRequest().DistanceKm);
        Assert.Equal(8, MeetingRequest(8).DistanceKm);
        Assert.NotEqual(MeetingRequest(), new FlightRequest(FlightModes.Intercept, InterceptKind: "Fast"));
    }

    [Fact]
    public void LostPreview()
    {
        var world = new AuthoritativeSnapshot(1, 0, SimulationSpeed.Speed0, [], Flight: new("a", "s", "m", MeetingRequest(), "t", Status: FlightStatus.Cancelled, Reason: "target_lost"));
        var card = new FlightCard(); card.Observe(world);
        Assert.Null(ObservedContact(world, "t"));
        Assert.Null(MeetingMarker(world)); Assert.Null(card.Cancel("a"));
    }
}
