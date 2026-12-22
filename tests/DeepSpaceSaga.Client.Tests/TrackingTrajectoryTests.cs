using DeepSpaceSaga.Client.UI.Screens.GameSession;
using DeepSpaceSaga.Contracts;
using DeepSpaceSaga.Motion;

namespace DeepSpaceSaga.Client.Tests;

public sealed class TrackingTrajectoryTests
{
    [Theory]
    [InlineData(FlightModes.Follow, 30)]
    [InlineData(FlightModes.KeepDistance, 30)]
    [InlineData(FlightModes.OrbitObject, 200)]
    public void RenderStepDoesNotMoveTheJoinPoint(string mode, double radius)
    {
        var ship = new ObjectMotionSnapshot("p", -3738220.6188383815, -41990071.66455408, 3, 0);
        var target = new ObjectMotionSnapshot("AST-0009", -3738392.9314566404, -41990368.97838866,
            2.3129539208007177, 323.13575470330824);
        var request = new FlightRequest(mode, DistanceKm: radius, Clockwise: mode == FlightModes.OrbitObject ? true : null,
            PilotSpeed: true);
        var frame = new FlightFrame(new("order", ship.ObjectId, "engine", request, target.ObjectId),
            ship, target, .04, .04, 6, 4, 13355, 0);
        var line = NavigationTrajectoryProjector.ProjectContact(frame);
        Assert.NotNull(line.JoinMs);
        var actual = FlightMotion.Step(frame with { DeltaMs = line.JoinMs.Value })!;
        Assert.Equal(line.Final.Phase, actual.State.Phase);
        Assert.InRange(ArrivalPlan.Range(actual.Ship, line.Points[^1].X, line.Points[^1].Y), 0, .0001);
    }
}
