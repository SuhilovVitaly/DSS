using DeepSpaceSaga.Contracts;
using static DeepSpaceSaga.Engine.Tests.Ep0055Us0001Tk0003Tests;
using static DeepSpaceSaga.Engine.Tests.Ep0055Us0005Tk0002Tests;
using static DeepSpaceSaga.Engine.Tests.Ep0055Us0006Tk0002Tests;

namespace DeepSpaceSaga.Engine.Tests;

public sealed class ApproachToEngineTests
{
    private static FlightRequest PassRequest => new(FlightModes.Route, Points: [new(1200, -1000)],
        FinalMode: FlightFinal.Pass, HeadingDeg: 90, PilotSpeed: true);

    [Fact]
    public async Task ClickWakesTheSnapshotLoopWithoutWaitingForTheNextSecond()
    {
        using var e = Contact(1200, -1000, 300, 90, 1000);
        await using var snapshots = e.RunAsync().GetAsyncEnumerator();
        Assert.True(await snapshots.MoveNextAsync());
        e.ReceiveCommand(Order("pass", PassRequest));
        var next = snapshots.MoveNextAsync();
        bool immediate = next.IsCompletedSuccessfully;
        Assert.True(await next);
        Assert.True(immediate);
        Assert.Equal("pass", snapshots.Current.Flight?.Id);
        Assert.NotNull(snapshots.Current.Flight!.PassRoute);
    }

    [Fact]
    public void FixedPoseSurvivesThrottleAndSaveWithoutTrackingTheMovingObject()
    {
        using var e = Contact(1200, -1000, 300, 90, 1000);
        var order = Send(e, Order("pass", PassRequest)).Flight!;
        Assert.Null(order.TargetId);
        Send(e, Order("speed", new(FlightModes.SetSpeed, SpeedMps: 1500)));
        var curve = At(e, 1500).Flight!.PassRoute;
        Assert.NotNull(curve);
        Assert.Equal(1.5, curve.SpeedKmS, 6);
        e.LoadScenario(e.CaptureSaveStateForTests(450000, SimulationSpeed.Speed1, 1500), true);
        var saved = e.CaptureSnapshot().Flight!;
        Assert.Equal("pass", saved.Id);
        Assert.Equal(curve, saved.PassRoute);
        Assert.Equal(90, saved.Request.HeadingDeg);
        Assert.Equal(new FlightPoint(1200, -1000), Assert.Single(saved.Request.Points));
        var end = At(e, 250000);
        Assert.Equal(FlightStatus.Completed, end.Flight!.Status);
        Assert.Equal(1.5, end.Objects[0].SpeedKmS, 6);
        Assert.Equal(90, end.Objects[0].Direction, 6);
        Assert.Equal(-1000, end.Objects[0].Y, 5);
        Assert.True(end.Objects[0].X > 1200);
    }

    [Fact]
    public void HeadingRequiresSinglePilotControlledPass()
    {
        foreach (var invalid in new[]
        {
            PassRequest with { HeadingDeg = -1 }, PassRequest with { HeadingDeg = 361 },
            PassRequest with { Points = [new(1, 2), new(3, 4)] },
            PassRequest with { PilotSpeed = false }, PassRequest with { FinalMode = FlightFinal.Stop }
        })
        {
            using var e = Contact(1200, -1000, 300, 90, 1000);
            Assert.Null(Send(e, Order("bad", invalid)).Flight);
        }
    }
}
