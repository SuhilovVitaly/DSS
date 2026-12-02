using DeepSpaceSaga.Contracts;
using DeepSpaceSaga.Engine.Scenario;
using Flight = DeepSpaceSaga.Engine.Tests.Demo.DemoEp0034Us0005Tk0001Tests.Flight;
namespace DeepSpaceSaga.Engine.Tests.Demo;

public sealed class DemoEp0039Us0003Tk0003Tests
{
    internal static Flight ReadyAtFarTrade(SimulationEngine engine)
    {
        var flight = DemoEp0039Us0001Tk0003Tests.FinishFirst(engine);
        return DemoEp0039Us0002Tk0003Tests.FinishDangerous(engine, flight, true);
    }

    internal static void StartFinalBattle(SimulationEngine engine, Flight flight)
    {
        var captain = flight.Capture().DemoCampaign!.Story!.Captain!;
        Assert.False(captain.SignalSent);
        Assert.Null(captain.UnavailableReason);
        var response = flight.Campaign((id, rev) => new ChallengeCaptainCommand(id, rev));
        Assert.True(response.Applied, response.Reason);
        Assert.Equal(CampaignStoryReasons.AlreadySeen, flight.Campaign((id, rev) => new ChallengeCaptainCommand(id, rev)).Reason);
        var ready = engine.CaptureSaveStateForTests(flight.GameTime, SimulationSpeed.Speed0, flight.GameTime / 300);
        Assert.Equal(5, ready.GameState.DemoCampaign!.PirateWorld!.Groups.Length);
        Assert.Equal(0, ready.GameState.SpaceObjects.Single(s => s.ObjectId == "SPC-0001").PortFeeDebt);
        var arrival = ready.GameState.VoyageLedgers!.Last();
        Assert.Equal(arrival.Finance.PortFeesAssessedCredits, arrival.Finance.PortFeesPaidCredits);
        Assert.Contains(arrival.Postings!, p => p.PostingId.StartsWith("port-debt:", StringComparison.Ordinal));
        engine.LoadScenario(ScenarioLoader.LoadFromJson(ScenarioLoader.Serialize(ready), true, true), true);
        flight = flight.Continue(engine);
        Assert.Null(flight.Snapshot.DemoCampaign!.WorldEncounter);
        var departure = new PlayerCommand("captain-depart", 1000, "SPC-0001", "MOD-PLAYER-BRIDGE-01", NavigationComputerCommandTypes.Undock, TargetObjectId: "SPC-0005");
        engine.ReceiveCommand(departure);
        var ack = flight.Capture().CommandResults.Single(r => r.CommandId == departure.CommandId);
        Assert.True(ack.Status == CommandResultStatus.Executed, ack.ReasonCode);
        for (int i = 0; i < 6 && flight.Snapshot.DemoCampaign!.WorldEncounter?.CanContinue != true; i++)
        {
            if (flight.Snapshot.DemoCampaign!.PendingSensorReport is { } report)
                Assert.True(flight.Campaign((id, rev) => new DismissSensorContactReportRequest(id, rev, report.BatchId)).Applied);
            else flight.WaitUntil(() => flight.Snapshot.DemoCampaign!.PendingSensorReport is not null ||
                flight.Snapshot.DemoCampaign.WorldEncounter?.CanContinue == true, "captain intercepts launch");
        }
        var encounter = flight.Capture().DemoCampaign!.WorldEncounter!;
        Assert.Equal(captain.GroupId, encounter.Binding.GroupId);
        Assert.True(flight.Campaign((id, rev) => new BeginEncounterBattleCommand(id, rev, encounter.Binding.EncounterId)
        { RequireBattleResults = true }).Applied);
        var session = engine.TacticalBattleSessionForTests!;
        Assert.Equal(10, session.Battle.Drones.Count(d => d.Side != session.PlayerSide));
        Assert.True(session.Battle.Carriers.Single(c => c.Side != session.PlayerSide).Armor > 0);
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void CaptainOutcomeIsTerminalAcrossReload(bool win)
    {
        using var engine = DemoEp0039Us0001Tk0003Tests.Ready();
        var flight = ReadyAtFarTrade(engine);
        StartFinalBattle(engine, flight);
        var session = engine.TacticalBattleSessionForTests!;
        long balance = engine.PlayerCredits;
        if (!win) session.Battle.Carriers.Single(c => c.Side == session.PlayerSide).Hull = 0;
        string target = win ? "" : session.Battle.Drones.First(d => d.Side == session.PlayerSide).Id;
        Assert.True(engine.DebugDestroyTacticalUnit(new("final-outcome", session.Id, session.Revision, target) { AllEnemies = win }).Accepted);
        var final = engine.CaptureSnapshot().DemoCampaign!.Story!.Finale!;
        Assert.Equal(win ? CaptainFinaleOutcomes.Victory : CaptainFinaleOutcomes.CarrierLost, final.Outcome);
        Assert.Equal(win ? 3 : 2, final.CompletedJobs);
        Assert.Equal(win ? 1000 : 0, final.FinalRewardTokens);
        Assert.Equal(balance + final.FinalRewardTokens, engine.PlayerCredits);
        Assert.True(final.EarnedTokens > final.FinalRewardTokens);
        Assert.Equal(win, final.FinalRewardReceipt is not null);
        var save = engine.CaptureSaveState();
        Assert.True(save.GameState.DemoCampaign!.PirateWorld!.Groups.Single(g => g.GroupId == "captain:rook").Retired);
        engine.LoadScenario(ScenarioLoader.LoadFromJson(ScenarioLoader.Serialize(save), true, true), true);
        var after = engine.CaptureSnapshot().DemoCampaign!;
        Assert.Equal("campaign_ended", engine.TrySetSpeed(SimulationSpeed.Speed1));
        Assert.Equal("campaign_ended", engine.ExecuteDemoCampaign(new ChallengeCaptainCommand("again-final", after.Revision)).Reason);
        foreach (var corrupt in new[] { final with { EarnedTokens = final.EarnedTokens + 1 },
            final with { LostDroneIds = final.LostDroneIds.Add("invented") }, final with { NarrativeTextKey = "wrong" } })
        {
            Assert.Throws<ScenarioException>(() => engine.LoadScenario(save with
            {
                GameState = save.GameState with
                { DemoCampaign = save.GameState.DemoCampaign! with { FinaleResult = corrupt } }
            }, true));
            Assert.Equal(final.EarnedTokens, engine.CaptureSnapshot().DemoCampaign!.Story!.Finale!.EarnedTokens);
        }
        Assert.Equal(final.BattleId, after.Story!.Finale!.BattleId);
        Assert.Equal(final.FinalRewardReceipt, after.Story.Finale.FinalRewardReceipt);
        Assert.Equal(final.LostDroneIds.ToArray(), after.Story.Finale.LostDroneIds.ToArray());
        Assert.Equal(balance + final.FinalRewardTokens, engine.PlayerCredits);
    }
}
