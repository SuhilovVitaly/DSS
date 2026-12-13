using DeepSpaceSaga.Contracts;
using DeepSpaceSaga.Client.UI.DebugConsole;
using DeepSpaceSaga.Client.UI.Screens.TacticalBattle;
namespace DeepSpaceSaga.Client.Tests;

public sealed class Ep0051Us0003Tk0002Tests
{
    [Fact]
    public void NumberSyntaxAndReturn()
    {

        foreach (string value in new[] { "", "  ", "0", "-1", "+2", "2.5", "02", "2147483648", "1 2", "١", "list", "2 list", "1a" })
            Assert.False(NextDebugCommand.TryNumber(value, out _));
        Assert.True(NextDebugCommand.TryNumber(" 2147483647 ", out int max)); Assert.Equal(int.MaxValue, max);
        Assert.True(NextDebugCommand.TryNumber("1", out int n)); Assert.Equal(1, n);
    }
}
