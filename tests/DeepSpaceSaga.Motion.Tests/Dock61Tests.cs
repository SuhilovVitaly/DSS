using DeepSpaceSaga.Contracts;

namespace DeepSpaceSaga.Motion.Tests;

public sealed class Dock61Tests
{
    [Fact]
    public void ReplayLimitsIncludeLastActionAndLastMillisecond()
    {
        var permit = new DockPermit("a", "s", "p", 4, 18, 1, 0, 2, 0);
        const long last = int.MaxValue;
        var inputs = System.Collections.Immutable.ImmutableArray.CreateBuilder<DockInput>();
        inputs.Add(new(0, "stop"));
        foreach (char key in "cddddwwww") inputs.Add(new(0, key.ToString()));
        for (int i = 0; i < 4; i++) inputs.Add(new(4000, "s"));
        for (int i = 0; i < 4; i++) inputs.Add(new(6000, "a"));
        while (inputs.Count < 65_535) inputs.Add(new(6000, "stop"));
        inputs.Add(new(last - 52000, "capture"));
        var full = inputs.ToImmutable();
        var hit = DockMotion.Replay(permit, full);
        Assert.Equal("lock", hit.Status);
        Assert.Equal(last, hit.Pose.AtMs);
        Assert.Equal(hit, DockMotion.Evaluate(permit, full, last));
        Assert.Equal("invalid", DockMotion.Replay(permit, full.Add(new(last, "stop"))).Status);
        foreach (long at in new[] { last - 51999, last })
        {
            var late = full.SetItem(full.Length - 1, new(at, "capture"));
            Assert.Equal("flying", DockMotion.Evaluate(permit, late, last).Status);
            Assert.Equal("invalid", DockMotion.Replay(permit, late).Status);
            Assert.Equal("invalid", DockMotion.Evaluate(permit, late, last + 1).Status);
        }
    }

    [Fact]
    public void CaptureRadiusIncludesExactIntersection()
    {
        var permit = new DockPermit("a", "s", "p", 4, 18, 1, 0, 2, 0);
        var p = new DockPose(0, .5, .32, 0, 1, 0, 5, 0, 2);
        Assert.Equal("lock", DockMotion.Crossing(permit, p, 1000)!.Status);
        Assert.Equal("lock", DockMotion.Crossing(permit, p with { X = 0, Y = -.32, Vx10 = 0, Vy10 = -1 }, 1000)!.Status);
        Assert.Equal("offset", DockMotion.Crossing(permit, p with { Range = .5001 }, 1001)!.Reason);
        Assert.Equal("offset", DockMotion.Crossing(permit, p with { Y = .0001 }, 1000)!.Reason);
    }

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
