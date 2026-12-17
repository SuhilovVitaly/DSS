using DeepSpaceSaga.Contracts;
using DeepSpaceSaga.Client.UI.Screens.GameSession;
using static DeepSpaceSaga.Client.UI.Screens.GameSession.GameSessionScreen;

namespace DeepSpaceSaga.Client.Tests;

public sealed class Ep0055Us0016Tk0008Tests
{
    [Fact]
    public void MapOnlyIsNotAContact()
    {
        var target = new ObjectMotionSnapshot("mapped", 1, 0, 0, 0, ObjectType: SpaceObjectType.Station, RenderObjectType: SpaceObjectType.Station);
        var world = new AuthoritativeSnapshot(1, 0, SimulationSpeed.Speed1, [target with { IsMapOnly = true }], "p");
        Assert.Null(ObservedContact(world, "mapped"));
        Assert.Equal(target, ObservedContact(world with { Objects = [target] }, "mapped"));
    }
}
