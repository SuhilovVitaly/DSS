using DeepSpaceSaga.Motion;
using DeepSpaceSaga.Contracts;
using DeepSpaceSaga.Client.UI.Screens.Dialogue;
using Silk.NET.Input;

namespace DeepSpaceSaga.Client.Tests;

public sealed class Dock52Tests
{
    [Fact]
    public void StopTakesPriorityOverBraking()
    {
        var permit = new DockPermit("a", "s", "p", 4, 18, 1, 10000, 2, 0);
        var p = DockMotion.Start(permit) with { Range = 1.5, V10 = 10 };
        DockGuidance Read() => DockGuidance.Read(permit, p);
        Assert.Equal("danger", Read().Alert);
        p = p with { Range = 2.5 }; Assert.Equal("brake", Read().Alert); Assert.Equal(4, Read().Steps);
        p = p with { Range = 1.5, X = 0, Y = 0, Angle = 0, Spin = 2 }; Assert.Equal("slow", Read().Alert);
        p = p with { V10 = 5, Range = 9, Spin = 0 }; Assert.Equal(-36, Read().Forecast!.Value);
        p = p with { V10 = -1 }; Assert.Null(Read().Eta); Assert.Null(Read().Alert); Assert.Null(Read().Forecast);
    }
}
