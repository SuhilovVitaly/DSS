using DeepSpaceSaga.Contracts;

namespace DeepSpaceSaga.Motion.Tests;

public sealed class Dock61Tests
{
    [Fact]
    public void FirstIntersectionDecidesOutcome()
    {
        var permit = new DockPermit("a", "s", "p", 4, 18, 1, 0, 2, 0);
        var p = new DockPose(0, 0, .42, 0, 0, 2, 6, 126, 2);
        string? Reason(DockPose pose) => DockMotion.Contact(permit, pose).Reason;
        Assert.Null(Reason(p));
        Assert.Equal("speed", Reason(p with { V10 = 7 }));
        Assert.Equal("offset", Reason(p with { X = .31, Y = .31 }));
        Assert.Equal("drift", Reason(p with { Vx10 = 2 }));
        Assert.Equal("spin", Reason(p with { Spin = 1 }));
        Assert.Equal("roll", Reason(p with { Angle = 126.001 }));
        Assert.Equal("busy", Reason(p with { X = 5.8, Angle = 0 }));
        Assert.Equal("closed", Reason(p with { X = -5.8, Angle = 0 }));
        var hit = DockMotion.Replay(permit, []);
        Assert.Equal("impact", hit.Status);
        Assert.Equal(hit, DockMotion.Evaluate(permit, [new(14445, "stop")], 20000));
        Assert.Equal("flying", DockMotion.Replay(permit, [new(14444, "stop")]).Status);
        Assert.Equal("invalid", DockMotion.Replay(permit, [new(1, "c"), new(0, "a")]).Status);
        Assert.Equal("invalid", DockMotion.Replay(permit, [new(long.MaxValue, "a")]).Status);
        Assert.Equal("invalid", DockMotion.Replay(permit, [new(0, "set", 31)]).Status);
    }
}
