using DeepSpaceSaga.Contracts;
using static DeepSpaceSaga.Engine.Tests.Ep0055Us0001Tk0003Tests;
using static DeepSpaceSaga.Engine.Tests.Ep0055Us0005Tk0002Tests;
using static DeepSpaceSaga.Engine.Tests.Ep0055Us0006Tk0002Tests;

namespace DeepSpaceSaga.Engine.Tests;

public sealed class Ep0055Us0015Tk0002Tests
{
    private static FlightRequest Route => new(FlightModes.Route, Points: [.. Enumerable.Range(1, 16).Select(i => new FlightPoint(0, -10 * i))], FinalMode: FlightFinal.Stop);
    [Fact]
    public void InvalidRouteAtomic()
    {
        using var e = CreateEngine();
        Send(e, Go(0, -300));
        foreach (var bad in new[] { Route with { Points = [new(double.NaN, 0)] }, Route with { Points = [.. Enumerable.Repeat(new FlightPoint(1, 2), 17)] }, Route with { Points = [new(null, null, "OTHER"), new(1, 2)] } })
        {
            var snapshot = Send(e, Order(Guid.NewGuid().ToString(), bad));
            Assert.Equal("go", snapshot.Flight!.Id);
            Assert.Equal(CommandResultStatus.Rejected, Assert.Single(snapshot.CommandResults).Status);
        }
    }

    [Fact]
    public void LongStepInOrder()
    {
        using var e = CreateEngine(2000);
        Send(e, Order("r", Route));
        var end = e.CaptureSnapshotForTests(6000000, SimulationSpeed.Speed4, 20000);
        Assert.Equal(15, end.Flight!.Index);
        Assert.Equal(FlightStatus.Completed, end.Flight.Status);
        Assert.Equal(0, end.Objects[0].SpeedKmS);
        Assert.InRange(end.Objects[0].Y, -161, -159);
    }

    [Fact]
    public void PauseSaveResume()
    {
        using var e = CreateEngine(2000);
        Send(e, Order("r", Route));
        At(e, 2000);
        e.ReceiveCommand(Order("pause", new(FlightModes.Pause, ExpectedId: "r")));
        var paused = At(e, 2000).Flight!;
        Assert.Equal(FlightStatus.Paused, paused.Status);
        Assert.InRange(paused.Index, 1, 14);
        var save = e.CaptureSaveStateForTests(600000, SimulationSpeed.Speed1, 2000);
        e.LoadScenario(save, true);
        Assert.Equal(paused.Index, At(e, 2100).Flight!.Index);
        e.ReceiveCommand(Order("resume", new(FlightModes.Resume, ExpectedId: "r")));
        Assert.Equal(FlightStatus.Running, At(e, 2100).Flight!.Status);
        Assert.Equal(FlightStatus.Completed, At(e, 120000).Flight!.Status);
    }

    [Fact]
    public void CancelClears()
    {
        using var e = CreateEngine();
        Send(e, Order("r", Route));
        var cancel = Send(e, Order("cancel", new(FlightModes.Cancel, ExpectedId: "r")));
        Assert.Equal(FlightStatus.Cancelled, cancel.Flight!.Status);
        Assert.Equal(0, At(e, 5000).Objects[0].SpeedKmS);
    }

    [Fact]
    public void FinalActionEngine()
    {
        using var e = Contact(0, -300, 1000, turn: 60);
        var route = new FlightRequest(FlightModes.Route, Points: [new(0, -10), new(null, null, "OTHER")], FinalMode: FlightFinal.Follow, DistanceKm: 5);
        Send(e, Order("follow", route));
        var joined = At(e, 60000).Flight!;
        Assert.Equal(FlightModes.Follow, joined.Request.Mode);
        Assert.True(joined.ErrorKm <= .25);
        using var port = Ep0055Us0014Tk0002Tests.Port();
        var dock = Ep0055Us0014Tk0002Tests.Auto with { Flight = new(FlightModes.Route, Points: [new(null, null, "SPC-0002")], FinalMode: FlightFinal.Dock) };
        var bad = Send(port, dock);
        Assert.Equal("flight_route", Assert.Single(bad.CommandResults).ReasonCode);
        Assert.Null(bad.ActiveDialogue);
        var valid = Send(port, dock with { CommandId = "one-slot", TargetObjectId = null });
        Assert.NotNull(valid.ActiveDialogue);
        Assert.Equal("port/one-slot", valid.Flight!.DockRequestId);
    }
}
