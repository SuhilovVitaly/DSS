using DeepSpaceSaga.Contracts;
using DeepSpaceSaga.Client.UI.Screens.GameSession;
using static DeepSpaceSaga.Client.UI.Screens.GameSession.GameSessionScreen;
using DeepSpaceSaga.Motion;

namespace DeepSpaceSaga.Client.Tests;

public sealed class Ep0055Us0005Tk0004Tests
{
    [Fact]
    public void ObjectPointIsFrozen()
    {
        var pose = new ObjectMotionSnapshot("target", 34.2, -42, 3, 90);
        var request = FreezePoint(new(pose.X, pose.Y));
        Assert.Equal(new FlightPoint(34.2, -42), Assert.Single(request.Points));
        Assert.Null(request.Points[0].ObjectId);
    }

    [Fact]
    public void PreviewGoAround()
    {
        var frame = ArrivalFrame(FreezePoint(new(0, -5)), new("p", 0, 0, 4, 0), new(4, 1, 20))!;
        Assert.True(ArrivalPlan.GoAround(frame));
        var path = NavigationTrajectoryProjector.StopPath(frame);
        Assert.True(path.Min(p => p.Y) < -70);
        Assert.Equal(-5, path[^1].Y, 5);
    }

    [Fact]
    public void RefusalLeavesDraft()
    {
        var request = FreezePoint(new(25, 40));
        var card = new FlightCard { Draft = request };
        card.Sent("new");
        card.Observe(new(1, 0, SimulationSpeed.Speed1, [], CommandResults: [new("new", "p", "m", "engine.flightOrder", CommandResultStatus.Rejected, 0, "disabled")]));
        Assert.Equal(request, card.Draft);
        Assert.Equal("disabled", card.Error);
    }

    [Fact]
    public void ExplicitCentreView()
    {
        var request = FreezePoint(new(20, 30));
        Assert.True(request.HasValidRoute());
        Assert.Equal(FlightFinal.Stop, request.FinalMode);
        Assert.Null(request.DistanceKm);
        Assert.Null(request.RadiusSource);
    }
}
