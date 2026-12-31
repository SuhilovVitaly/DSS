using DeepSpaceSaga.Motion;
using DeepSpaceSaga.Contracts;
using DeepSpaceSaga.Client.UI.Screens.Dialogue;
using Silk.NET.Input;

namespace DeepSpaceSaga.Client.Tests;

public sealed class Dock42Tests
{
    [Fact]
    public void FrozenStationCanRemainMisaligned()
    {
        var v = new DockingView(new("a", "s", "p", 4, 18, 1, 12000, -2, 0));
        v.KeyDown(Key.Space);
        v.Record(new(0, "c")); v.Update(3000);
        Assert.Equal(-12, DockMotion.RollError(v.Pose.Angle));
        Assert.Equal(0, DockMotion.RelativeSpin(v.Permit, v.Pose));
        var station = v.Station; Assert.Equal(3, station.Hit(station.Center(3)));
        v.Record(new(3000, "c")); v.Update(4000);
        Assert.Equal(10, v.Pose.Angle);
        Assert.Equal("q", DockControls.Action(Key.Q));
        Assert.Equal("e", DockControls.Action(Key.E));
    }
}
