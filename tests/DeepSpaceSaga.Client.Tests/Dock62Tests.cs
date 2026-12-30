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
        long at = v.Pose.AtMs;
        Assert.Null(v.Finish(at + 1449));
        var report = v.Finish(at + 1450)!;
        Assert.Equal("finish", report.Operation);
        v.Record(new(at + 2000, "f")); Assert.Equal(report.Inputs.Length, v.Inputs.Count);
        Assert.Null(v.Finish(at + 2001));
    }
}
