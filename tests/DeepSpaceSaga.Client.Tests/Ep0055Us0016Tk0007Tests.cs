using DeepSpaceSaga.Contracts;
using DeepSpaceSaga.Client.UI.Screens.GameSession;
using static DeepSpaceSaga.Client.UI.Screens.GameSession.GameSessionScreen;
using SkiaSharp;

namespace DeepSpaceSaga.Client.Tests;

public sealed class Ep0055Us0016Tk0007Tests
{
    [Fact]
    public void KnownTargetsOnly()
    {
        var world = new AuthoritativeSnapshot(1, 0, SimulationSpeed.Speed1,
[new("p", 0, 0, 1, 0), new("fog", 5, 6, 0, 0, RenderObjectType: SpaceObjectType.UnknownSpaceObject), new("t", 3, 5, 0, 0), new("wreck", 1, 5, 0, 0, IsDestroyed: true)], "p");
        foreach (string id in new[] { "p", "fog", "wreck", "missing" }) Assert.Null(ObservedContact(world, id));
        Assert.Equal("t", ObservedContact(world, "t")!.ObjectId);
    }

    [Fact]
    public void OfferLeavesRouteAccessible()
    {
        var request = new FlightRequest(FlightModes.Follow, DistanceKm: 4);
        Assert.Equal(FlightModes.KeepDistance, Fallback("no_heading", request)!.Mode);
        foreach (bool controls in new[] { false, true })
        {
            var bounds = CardBounds(1280, 650, 400, controls);
            var route = SKRect.Create(bounds.Left, bounds.Top - 70, 199, 32);
            var limit = SKRect.Create(bounds.Left, bounds.Top - 36, 400, 34);
            var back = SKRect.Create(bounds.Left, bounds.Top - 72, 400, 34);
            foreach (var other in new[] { route, back })
            {
                var offer = EscortBounds(bounds, limit, other);
                Assert.True(offer.Top > 0);
                Assert.True(offer.Bottom < other.Top);
                Assert.True(offer.Bottom < limit.Top);
            }
        }
    }
}
