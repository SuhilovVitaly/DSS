using DeepSpaceSaga.Contracts;
using DeepSpaceSaga.Client.UI.Screens.Dialogue;
using Silk.NET.Input;

namespace DeepSpaceSaga.Client.Tests;

public sealed class Dock32Tests
{
    [Fact]
    public void HoldingDoesNotRepeat()
    {
        var v = new DockingView(new("a", "s", "p", 4, 18, 1, 10000, 2, 0));
        v.KeyDown(Key.Space); v.KeyDown(Key.Space); Assert.Empty(v.Inputs);
        foreach (var key in new[] { Key.D, Key.W, Key.S, Key.A, Key.B, Key.F, Key.Minus, Key.Equal, Key.Left, Key.Right })
        {
            int n = v.Inputs.Count;
            for (int i = 0; i < 300; i++) v.KeyDown(key);
            Assert.Equal(n + 1, v.Inputs.Count);
            v.Up(key);
        }
        v.Click(new(305, 278)); v.Move(new(360, 278)); v.Move(new(361, 278)); v.Move(new(525, 278)); v.Release();
        Assert.Equal(new int?[] { -10, 0, 30 }, v.Inputs.TakeLast(3).Select(i => i.SpeedTenths));
        v.Reset(); v.KeyDown(Key.Space); Assert.Equal("stop", v.Inputs.Last().Key);
    }
}
