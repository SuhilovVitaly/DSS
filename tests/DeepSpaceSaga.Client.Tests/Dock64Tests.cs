using DeepSpaceSaga.Motion;
using DeepSpaceSaga.Contracts;
using DeepSpaceSaga.Client.UI.Screens.Dialogue;
using Silk.NET.Input;

namespace DeepSpaceSaga.Client.Tests;

public sealed class Dock64Tests
{
    [Fact]
    public void AlphaJourneyWaitsForSecurity()
    {
        var p = new DockPermit("a", "s", "p", 4, 18, -1, 240123, -3, 0);
        var report = Alpha6012.Pilot(p);
        Assert.Equal("lock", DockMotion.Replay(p, report.Inputs).Status);
        var miss = new DockingView(p);
        miss.KeyDown(Key.Space); miss.Update(60000);
        Assert.Equal("impact", miss.Contact?.Status); Assert.Null(miss.Finish(70000));
    }
}
