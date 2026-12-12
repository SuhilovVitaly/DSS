using DeepSpaceSaga.Contracts;
using DeepSpaceSaga.Engine.Content;
using DeepSpaceSaga.Engine.Scenario;
namespace DeepSpaceSaga.Engine.Tests;

public sealed class Ep0047Us0005Tk0001Tests
{
    [Fact]
    public void ShuttleCannotLaunchSortie()
    {
        using var e = RescueFixture.Create();
        e.LoadScenario(RescueFixture.World(RescueFixture.Ship(e)));
        var before = e.CaptureSnapshotForTests();
        var request = new StartTacticalBattleRequest("launch", 1, "initial") { SourceShipId = "escape", ExpectedCarrierRevision = before.CarrierOperations!.Revision };
        Assert.Equal(TacticalBattleRejectionCode.CarrierNotReady, e.StartTacticalBattle(request).Code);
        var after = e.CaptureSnapshotForTests();
        Assert.False(after.IsTacticalBattleActive);
        Assert.Equal(before.RescueShuttle, after.RescueShuttle);
        Assert.Equal(before.CarrierOperations.Revision, after.CarrierOperations!.Revision);
        Assert.True(e.StartTacticalBattle(new("sandbox", 1, "initial")).Accepted);
    }
}
