using DeepSpaceSaga.Contracts;
using static DeepSpaceSaga.Engine.Tests.Ep0055Us0001Tk0003Tests;
using static DeepSpaceSaga.Engine.Tests.Ep0055Us0005Tk0002Tests;
using static DeepSpaceSaga.Engine.Tests.Ep0055Us0006Tk0002Tests;
using DeepSpaceSaga.Motion;

namespace DeepSpaceSaga.Engine.Tests;

public sealed class Ep0055Us0023Tk0002Tests
{
    [Fact]
    public void ProfileChange()
    {
        using var e = CreateEngine();
        var go = Go(0, -5000);
        Assert.Equal(2, Send(e, go with { Flight = go.Flight! with { LimitPercent = 50 } }).Flight!.SpeedLimitKmS);
        var save = e.CaptureSaveState();
        using var copy = CreateEngine();
        copy.LoadScenario(save, true);
        Assert.Equal(At(e, 5000).Objects[0].Y, At(copy, 5000).Objects[0].Y, 7);
        Assert.Equal(.5, CruiseLimit.Resolve(save.GameState.Flight!.Request, 1));
        Assert.Equal(1, CruiseLimit.Resolve(go.Flight! with { LimitMps = 3000 }, 1));
    }

    [Fact]
    public void StaleEdit()
    {
        using var e = CreateEngine();
        var before = Send(e, Go(0, -1000)).Flight!;
        var after = Send(e, Order("edit", new(FlightModes.EditLimit, ExpectedId: "old", LimitPercent: 20)));
        Assert.Equal(before, after.Flight);
        Assert.Equal("stale_flight", Assert.Single(after.CommandResults).ReasonCode);
    }

    [Fact]
    public void PreservedIntent()
    {
        using var e = CreateEngine(800, linearInertiaMps2: 100);
        var before = Send(e, Go(0, -2000)).Flight!;
        var edit = Order("lower", new(FlightModes.EditLimit, ExpectedId: "go", LimitMps: 500));
        var changed = Send(e, edit);
        Assert.Equal(.8, changed.Objects[0].SpeedKmS, 8);
        Assert.Equal("Brake", changed.Flight!.Phase);
        Assert.Equal(before.Id, changed.Flight!.Id);
        Assert.Equal(before.Y, changed.Flight.Y);
        Assert.Equal(before.HorizonMs, changed.Flight.HorizonMs);
        Assert.Equal(changed.Flight, Send(e, edit).Flight);
        Assert.Equal(.7, At(e, 1000).Objects[0].SpeedKmS, 7);
        Assert.Equal(.5, At(e, 5000).Objects[0].SpeedKmS, 7);
    }
}
