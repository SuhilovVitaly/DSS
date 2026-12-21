using DeepSpaceSaga.Contracts;
using static DeepSpaceSaga.Client.UI.Screens.GameSession.GameSessionScreen;

namespace DeepSpaceSaga.Client.Tests;

public sealed class PortAccessViewTests
{
    [Theory]
    [InlineData(100, "PortReady")]
    [InlineData(3000, "PortApproach")]
    public void StationContextRequiresAWorkingDockingComputer(double x, string available)
    {
        var ship = new ObjectMotionSnapshot("p", 0, 0, 0, 0, RenderObjectType: "PlayerShip");
        var station = new ObjectMotionSnapshot("s", x, 0, 0, 0, RenderObjectType: "Station", ObjectType: "Station")
            { DockingRangeKm = 200 };
        var world = new AuthoritativeSnapshot(1, 0, SimulationSpeed.Speed0, [ship, station], "p");
        Assert.Equal("PortDenied", PortAction(world, "s"));
        var bridge = new InstalledModuleSnapshot("b", "bridge", "Bridge", 1, [NavigationComputerCommandTypes.Dock],
            "On", "Ready", 100);
        Assert.Equal(available, PortAction(world with { InstalledModules = [bridge] }, "s"));
        Assert.Equal("PortDenied", PortAction(world with { InstalledModules = [bridge with { PowerState = "Off" }] }, "s"));
        Assert.Equal("PortDenied", PortAction(world with { InstalledModules = [bridge with { StructurePoints = 0 }] }, "s"));
    }
}
