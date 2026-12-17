using DeepSpaceSaga.Contracts;
using static DeepSpaceSaga.Engine.Tests.Ep0055Us0001Tk0003Tests;
using static DeepSpaceSaga.Engine.Tests.Ep0055Us0005Tk0002Tests;
using static DeepSpaceSaga.Engine.Tests.Ep0055Us0006Tk0002Tests;

namespace DeepSpaceSaga.Engine.Tests;

public sealed class Ep0055Us0011Tk0002Tests
{
    internal static PlayerCommand Escort(string mode = FlightModes.KeepDistance, string id = "escort") =>
 Order(id, new(mode, DistanceKm: 5)) with { TargetObjectId = "OTHER" };
    [Fact]
    public void HoldForSixtySeconds()
    {
        foreach (int y in new[] { -20, -80 })
        {
            using var e = Contact(0, y, turn: 45);
            Send(e, Escort());
            for (int i = 20; i <= 80; i++)
            {
                var result = At(e, i * 1000);
                Assert.Equal(FlightStatus.Running, result.Flight!.Status);
                Assert.InRange(Math.Abs(result.Flight.ErrorKm!.Value), 0, .25);
                Assert.Equal(0, result.Objects[0].SpeedKmS);
            }
        }
    }

    [Fact]
    public void MovingCenter()
    {
        using var e = Contact(0, -80, 1000);
        Send(e, Escort());
        var later = At(e, 30000);
        Assert.InRange(Math.Abs(later.Flight!.ErrorKm!.Value), 0, .25);
        Assert.Equal(1, later.Objects[0].SpeedKmS, 7);
        using var fast = Contact(0, -80, 5000);
        var stopped = Send(fast, Escort()).Flight!;
        Assert.Equal("target_fast", stopped.Reason);
        Assert.Equal(3, stopped.ErrorKm);
    }

    [Fact]
    public void CancelOrLoseTarget()
    {
        using var e = Contact();
        Send(e, Escort());
        var save = e.CaptureSaveState();
        Assert.Equal(FlightStatus.Cancelled, Send(e, Order("cancel", new(FlightModes.Cancel, ExpectedId: "escort"))).Flight!.Status);
        Assert.Equal(0, At(e, 30000).Objects[0].SpeedKmS);
        e.LoadScenario(save with { GameState = save.GameState with { SpaceObjects = save.GameState.SpaceObjects.Take(1).ToArray() } }, true);
        var lost = At(e, 1000).Flight!;
        Assert.Equal("target_lost", lost.Reason);
        Assert.Equal(FlightAxes.None, lost.Axes);
    }

    [Fact]
    public void FreePositionEngine()
    {
        using var e = Contact(52, 0);
        var start = Send(e, Escort());
        Assert.False(start.Flight!.Correcting);
        var s = e.CaptureSaveState();
        e.LoadScenario(s with { GameState = s.GameState with { Flight = start.Flight with { Correcting = true } } }, true);
        var resumed = At(e, 100);
        Assert.True(resumed.Flight!.Correcting);
        Assert.Equal("OTHER", resumed.Flight.TargetId);
        Assert.Equal(FlightStatus.Running, resumed.Flight.Status);
    }
}
