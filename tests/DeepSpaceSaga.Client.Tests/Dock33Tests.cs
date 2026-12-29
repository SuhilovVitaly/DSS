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
        var control = DockInstruments.Project(v.Permit, DockMotion.Advance(v.Permit, DockMotion.Start(v.Permit), 1000));
        Assert.True(control.Scale > target.Scale);
        Assert.True(control.X > v.Station.X && control.Y < v.Station.Y);
        Assert.Equal(.1f * control.Scale, control.X - v.Station.X, 4);
        Assert.Equal(.1f * control.Scale, v.Station.Y - control.Y, 4);
        Assert.Equal("→", DockInstruments.Arrow(p.Vx10, true));
        Assert.Equal("↑", DockInstruments.Arrow(p.Vy10, false));
        v.Record(new(1000, "a")); v.Record(new(1000, "s"));
        Assert.Equal("•", DockInstruments.Arrow(v.Pose.Vx10, true));
    }
}
