using DeepSpaceSaga.Motion;
using DeepSpaceSaga.Contracts;
using DeepSpaceSaga.Client.UI.Screens.Dialogue;
using Silk.NET.Input;

namespace DeepSpaceSaga.Client.Tests;

public sealed class Dock62Tests
{
    [Theory]
    [InlineData(36399, true)]
    [InlineData(36400, false)]
    [InlineData(36408, false)]
    public void CancelUsesClickTime(long now, bool canCancel)
    {
        var view = Approach();
        view.Update(36392);
        Assert.Null(view.Contact);
        var action = view.Decision(new(450, 122), now: now);
        Assert.Equal(canCancel ? "cancel" : null, action?.Operation);
        Assert.Equal(canCancel ? null : "lock", view.Contact?.Status);
    }

    [Fact]
    public void FlightButtonCannotRetryAnUnseenImpact()
    {
        var view = new DockingView(new("a", "s", "p", 4, 18, 1, 0, 2, 0));
        view.KeyDown(Key.Space);
        view.Update(14444);
        Assert.Null(view.Decision(new(450, 238), now: 14445));
        Assert.Equal("impact", view.Contact?.Status);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void FullJournalAllowsCoastingButNotAnotherPulse(bool extra)
    {
        var view = Approach();
        while (view.Inputs.Count < 65_536) view.Record(new(6000, "capture"));
        view.Update(6001);
        Assert.Null(view.Contact);
        if (extra) view.Record(new(6002, "stop"));
        view.Update(36400);
        Assert.Equal(65_536, view.Inputs.Count);
        if (extra) Assert.Equal("invalid", view.Contact?.Status);
        else Assert.Equal(DockMotion.Replay(view.Permit, [.. view.Inputs]), view.Contact);
    }

    [Theory]
    [InlineData(0, "lock")]
    [InlineData(1, "invalid")]
    public void DelayedFrameRespectsPhysicalDeadline(int delay, string status)
    {
        var view = Approach();
        view.Record(new(6000, "stop"));
        view.Record(new(int.MaxValue - 30400L + delay, "capture"));
        view.Update(int.MaxValue + 10L);
        Assert.Equal(status, view.Contact?.Status);
        Assert.Equal(status, DockMotion.Replay(view.Permit, [.. view.Inputs]).Status);
    }

    private static DockingView Approach()
    {
        var v = new DockingView(new("a", "s", "p", 4, 18, 1, 0, 2, 0));
        v.KeyDown(Key.Space);
        foreach (char key in "cddddwwww") v.Record(new(0, key.ToString()));
        for (int i = 0; i < 4; i++) v.Record(new(4000, "s"));
        for (int i = 0; i < 4; i++) v.Record(new(6000, "a"));
        v.Record(new(6000, "capture"));
        return v;
    }

    [Fact]
    public void SealWaitsForAuthoritativeResult()
    {
        var v = Approach();
        v.Update(40000);
        Assert.Equal("lock", v.Contact?.Status);
        Assert.Equal(36400, v.Pose.AtMs);
        const long at = 40000;
        Assert.Null(v.Finish(at));
        Assert.Equal(0, v.PresentContact(at));
        for (int count = 1; count <= 3; count++)
        {
            v.PresentContact(at + count * 370);
            Assert.Equal(count, v.LocksShown);
        }
        Assert.Null(v.Finish(at + 1449));
        var report = v.Finish(at + 1450)!;
        Assert.Equal("finish", report.Operation);
        v.Record(new(at + 2000, "f")); Assert.Equal(report.Inputs.Length, v.Inputs.Count);
        Assert.Null(v.Finish(at + 2001));
    }

    [Fact]
    public void SkippedFramesCannotSkipLocks()
    {
        var view = Approach();
        view.Update(40000);
        view.PresentContact(40000);
        view.PresentContact(46000);
        Assert.Equal(1, view.LocksShown);
        Assert.Null(view.Finish(46000));
        view.PresentContact(46016);
        Assert.Equal(2, view.LocksShown);
        Assert.Null(view.Finish(46016));
        view.PresentContact(46032);
        Assert.Equal(3, view.LocksShown);
        Assert.NotNull(view.Finish(46032));
    }
}
