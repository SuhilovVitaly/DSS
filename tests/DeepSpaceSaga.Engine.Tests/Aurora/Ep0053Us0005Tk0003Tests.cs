using DeepSpaceSaga.Contracts;

namespace DeepSpaceSaga.Engine.Tests;

public sealed class Ep0053Us0005Tk0003Tests
{
    [Fact]
    public void SortieAcceptance()
    {
        using var victory = ChapterFlow.Start();
        var result = ChapterFlow.Win(victory);
        Assert.True(result.BattleResults!.CanLoot);
        foreach (var destroyed in new[] { true, false })
        {
            using var engine = ChapterFlow.Start();
            ChapterFlow.Ready(engine, "emergency");
            AuroraFlow.Reload(engine);
            var lost = AuroraFlow.Lose(engine, destroyed);
            Assert.True(lost.Aurora!.Terminal);
            Assert.NotNull(engine.PointOwner!.AmbushLoss);
            Assert.NotNull(engine.TrySetSpeed(SimulationSpeed.Speed1));
            Assert.Null(engine.CaptureSnapshot().RescueShuttle);
        }
    }
}
