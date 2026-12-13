using DeepSpaceSaga.Contracts;
using DeepSpaceSaga.Engine.Content;
using DeepSpaceSaga.Engine.Scenario;
using DeepSpaceSaga.Engine.Tests.Demo;
using DeepSpaceSaga.Engine.TacticalBattle;

namespace DeepSpaceSaga.Engine.Tests;

public sealed class Ep0049Us0004Tk0001Tests
{
    [Fact]
    public void AtomicSwap()
    {

        using var e = AuroraFlow.Start();
        var confirm = AuroraFlow.Escape(e);
        var before = e.CaptureSaveState().GameState;
        var old = before.SpaceObjects.Single(o => o.ObjectId == before.PlayerShipObjectId);
        var captain = old.Crew!.Single(c => c.Role == "Captain");
        e.ReceiveDialogueCommand(confirm);
        var world = e.CaptureSaveState().GameState;
        var rescue = world.DemoCampaign!.AuroraRescue!;
        Assert.NotNull(rescue);
        Assert.Equal(old.ObjectId, rescue.OldShipId);
        Assert.DoesNotContain(world.SpaceObjects, o => o.ObjectId == old.ObjectId);
        var ship = world.SpaceObjects.Single(o => o.ObjectId == world.PlayerShipObjectId);
        Assert.Equal((old.PositionX, old.PositionY), (ship.PositionX, ship.PositionY));
        Assert.Equal(captain.CrewId, Assert.Single(ship.Crew!).CrewId);
        Assert.Equal(12, ship.EmergencyRations); Assert.Equal(0, world.PlayerTokens);
        Assert.Empty(world.DemoCampaign.Prisoners);
        Assert.Equal(old.Crew!.Count - 1, rescue.LostCrewIds.Length);
        Assert.Equal(before.DemoCampaign!.PilotMemorial.Length + rescue.LostCrewIds.Length, world.DemoCampaign.PilotMemorial.Select(m => m.Pilot.Id).Distinct().Count());
        e.ReceiveDialogueCommand(confirm);
        Assert.Equal(world.DemoCampaign.PilotMemorial.Length, e.CaptureSaveState().GameState.DemoCampaign!.PilotMemorial.Length);
    }
}
