using DeepSpaceSaga.Motion;
using DeepSpaceSaga.Contracts;
using DeepSpaceSaga.Client.UI.Screens.Dialogue;
using Silk.NET.Input;

namespace DeepSpaceSaga.Client.Tests;

public sealed class Dock72Tests
{
    [Fact]
    public void ImpactExplainsFailureAndAllowsExit()
    {
        var v = new DockingView(new("a", "s", "p", 4, 18, 1, 0, 2, 0));
        v.KeyDown(Key.Space); v.Record(new(0, "set", 7)); v.Update(40000);
        var hit = Assert.IsType<DockResult>(v.Contact);
        Assert.Equal("speed", hit.Reason);
        Assert.True(hit.Pose.AtMs + 1250 < 40000);
        Assert.Null(v.Decision(new(450, 238)));
        Assert.True(DockImpact.Flash(hit, v.PresentContact(40000)));
        Assert.True(DockImpact.Flash(hit, v.PresentContact(41249)));
        Assert.False(DockImpact.Flash(hit, v.PresentContact(41250)));
        Assert.False(DockImpact.Flash(hit with { Status = "invalid" }, 0));
        Assert.Equal("retry", v.Decision(new(450, 238))?.Operation);
        Assert.Equal("cancel", v.Decision(new(450, 300))?.Operation);
        foreach (string reason in new[] { "busy", "closed", "wrong", "offset", "drift", "spin", "roll", "gate" })
            Assert.Equal(reason == "roll" ? "angle" : reason, DockImpact.Cause(hit with { Reason = reason }));
    }
}
