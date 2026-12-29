using DeepSpaceSaga.Contracts;
using DeepSpaceSaga.Client.UI.Screens.Dialogue;
using Silk.NET.Input;

namespace DeepSpaceSaga.Client.Tests;

public sealed class Dock23Tests
{
    [Fact]
    public void ReadyViewShowsOnlyAssignedGate()
    {
        var v = new DockingView(new("a", "s", "p", 4, 18, 1, 10000, 2, 0));
        var still = v.Station;
        for (int n = 1; n <= 6; n++)
        {
            v.Click(still.Center(n));
            Assert.Equal(n == 4 ? "assigned" : n is 2 or 5 ? "busy" : "closed", v.Reply);
            Assert.InRange(still.Center(n).X, -580, 580);
        }
        v.KeyDown(Key.D);
        Assert.False(v.Started);
        Assert.Equal(still, v.Station);
        v.KeyDown(Key.Space);
        Assert.True(v.Started);
        Assert.Equal(4, v.Permit.Dock);
    }
}
