using DeepSpaceSaga.Contracts;
using DeepSpaceSaga.Client.UI.DebugConsole;
using DeepSpaceSaga.Client.UI.Screens.TacticalBattle;
namespace DeepSpaceSaga.Client.Tests;

public sealed class Ep0051Us0004Tk0003Tests
{
    [Fact]
    public void BattleInputAndRecovery()
    {

        for (int mask = 0; mask < 16; mask++)
            Assert.Equal(mask == 1, NextDebugCommand.CanLeaveBattle((mask & 1) != 0, (mask & 2) != 0, (mask & 4) != 0, (mask & 8) != 0));
        Assert.False(NextDebugCommand.Rejection(PointFailure.Busy).CloseConsole);
        Assert.Equal(PublicDemoProfile.DebugCommandsEnabled, DebugCommandCatalog.CreateDefault().TryGet("next", out _));
    }
}
