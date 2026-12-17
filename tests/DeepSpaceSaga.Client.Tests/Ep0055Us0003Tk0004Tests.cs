using DeepSpaceSaga.Contracts;
using Silk.NET.Input;
using static DeepSpaceSaga.Client.UI.Screens.GameSession.GameSessionScreen;

namespace DeepSpaceSaga.Client.Tests;

public sealed class Ep0055Us0003Tk0004Tests
{
    [Fact]
    public void SpeedInputBounds()
    {
        Assert.Null(SpeedValue("-1", 1));
        Assert.Null(SpeedValue("1001", 1));
        Assert.Null(SpeedValue("NaN", 1));
        Assert.Equal(600, SpeedValue("600", 1)!.SpeedMps);
    }

    [Fact]
    public void StopSendsZero()
    {
        Assert.Equal(SpeedValue("0", 4), SpeedPreset(0, 4));
        Assert.Equal(FlightModes.SetSpeed, SpeedPreset(0, 4).Mode);
    }

    [Fact]
    public async Task BrakeStillAvailable()
    {
        await using var f = new ManualManeuverInputTests.Fixture();
        Assert.True(f.Screen.SpeedStripRect.IsEmpty);
        f.Screen.EditSpeed();
        f.Render();
        Assert.False(f.Screen.SpeedStripRect.IsEmpty);
        f.Down(Key.Number6); f.Down(Key.Number0); f.Up(Key.Number0); f.Down(Key.Number0);
        f.Down(Key.A); f.Up(Key.A);
        Assert.Empty(f.Commands);
        f.Down(Key.Enter);
        Assert.Equal(600, Assert.Single(f.Commands).Flight!.SpeedMps);
        f.Render();
        Assert.True(f.Screen.SpeedStripRect.IsEmpty);
        f.Down(Key.S);
        Assert.Equal(SpeedDirection.Brake, f.Commands[^1].SpeedDirection);
    }

    [Fact]
    public void StopMaxParityView()
    {
        foreach (double max in new[] { 1.4, 4 }) for (int i = 0; i <= 4; i++)
            Assert.Equal(SpeedValue(((int)(250 * i * max)).ToString(), max), SpeedPreset(i, max));
    }
}
