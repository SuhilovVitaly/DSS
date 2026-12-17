using DeepSpaceSaga.Contracts;
using Silk.NET.Input;

namespace DeepSpaceSaga.Client.Tests;

public sealed class Ep0055Us0002Tk0004Tests
{
    [Fact]
    public async Task ShiftAfterRoute()
    {
        await using var f = new ManualManeuverInputTests.Fixture();
        f.Down(Key.ShiftLeft); f.Up(Key.ShiftLeft);
        Assert.True(f.Player.SpeedHoldLatched);
        await f.Session.SendFlightAsync(f.Player.ObjectId, f.Screen.PlayerEngineModuleId, new(FlightModes.Route, Points: [new(0, -8000)]), out _);
        f.Emit(); f.Render();
        Assert.False(f.Player.SpeedHoldLatched);
        Assert.True(f.Player.SpeedKmS < f.Player.MaxSpeedKmS);
        f.Down(Key.ShiftLeft); f.Up(Key.ShiftLeft);
        Assert.True(f.Player.SpeedHoldLatched);
        Assert.Equal(2, f.Commands.Count(c => c.Latched == true));
    }
}
