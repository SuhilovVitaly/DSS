using DeepSpaceSaga.Contracts;
using DeepSpaceSaga.Engine.Content;
using DeepSpaceSaga.Engine.Scenario;
using DeepSpaceSaga.Engine.Tests.Demo;
using DeepSpaceSaga.Engine.TacticalBattle;
using DeepSpaceSaga.Engine.LocalClient;

namespace DeepSpaceSaga.Engine.Tests;

internal static class AuroraCampaignPath
{
    internal static async Task Run(bool fight)
    {
        string folder = Directory.CreateDirectory(Path.Combine(Environment.GetEnvironmentVariable("DSS_VALIDATION_ROOT") ?? Path.GetTempPath(), Guid.NewGuid().ToString("N"))).FullName;
        try
        {
            using var e = AuroraFlow.Start();
            await using var local = new LocalGameSessionConnection(e, folder);

            async Task Choose(string id)
            {
                var state = e.CaptureSnapshot().ActiveDialogue!;
                await local.SendDialogueCommandAsync(new(Guid.NewGuid().ToString("N"), DialogueAction.Choose, state.InstanceId, state.Revision, id));
            }
            foreach (var id in new[] { "continue", "sound-alarm", "enter-battle" }) await Choose(id);
            var state = (await local.StartTacticalBattleAsync(DemoEp0043Us0002Tk0003Tests.Request(e, "ambush"))).State!;
            for (int i = 0; i < 500 && state.Phase != TacticalBattlePhase.Over; i++)
            {
                var reply = state.Phase == TacticalBattlePhase.Move ?
                await local.MoveTacticalBattleAsync(new($"move-{i}", state.BattleId, state.Revision)) :
                await local.FireTacticalBattleAsync(new($"salvo-{i}", state.BattleId, state.Revision,
                [.. state.Targets.Select(g => new TacticalFireTarget(g.DroneId, fight ? g.DefaultTargetId : null))]));
                Assert.True(reply.Accepted, reply.Code.ToString());
                state = reply.State!;
            }
            Assert.Equal(TacticalBattlePhase.Over, state.Phase);
            DemoCampaignSnapshot Campaign() => e.CaptureSnapshot().DemoCampaign!;
            var opened = await local.ExecuteDemoCampaignAsync(new OpenBattleResultsCommand("open", Campaign().Revision, state.BattleId));
            Assert.True(opened.Applied, opened.Reason);
            Assert.True(Campaign().BattleResults!.CanLoot == fight, $"fight={fight}, outcome={state.Outcome?.Kind}, turn={state.Turn}");
            if (!fight)
            {
                Assert.True((await local.ExecuteDemoCampaignAsync(new AcknowledgeBattleResultsCommand("end", opened.Revision, state.BattleId))).Applied);
                Assert.True(Campaign().Aurora!.Terminal); return;
            }
            var pilots = Campaign().Rewards!.Loot!.Objects.Where(o => o.Pilot is { Alive: true }).ToArray();
            var selected = pilots.Last();
            Assert.True((await local.ExecuteDemoCampaignAsync(new ArrestPilotCommand("pilot", Campaign().Revision, state.BattleId, selected.ObjectId))).Applied);
            Assert.False((await local.ExecuteDemoCampaignAsync(new ArrestPilotCommand("other", Campaign().Revision, state.BattleId, pilots.First().ObjectId))).Applied);
            Assert.True((await local.ExecuteDemoCampaignAsync(new AcknowledgeBattleResultsCommand("done", Campaign().Revision, state.BattleId, true))).Applied);
            var captive = Campaign().Aurora!.CaptiveId;
            Assert.NotNull(captive);
            foreach (var choice in new[] { "continue", "continue", "continue", "reveal-outpost", "continue" }) await Choose(choice);
            var part = e.CaptureSaveStateForTests(300000, SimulationSpeed.Speed0, 1000);
            e.LoadScenario(part, true);
            await local.SaveAsync("coast");
            using (var verify = EngineContentLoader.CreateEngineFromSaveFile(AuroraFlow.Settings, Path.Combine(folder, "coast.json")))
                Assert.Equal(1000, verify.CaptureSaveState().GameState.DemoCampaign!.AuroraMotionMs);
            e.CaptureSnapshotForTests(750000, SimulationSpeed.Speed0, 2500);
            foreach (string id in new[] { "captive", "explosion", "escape" })
            {
                var frame = Campaign().Aurora!;
                Assert.Equal((id, captive), (frame.FrameId, frame.CaptiveId)); await Choose("continue");
            }
            Assert.Equal(RescueCheckpointStatus.Ready, local.RescueStatus);
            var ship = e.CaptureSnapshot().PlayerShipObjectId!;
            await local.SendCommandAsync(new("approach", 1, ship, "rescue-engine", NavigationComputerCommandTypes.Approach, TargetObjectId: "SPC-0002"));
            Assert.NotNull(e.CaptureSnapshot().Objects.Single(o => o.ObjectId == ship).ApproachRoute);
            var arrival = e.CaptureSaveStateForTests(300750000, SimulationSpeed.Speed0, 1002500);
            Assert.Equal(25m, arrival.GameState.ScenarioContext!.ArrivalFuelKg);
            await using var retry = await local.OpenRescueAsync();
            await using var stream = retry.ReadSnapshotsAsync().GetAsyncEnumerator();
            Assert.True(await stream.MoveNextAsync());
            Assert.Equal(125m, stream.Current.RescueShuttle!.FuelKg); Assert.Equal(ship, stream.Current.PlayerShipObjectId);
        }
        finally { Directory.Delete(folder, true); }
    }
}
