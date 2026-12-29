using DeepSpaceSaga.Motion;
using DeepSpaceSaga.Contracts;
using DeepSpaceSaga.Client.UI.Screens.Dialogue;
using Silk.NET.Input;

namespace DeepSpaceSaga.Client.Tests;

public sealed class Dock33Tests
{
    [Fact]
    public void AxisReadoutsMatchPilotMotion()
    {
        var v = new DockingView(new("a", "s", "p", 4, 18, 1, 10000, 2, 0));
        v.KeyDown(Key.Space);
        v.Record(new(0, "d")); v.Record(new(0, "w"));
        var target = v.Station;
        for (int i = 1; i <= 30; i++) v.Update(i * 1000 / 30);
        var p = v.Pose;
        for (int i = 1; i <= 120; i++) v.Update(i * 1000 / 120);
        Assert.Equal(p, v.Pose);
        Assert.True(target.X > v.Station.X && target.Y < v.Station.Y);
        Assert.Equal("→", DockInstruments.Arrow(p.Vx10, true));
        Assert.Equal("↑", DockInstruments.Arrow(p.Vy10, false));
        v.Record(new(1000, "a")); v.Record(new(1000, "s"));
        Assert.Equal("•", DockInstruments.Arrow(v.Pose.Vx10, true));
    }
}
