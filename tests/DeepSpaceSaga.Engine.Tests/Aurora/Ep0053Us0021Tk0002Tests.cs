using DeepSpaceSaga.Contracts;

namespace DeepSpaceSaga.Engine.Tests;

public sealed class Ep0053Us0021Tk0002Tests
{
    [Fact]
    public void ReplayAcceptance()
    {
        using var game = ChapterFlow.Start();
        ScenarioPointRequest Request(SimulationEngine engine, int? number = null) =>
            new(Guid.NewGuid(), Guid.Empty, engine.ListScenarioPoints().Revision, Number: number);
        Assert.Equal(PointFailure.Dialogue, Assert.Throws<PointException>(() => game.PreparePoint(Request(game, 2))).Reason);
        ChapterFlow.Ready(game);
        var battle = game.StartTacticalBattle(DemoEp0043Us0002Tk0003Tests.Request(game, "points")).State!;
        ScenarioPointRequest FromBattle(int? n) => Request(game, n) with { BattleId = battle.BattleId, BattleRevision = battle.Revision };
        using (var first = game.PreparePoint(FromBattle(null)))
        using (var world = first.World)
        {
            Assert.Equal(1, first.Number);
            Assert.Single(world.CaptureSnapshot().DemoCampaign!.Company!.Prisoners!.Prisoners);
        }
        using var final = game.PreparePoint(FromBattle(11));
        using var end = final.World;
        var before = end.CaptureSnapshot();
        Assert.True(before.DemoCampaign!.WreckScan!.ChapterComplete);
        Assert.Equal(27, before.DemoCampaign.Lieutenant!.Age);
        Assert.Equal(PointFailure.End, Assert.Throws<PointException>(() => end.PreparePoint(Request(end))).Reason);
        using var back = end.PreparePoint(Request(end, 2));
        using var earlier = back.World;
        Assert.Equal("interrogation", earlier.CaptureSnapshot().ActiveDialogue!.DialogueDefinitionId);
        foreach (string choice in new[] { "wait", "orders", "cell", "wake" }) ChapterFlow.Choose(earlier, choice);
        var prompt = earlier.CaptureSnapshot();
        Assert.True(earlier.ExecuteDemoCampaign(new ConfirmLieutenantCommand("resume", prompt.DemoCampaign!.Revision,
            prompt.ActiveDialogue!.InstanceId, prompt.ActiveDialogue.Revision,
            new("Eva", "Li", 29, prompt.DemoCampaign.LieutenantOptions!.Portraits[0], FleetSpecialty.Navigator))).Applied);
        ChapterFlow.Choose(earlier, "course");
        ChapterFlow.Choose(earlier, "fly");
        using var again = earlier.PreparePoint(Request(earlier, 11));
        using var replayed = again.World;
        var after = replayed.CaptureSnapshot();
        Assert.Equal(before.PlayerCredits, after.PlayerCredits);
        Assert.Equal(before.DemoCampaign.Lieutenant, after.DemoCampaign!.Lieutenant);
        Assert.Equal(before.DemoCampaign.Shop!.Slots.ToArray(), after.DemoCampaign.Shop!.Slots.ToArray());
        Assert.Equal(before.DemoCampaign.WreckScan, after.DemoCampaign.WreckScan);
    }
}
