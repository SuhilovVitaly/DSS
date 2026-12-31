using DeepSpaceSaga.Contracts;

namespace DeepSpaceSaga.Motion.Tests;

public sealed class Dock31Tests
{
    [Fact]
    public void OppositePulseReducesDrift()
    {
        var permit = new DockPermit("a", "s", "p", 1, 6, 1, 0, 1, 0);
        var p = DockMotion.Start(permit);
        void Pulse(string key) => p = DockMotion.Apply(permit, p, new(p.AtMs, key));
        foreach (char c in "dddaws") Pulse(c.ToString());
        Assert.Equal(2, p.Vx10);
        Assert.Equal(0, p.Vy10);
        var moved = DockMotion.Advance(permit, p, 2000);
        Assert.Equal(-2, moved.X);
        Assert.Equal(moved, DockMotion.Advance(permit, DockMotion.Advance(permit, p, 731), 2000));
        Pulse("capture"); Pulse("b"); Assert.Equal(4, p.V10); Pulse("f"); Assert.Equal(5, p.V10);
        Pulse("stop"); Pulse("b"); Assert.True(DockMotion.Advance(permit, p, 1).Range > 26);
        for (int i = 0; i < 80; i++) { Pulse("w"); Pulse("a"); Pulse("f"); }
        Assert.Equal((-25, -25, 30), (p.Vx10, p.Vy10, p.V10));
        Assert.Throws<ArgumentOutOfRangeException>(() => DockMotion.Advance(permit, moved, 1));
        Assert.Throws<ArgumentException>(() => Pulse("bad"));
    }
}
