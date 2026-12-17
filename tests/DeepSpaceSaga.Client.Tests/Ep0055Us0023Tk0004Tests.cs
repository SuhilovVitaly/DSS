using DeepSpaceSaga.Contracts;
using DeepSpaceSaga.Client.UI.Screens.GameSession;
using static DeepSpaceSaga.Client.UI.Screens.GameSession.GameSessionScreen;

namespace DeepSpaceSaga.Client.Tests;

public sealed class Ep0055Us0023Tk0004Tests
{
    [Fact]
    public void PercentPreview()
    {
        var draft = LimitEdit(FreezePoint(new(1, 2)), null, 75, true)!;
        Assert.Null(draft.LimitMps);
        Assert.Equal(.75, ArrivalFrame(draft, new("p", 0, 0, 0, 0), new(1, 1, 4))!.State.SpeedLimitKmS);
        Assert.Null(LimitEdit(draft, null, 101, true));
    }

    [Fact]
    public void LowerCeilingWithoutStop()
    {
        var edit = LimitEdit(FreezePoint(new(1, 2)), "a", 500, false)!;
        Assert.Equal(FlightModes.EditLimit, edit.Mode);
        Assert.Equal("a", edit.ExpectedId);
        Assert.Null(edit.SpeedMps);
        Assert.Equal(500, edit.LimitMps);
        Assert.Null(LimitEdit(FreezePoint(new(1, 2)), "a", null, false)!.LimitMps);
    }

    [Fact]
    public void FixedPassReason()
    {
        var pass = FreezePoint(new(1, 2)) with { FinalMode = FlightFinal.Pass };
        Assert.Null(LimitEdit(pass, "a", 500, false));
        Assert.NotEmpty(Ep0055Us0001Tk0002Tests.Strings("English")["Flight.FixedPass"]);
    }
}
