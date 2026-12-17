using DeepSpaceSaga.Contracts;
using Xunit.Abstractions;

namespace DeepSpaceSaga.Engine.Tests;

public sealed class Ep0053Us0022Tk0004Tests(ITestOutputHelper output)
{
    private static void Battle(SimulationEngine game, StartTacticalBattleRequest request)
    {
        var started = game.StartTacticalBattle(request);
        Assert.True(started.Accepted, started.Code.ToString());
        var s = started.State!;
        for (int turn = 0; turn < 500 && s.Phase != TacticalBattlePhase.Over; turn++)
        {
            string id = Guid.NewGuid().ToString("N");
            var result = s.Phase == TacticalBattlePhase.Move
                ? game.MoveTacticalBattle(new(id, s.BattleId, s.Revision))
                : game.FireTacticalBattle(new(id, s.BattleId, s.Revision, [.. s.Targets.Select(t =>
                    new TacticalFireTarget(t.DroneId, t.List.Any(c => c.TargetId == "AR-BASE") ? "AR-BASE" : t.DefaultTargetId))]));
            Assert.True(result.Accepted, result.Code.ToString());
            s = result.State!;
        }
        Assert.Equal(TacticalBattlePhase.Over, s.Phase);
    }

    [Fact]
    public void ReviewAcceptance()
    {
        foreach (bool toBase in new[] { false, true })
        {
            using var game = Ep0053Us0020Tk0003Tests.Create();
            ChapterFlow.Ready(game);
            Battle(game, DemoEp0043Us0002Tk0003Tests.Request(game, "ambush"));
            var result = DemoEp0043Us0003Tk0003Tests.Open(game);
            Assert.Single(result.Company!.Prisoners!.Prisoners);
            Assert.True(game.ExecuteDemoCampaign(new AcknowledgeBattleResultsCommand("done", result.Revision,
                result.BattleResults!.BattleId, true)).Applied);
            foreach (string choice in new[] { "wait", "orders", "cell", "wake" }) ChapterFlow.Choose(game, choice);
            var prompt = game.CaptureSnapshot();
            var state = prompt.DemoCampaign!;
            Assert.True(game.ExecuteDemoCampaign(new ConfirmLieutenantCommand("profile", state.Revision,
                prompt.ActiveDialogue!.InstanceId, prompt.ActiveDialogue.Revision,
                new("Eva", "Li", 29, state.LieutenantOptions!.Portraits[0], FleetSpecialty.Navigator))).Applied);
            ChapterFlow.Choose(game, "course");
            ChapterFlow.Choose(game, "fly");
            ChapterFlow.Arrive(game);
            foreach (var id in new[] { "passage", "origin", "home", "orders" }) ChapterFlow.Choose(game, id);
            new Ep0053Us0020Tk0003Tests(output).RunRoute(game, false, toBase);
            if (toBase)
            {
                Battle(game, ChapterFlow.BaseRequest(game));
                var resolved = ChapterFlow.Board(game).Obligations.Single(o => o.Type == "base");
                Assert.Contains(resolved.Status, new[] { "completed", "failed" });
                output.WriteLine("Base order " + resolved.Status);
            }
            var before = game.CaptureSnapshot();
            AuroraFlow.Reload(game);
            var after = game.CaptureSnapshot();
            Assert.Equal(before.PlayerCredits, after.PlayerCredits);
            Assert.Equal(before.DemoCampaign!.Lieutenant, after.DemoCampaign!.Lieutenant);
            Assert.Equal(before.DemoCampaign.Shop!.Slots.ToArray(), after.DemoCampaign.Shop!.Slots.ToArray());
            Assert.Equal(before.Objects.Select(o => o.ObjectId), after.Objects.Select(o => o.ObjectId));
            if (toBase) continue;
            Assert.True(after.DemoCampaign.WreckScan!.ChapterComplete);
            using var replay = game.PreparePoint(new(Guid.NewGuid(), Guid.Empty, game.ListScenarioPoints().Revision, Number: 11));
            using var world = replay.World;
            Assert.True(world.CaptureSnapshot().DemoCampaign!.WreckScan!.ChapterComplete);
            Assert.Equal(6, ChapterFlow.Board(game).CompletedOrders);
            Assert.Equal(7, ChapterFlow.Board(world).CompletedOrders);
            Assert.Equal(3, ChapterFlow.Board(game).CompletedTrips);
            Assert.Equal(4, ChapterFlow.Board(world).CompletedTrips);
        }
    }
}
