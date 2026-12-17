using DeepSpaceSaga.Contracts;
using DeepSpaceSaga.Client.UI.Screens.GameSession;
using static DeepSpaceSaga.Client.UI.Screens.GameSession.GameSessionScreen;

namespace DeepSpaceSaga.Client.Tests;

public sealed class Ep0055Us0006Tk0004Tests
{
    [Fact]
    public void BearingAndHeadingHaveDifferentArrows()
    {
        var arrows = Arrows(new("p", 0, 0, 0, 10), new(0, 0), new("t", 100, 0, 1, 0));
        Assert.Equal(90, arrows.Bearing);
        Assert.Equal(0, arrows.Heading);
    }

    [Fact]
    public void UndefinedTargetReason()
    {
        var arrows = Arrows(new("p", 0, 0, 0, 10), new(0, 0), null);
        Assert.Null(arrows.Bearing);
        Assert.Null(arrows.Heading);
        Assert.NotEmpty(Ep0055Us0001Tk0002Tests.Strings("Russian")["Flight.NoBearing"]);
    }

    [Fact]
    public void AngleInputView()
    {
        Assert.Equal(0, ParseAngle("360"));
        Assert.Equal(90, ParseAngle("90"));
        Assert.Equal(270, ParseAngle("270"));
        Assert.Null(ParseAngle("-1"));
        Assert.Null(ParseAngle("361"));
        Assert.Null(ParseAngle("north"));
    }
}
