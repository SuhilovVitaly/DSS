using DeepSpaceSaga.Contracts;
using DeepSpaceSaga.Client.UI.Screens.GameSession;
using static DeepSpaceSaga.Client.UI.Screens.GameSession.GameSessionScreen;

namespace DeepSpaceSaga.Client.Tests;

public sealed class ContactOverlayTests
{
    private static AuthoritativeSnapshot World(string mode) => new(1, 0, SimulationSpeed.Speed4,
        [new("t", 10, 20, 3, 0)], Flight: new("nav", "p", "motor",
            new(mode, DistanceKm: 5, PilotSpeed: true), "t", LeaderHeading: 0));

    [Theory]
    [InlineData(FlightModes.OrbitObject)]
    [InlineData(FlightModes.KeepDistance)]
    public void RingsMoveWithTheDisplayedContactAndRespectVisibility(string mode)
    {
        var world = World(mode);
        var shown = world.Objects[0] with { X = 700, Y = -400 };
        var band = RangeBand(world, shown)!.Value;
        Assert.Equal(700, band.X);
        Assert.Equal(-400, band.Y);
        Assert.Equal(10, RangeBand(world, shown with { ObjectId = "other" })!.Value.X);
        Assert.Null(RangeBand(world with { Objects = [] }, shown));
    }

    [Fact]
    public void AftPointUsesTheVisibleCourseUntilTheLeaderStops()
    {
        var world = World(FlightModes.Follow);
        var shown = world.Objects[0] with { X = 700, Y = -400, Direction = 90 };
        var point = AftMarker(world, shown)!.Value;
        Assert.Equal(650, point.X!.Value, 6);
        Assert.Equal(-400, point.Y!.Value, 6);
        Assert.Equal(-350, AftMarker(world, shown with { SpeedKmS = 0 })!.Value.Y);
        Assert.Null(AftMarker(world with { Objects = [] }, shown));
    }

    [Fact]
    public void VisualCorrectionDoesNotModifyThePhysicalForecast()
    {
        var points = new List<FutureTrajectoryPoint> { new(0, 0), new(3, 8), new(100, 140) };
        var ship = new RenderMotion(new("ship", 1, -1, 2, 3));
        Assert.Same(points, AnchorLine(points, ship, .05));
        var line = AnchorLine(points, ship, 10);
        Assert.Equal(new FutureTrajectoryPoint(1, -1), line[0]);
        Assert.Equal(new FutureTrajectoryPoint(0, 0), points[0]);
        Assert.Equal(points.Skip(1), line.Skip(1));
    }
}
