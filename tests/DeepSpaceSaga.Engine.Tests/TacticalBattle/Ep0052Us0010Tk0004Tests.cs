using DeepSpaceSaga.Engine.TacticalBattle;
using DeepSpaceSaga.Engine.TacticalBattle.Ai;
using Battle = DeepSpaceSaga.Engine.TacticalBattle.TacticalBattle;
namespace DeepSpaceSaga.Engine.Tests.TacticalBattle;

public class Ep0052Us0010Tk0004Tests
{
    [Fact]
    public void SameSeedReplay()
    {
        var catalog = AssemblyTests.Catalog();
        var plain = GoldenBattleTests.Run(catalog, 1, "dogfight", false);
        var preview = Battle.Create(catalog, "initial", 1, new Dictionary<string, string> { { "A", "dogfight" } });
        while (preview.Result is null && preview.Turn < catalog.Rules.SeriesTurnCap)
        {
            preview.Planning(TacticalBattleAi.Plan);
            preview.Movement();
            if (preview.Result is not null) break;
            foreach (var side in new[] { "A", "B" })
            {
                _ = TacticalBattleSnapshotBuilder.Targets(preview, side);
                _ = TacticalBattleSnapshotBuilder.Incoming(preview, side);
            }
            preview.Firing();
        }
        preview.Run(TacticalBattleAi.Plan);
        Assert.Equal(GoldenBattleTests.Signature(plain), GoldenBattleTests.Signature(preview));
    }
    [Fact]
    public void VersionDelta()
    {
        var current = SalvoTests.Arena(killChance: 1);
        var legacy = SalvoTests.Arena(killChance: 1, legacy: true);
        Assert.Equal(legacy.Battle.Random.Calls, current.Battle.Random.Calls);
        foreach (var (b, a, t) in new[] { legacy, current })
        {
            t.Pose = t.Pose with { Course = 0 };
            var shot = Assert.Single(TacticalBattleSalvo.Fire(b, (d, _) => new(d == a ? t.Id : null, false)).Shots);
            Assert.True(shot.Hit && shot.Rear);
            Assert.Equal(b.Catalog.Rules.Modifiers is null, shot.Kill);
        }

        Assert.Equal(legacy.Battle.Random.Calls, current.Battle.Random.Calls + 1);
        Assert.Equal(60, current.B.Hull);
        Assert.Equal(0, legacy.B.Hull);
    }
}
