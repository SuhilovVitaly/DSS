using DeepSpaceSaga.Contracts;
using Silk.NET.Input;
using K = DeepSpaceSaga.Contracts.ShipEngineCommandTypes;

namespace DeepSpaceSaga.Client.Tests;

public sealed class Ep0055Us0002Tk0002Tests
{
    [Fact]
    public async Task StepDoesNotRepeat()
    {
        await using var f = new ManualManeuverInputTests.Fixture();
        f.Screen.BeginAxisPress(K.TurnLeftStep, 0);
        f.Screen.UpdateAxisPress(100);
        f.Screen.EndAxisPress();
        f.Screen.EndAxisPress();
        Assert.Equal(K.TurnLeftStep, Assert.Single(f.Commands).CommandType);
    }

    [Fact]
    public async Task ShiftAndOppositeKeys()
    {
        await using var f = new ManualManeuverInputTests.Fixture();
        f.Down(Key.ShiftLeft); f.Up(Key.ShiftLeft);
        f.Down(Key.A); f.Down(Key.D); f.Up(Key.D);
        Assert.True(f.Commands[0].Latched);
        Assert.Equal(TurnDirection.Left, f.Commands[^1].TurnDirection);
        Assert.True(f.Player.SpeedHoldLatched);
    }

    [Fact]
    public async Task BlurClearsOnlyHeldInput()
    {
        await using var f = new ManualManeuverInputTests.Fixture();
        f.Down(Key.ShiftLeft); f.Up(Key.ShiftLeft); f.Down(Key.D);
        f.Screen.OnInputReset(); f.Screen.OnInputReset();
        Assert.Equal(3, f.Commands.Count);
        Assert.Equal(K.TurnHold, f.Commands[^1].CommandType);
        Assert.False(f.Commands[^1].Active);
    }

    [Fact]
    public async Task AxesAfterFocusView()
    {
        await using var f = new ManualManeuverInputTests.Fixture();
        f.Screen.BeginAxisPress(K.TurnRightStep, 100);
        f.Screen.UpdateAxisPress(400);
        f.Screen.UpdateAxisPress(450);
        f.Screen.OnInputReset(); f.Screen.EndAxisPress();
        Assert.Equal(2, f.Commands.Count);
        Assert.True(f.Commands[0].Active);
        Assert.False(f.Commands[1].Active);
        Assert.All(f.Commands, c => Assert.Equal(K.TurnHold, c.CommandType));
    }
}
