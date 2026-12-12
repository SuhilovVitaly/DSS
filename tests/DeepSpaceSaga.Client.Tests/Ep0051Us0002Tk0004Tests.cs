using DeepSpaceSaga.Contracts;
using DeepSpaceSaga.Client.UI.DebugConsole;
using DeepSpaceSaga.Client.UI.Screens.TacticalBattle;
namespace DeepSpaceSaga.Client.Tests;

public sealed class Ep0051Us0002Tk0004Tests
{
    [Fact]
    public void NextConsoleSession()
    {

        var host = new Ep0051Us0001Tk0004Tests.Host(); var context = new DebugCommandContext(DebugCommandCatalog.CreateDefault(), host);
        Assert.True(context.IsCurrent);
        foreach (var code in Enum.GetValues<PointFailure>())
        {
            var error = NextDebugCommand.Rejection(code);
            Assert.True(error.IsError); Assert.False(error.CloseConsole); Assert.NotEmpty(error.Lines);
        }
        Assert.Contains("диалог", NextDebugCommand.Rejection(PointFailure.Dialogue).Lines.Single());
        Assert.Contains("записать", NextDebugCommand.Rejection(PointFailure.StorageFailed).Lines.Single());
        Assert.Contains("Следующей", NextDebugCommand.Rejection(PointFailure.End).Lines.Single());
    }
}
