using DeepSpaceSaga.Contracts;
using DeepSpaceSaga.Client.UI.Screens.GameSession;
using static DeepSpaceSaga.Client.UI.Screens.GameSession.GameSessionScreen;

namespace DeepSpaceSaga.Client.Tests;

public sealed class Ep0055Us0015Tk0003Tests
{
    [Fact]
    public void AddDragReorder()
    {
        var r = EditRoute(FreezePoint(new(0, 1)), 0, "add", new(2, 3))!;
        var drag = EditRoute(r, 1, "drag", new(4, 5))!;
        Assert.Equal(4, EditRoute(drag, 1, "up")!.Points[0].X);
        Assert.Equal(2, r.Points[1].X);
    }

    [Fact]
    public void RemoveClearRejectSeventeen()
    {
        var r = FreezePoint(new(1, 1));
        for (int i = 1; i <= 16; i++) r = EditRoute(r, 0, "add", new(i, i))!;
        Assert.Equal(16, r.Points.Length);
        Assert.Equal(15, EditRoute(r, 4, "remove")!.Points.Length);
        Assert.Null(EditRoute(r, 0, "clear"));
        Assert.Equal(r, EditRoute(r, 0, "drag", new(double.NaN, 0)));
    }

    [Fact]
    public void ConfirmOnce()
    {
        var card = new FlightCard { Draft = FreezePoint(new(0, 1)) };
        var sent = card.Draft;
        card.Sent("r");
        Assert.Equal("r", card.Pending);
        Assert.Null(card.Cancel("r"));
        card.Observe(new(1, 0, SimulationSpeed.Speed1, [], Flight: new("r", "s", "m", sent)));
        Assert.Null(card.Draft); Assert.Null(card.Pending);
    }

    [Fact]
    public void FinalActionView()
    {
        var r = FreezePoint(new(1, 2));
        Assert.Null(FinishRoute(r, FlightFinal.Dock, new(1, 2)));
        Assert.NotNull(FinishRoute(r, FlightFinal.Dock, new(null, null, "station")));
        Assert.Equal(5, FinishRoute(r, FlightFinal.Follow, new(null, null, "leader"), 5)!.DistanceKm);
        Assert.Equal(FlightFinal.Stop, r.FinalMode);
    }
}
