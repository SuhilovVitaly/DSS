using DeepSpaceSaga.Client.UI.Screens.GameSession;
using DeepSpaceSaga.Contracts;
using DeepSpaceSaga.Motion;
using SkiaSharp;

namespace DeepSpaceSaga.Client.Tests;

public sealed class ApproachToViewTests
{
    private static void Click(GameSessionScreen screen, float x, float y)
    {
        screen.OnMouseDown(x, y);
        screen.OnMouseUp(x, y);
    }

    [Fact]
    public async Task PreviewFollowsTheSelectedContactUntilStartThenFliesTheFixedPose()
    {
        await using var f = new ManualManeuverInputTests.Fixture();
        var world = f.Screen.FrameEvidenceSnapshot!;
        var other = Assert.Single(world.Objects, o => o.ObjectId != world.PlayerShipObjectId);
        var ship = f.Player;
        var buffer = f.Session.Buffer;
        var selected = world with
        {
            SelectedObjectId = other.ObjectId,
            Objects = [ship, other with { X = 10100, Y = 9550, Direction = 0 }]
        };
        buffer.Update(selected);
        var screen = new GameSessionScreen(buffer, new LinearMotionPredictor(), f.Session);
        using var surface = SKSurface.Create(new SKImageInfo(1920, 1200));
        void Render() => screen.Render(surface.Canvas, 1920, 1200);
        Render();
        var button = screen.ApproachToButton;
        Assert.False(button.IsEmpty);
        Assert.True(button.Top > screen.SyncSpeedButton.Bottom);
        Click(screen, button.MidX, button.MidY);
        Render();
        Assert.Empty(f.Commands);
        var first = screen.DisplayedPlayerTrajectoryEnd!.Value;
        Assert.Equal(10100, first.X, 5);
        Assert.Equal(9490, first.Y, 5);
        buffer.Update(selected with
        {
            SnapshotSequence = world.SnapshotSequence + 1,
            Objects = [ship, other with { X = 10200, Y = 9600, Direction = 90, SpeedKmS = 1.5 }]
        });
        Render();
        Assert.Empty(f.Commands);
        var exit = screen.DisplayedPlayerTrajectoryEnd!.Value;
        Assert.Equal(10260, exit.X, 5);
        Assert.Equal(9600, exit.Y, 5);
        Click(screen, 860, 128);
        var command = Assert.Single(f.Commands);
        Assert.Null(command.TargetObjectId);
        Assert.True(PilotNavigation.IsApproachTo(command.Flight!));
        Assert.Equal(new FlightPoint(10200, 9600), Assert.Single(command.Flight!.Points));
        Assert.Equal(90, command.Flight.HeadingDeg);
        f.Emit();
        f.Emit(60000);
        Assert.Equal(FlightStatus.Completed, screen.FrameEvidenceSnapshot!.Flight!.Status);
        Assert.Equal(3, f.Player.SpeedKmS, 6);
        Assert.Equal(90, f.Player.Direction, 6);
        Assert.Equal(9600, f.Player.Y, 5);
        Assert.True(f.Player.X > 10200);
    }

    [Theory]
    [InlineData("cancel")]
    [InlineData("lost")]
    [InlineData("none")]
    [InlineData("stopped")]
    public async Task DoesNotSendAnUnconfirmedOrUnavailablePass(string reason)
    {
        await using var f = new ManualManeuverInputTests.Fixture();
        var world = f.Screen.FrameEvidenceSnapshot!;
        var target = Assert.Single(world.Objects, o => o.ObjectId != world.PlayerShipObjectId);
        var ship = f.Player;
        var buffer = f.Session.Buffer;
        buffer.Update(world with
        {
            SelectedObjectId = reason == "none" ? null : target.ObjectId,
            Objects = [reason == "stopped" ? ship with { SpeedKmS = 0 } : ship, target]
        });
        var screen = new GameSessionScreen(buffer, new LinearMotionPredictor(), f.Session);
        using var surface = SKSurface.Create(new SKImageInfo(1920, 1200));
        screen.Render(surface.Canvas, 1920, 1200);
        Click(screen, screen.ApproachToButton.MidX, screen.ApproachToButton.MidY);
        screen.Render(surface.Canvas, 1920, 1200);
        if (reason == "lost") buffer.Update(world with { SnapshotSequence = world.SnapshotSequence + 1, Objects = [ship] });
        Click(screen, reason == "cancel" ? 1060 : 860, 128);
        Assert.Empty(f.Commands);
    }

    [Fact]
    public void SmoothPredictionMarksTheCrossingAndUsesCurrentSpeedForTheExit()
    {
        var request = new FlightRequest(FlightModes.Route, Points: [new(-275, 258)], FinalMode: FlightFinal.Pass,
            PilotSpeed: true, HeadingDeg: 270);
        var order = RoutePlan.Select(new("pass", "p", "m", request, PilotTargetMps: 6000), 0);
        var frame = new FlightFrame(order, new("p", 0, 0, .7, 7), null, .04, .04, 6, 4, 0, 0);
        var line = NavigationTrajectoryProjector.ProjectRoute(frame);
        Assert.True(GameSessionScreen.CanStartProposal(line));
        Assert.True(line.Points.Count > 30);
        Assert.Equal(-275, line.Points[^2].X, 5);
        Assert.Equal(258, line.Points[^2].Y, 5);
        Assert.Equal(-289, line.Points[^1].X, 5);
        Assert.Equal(258, line.Points[^1].Y, 5);
        var faster = NavigationTrajectoryProjector.ProjectRoute(frame with { Ship = frame.Ship with { SpeedKmS = 2 } });
        Assert.Equal(-315, faster.Points[^1].X, 5);
        Assert.NotEqual(line.Leg, faster.Leg);
    }
}
