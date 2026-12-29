using DeepSpaceSaga.Client.UI;
using DeepSpaceSaga.Contracts;
using DeepSpaceSaga.Engine;
using DeepSpaceSaga.Engine.LocalClient;
using DeepSpaceSaga.Engine.Scenario;

namespace DeepSpaceSaga.Client.Tests;

public class Alpha6031
{
    [Fact]
    public async Task OpeningAndPilot()
    {
        await using var path = AlphaRestartPath.Start();
        await path.Check();
        await path.StartBattle(true);
        await path.FinishAmbush(true);
        await path.Check();
        var c = path.Game.CaptureSnapshot().DemoCampaign!;
        Assert.True((await path.Local.ExecuteDemoCampaignAsync(
            new OpenBattleResultsCommand("open", c.Revision, c.BattleResults!.BattleId))).Applied);
        var pilot = Alpha6012.Profile(path.Game);
        await path.Check();
        await path.Act(pilot);
        Alpha6012.Arrive(path.Game);
        Assert.NotNull(path.Game.CaptureSnapshot().RescueShuttle);
        await path.Check();
        var call = path.Game.CaptureSnapshot().ActiveDialogue!;
        await path.Local.SendDialogueCommandAsync(new("manual", DialogueAction.Choose, call.InstanceId, call.Revision, "accept_fee"));
        var ready = path.Game.CaptureSnapshot().ActiveDialogue!;
        Assert.NotNull(ready.Docking);
        await path.Check();
        Assert.Equal(ready.Docking, path.Game.CaptureSnapshot().ActiveDialogue!.Docking);
        await path.Local.SendDialogueCommandAsync(new("seal", DialogueAction.Choose, ready.InstanceId, ready.Revision, "accept_fee") { Docking = Alpha6012.Pilot(ready.Docking) });
        Assert.Equal("security", path.Game.CaptureSnapshot().ActiveDialogue?.DialogueDefinitionId);
        await path.Check();
        Alpha6012.Choose(path.Game, "passage", "origin", "home", "orders");
        await path.Check();
        Assert.True(path.Game.CanReturnToFreeport(true));
    }

    [Fact]
    public async Task PierAndPayment()
    {
        await using var source = new Alpha6012.Visit();
        await source.Enter();
        await using var path = new AlphaRestartPath(SimulationEngine.CreateFromSaveFile(Alpha6012.Settings, source.Slot));
        var people = ChapterFaultCases.Accept(path.Game, "passenger");
        var cargo = ChapterFaultCases.Accept(path.Game, "cargo");
        await path.Check();
        ChapterFaultCases.Pier(path.Game);
        await path.Check();
        long before = path.Game.PlayerCredits;
        foreach (var job in new[] { people, cargo })
        {
            var pay = new HandoffCommand(job.ContractId, path.Game.CaptureSnapshot().DemoCampaign!.Revision,
                job.ContractId, job.ObjectiveId!);
            await path.Act(pay);
        }
        Assert.Equal(before + people.Payout + cargo.Payout, path.Game.PlayerCredits);
        ChapterFaultCases.Home(path.Game);
        await path.Check();
        Assert.Equal(2, path.Game.CaptureSnapshot().DemoCampaign!.Transport!.StationJobs!.CompletedOrders);
    }

    [Fact]
    public async Task HullAndScan()
    {
        await using var path = await AlphaRestartPath.Paid();
        await path.Equip();
        var scan = ChapterFaultCases.Scan(path.Game);
        await path.Check();
        await path.Act(scan);
        Assert.True(path.Game.CaptureSnapshot().DemoCampaign!.WreckScan!.ChapterComplete);
        Assert.False(path.Game.CanReturnToFreeport());
    }

    [Fact]
    public async Task DefeatAndBase()
    {
        await using var lost = AlphaRestartPath.Start();
        await lost.StartBattle(true);
        await lost.FinishAmbush(false);
        await using var path = await AlphaRestartPath.Paid();
        await path.Equip();
        var job = ChapterFaultCases.Accept(path.Game, "base", "AR-BASE");
        ChapterFaultCases.At(path.Game, job.Target!.X, job.Target.Y);
        await path.Check();
        await path.StartBattle(false);
        Assert.False(path.Game.CanReturnToFreeport());
    }
}
