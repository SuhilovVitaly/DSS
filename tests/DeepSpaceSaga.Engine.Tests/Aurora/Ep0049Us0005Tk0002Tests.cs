using DeepSpaceSaga.Contracts;
using DeepSpaceSaga.Engine.Content;
using DeepSpaceSaga.Engine.Scenario;
using DeepSpaceSaga.Engine.Tests.Demo;
using DeepSpaceSaga.Engine.TacticalBattle;
using DeepSpaceSaga.Engine.LocalClient;

namespace DeepSpaceSaga.Engine.Tests;

public sealed class Ep0049Us0005Tk0002Tests
{
    [Fact]
    public async Task KeepPrebattle()
    {
        string folder = Directory.CreateDirectory(Path.Combine(Environment.GetEnvironmentVariable("DSS_VALIDATION_ROOT") ?? Path.GetTempPath(), Guid.NewGuid().ToString("N"))).FullName;
        try
        {
            using var e = AuroraFlow.Start();
            await using var local = new LocalGameSessionConnection(e, folder);

            AuroraFlow.Ready(e);
            var battle = (await local.StartTacticalBattleAsync(DemoEp0043Us0002Tk0003Tests.Request(e, "ambush"))).State!;
            var path = Assert.Single(Directory.GetFiles(folder, "*.json"));
            var bytes = File.ReadAllBytes(path);
            foreach (var d in battle.Units.Where(u => u.Kind == TacticalUnitKind.Drone && u.Side == battle.PlayerSide))
            {
                var state = e.GetTacticalBattleState()!;
                if (state.Phase == TacticalBattlePhase.Over) break;
                Assert.True((await local.DebugDestroyTacticalUnitAsync(new("loss/" + d.Id, battle.BattleId, state.Revision, d.Id))).Accepted);
            }
            var open = await local.ExecuteDemoCampaignAsync(new OpenBattleResultsCommand("open", e.CaptureSnapshot().DemoCampaign!.Revision, battle.BattleId));
            Assert.True(open.Applied);
            Assert.True((await local.ExecuteDemoCampaignAsync(new AcknowledgeBattleResultsCommand("exit", open.Revision, battle.BattleId))).Applied);
            await local.SaveAsync(SaveSlotNaming.ContinuationSlotId);
            Assert.Equal(bytes, File.ReadAllBytes(path));
            await local.SaveAsync("lost");
            Assert.Equal(SaveSlotNaming.ContinuationSlotId, SaveSlotRepository.GetLatestValidSlot(folder, AuroraFlow.Settings)!.SlotId);
            File.Delete(path); Assert.Null(SaveSlotRepository.GetLatestValidSlot(folder)); Assert.Null(SaveSlotRepository.GetLatestValidSlot(folder, AuroraFlow.Settings));
        }
        finally { Directory.Delete(folder, true); }
    }
}
