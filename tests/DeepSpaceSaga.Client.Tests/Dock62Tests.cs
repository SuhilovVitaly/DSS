using DeepSpaceSaga.Motion;
using DeepSpaceSaga.Contracts;
using DeepSpaceSaga.Client.UI.Screens.Dialogue;
using Silk.NET.Input;

namespace DeepSpaceSaga.Client.Tests;

public sealed class Dock62Tests
{
    [Fact]
    public void SealWaitsForAuthoritativeResult()
    {
        var v = new DockingView(new("a", "s", "p", 4, 18, 1, 0, 2, 0));
        v.KeyDown(Key.Space);
        foreach (char key in "cddddwwww") v.Record(new(0, key.ToString()));
        for (int i = 0; i < 4; i++) v.Record(new(4000, "s"));
        for (int i = 0; i < 4; i++) v.Record(new(6000, "a"));
        v.Record(new(6000, "capture"));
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
