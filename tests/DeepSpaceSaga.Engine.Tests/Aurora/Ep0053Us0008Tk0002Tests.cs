using System.Text.Json;
using DeepSpaceSaga.Contracts;
using DeepSpaceSaga.Engine.Scenario;

namespace DeepSpaceSaga.Engine.Tests;

public sealed class Ep0053Us0008Tk0002Tests
{
    [Fact]
    public void SystemAcceptance()
    {
        var systems = Enumerable.Range(1, 64).Select(i => AuroraSystem.Create((ulong)i)).ToArray();
        var counts = new HashSet<int>();
        var satellites = new HashSet<int>();
        foreach (var system in systems)
        {
            Assert.Equal(JsonSerializer.Serialize(system), JsonSerializer.Serialize(AuroraSystem.Create(system.Seed)));
            Assert.Single(system.Bodies, b => b.Kind == AuroraBodyKind.Earthlike);
            var giants = system.Bodies.Where(b => b.Kind == AuroraBodyKind.GasGiant).ToArray();
            Assert.Equal(546240, system.Belt.OuterRadius);
            Assert.Equal(131200, system.Bodies.Single(b => b.Kind == AuroraBodyKind.Earthlike).Elements.SemiMajorAxis);
            Assert.All(giants, giant => Assert.True(giant.Elements.SemiMajorAxis > system.Belt.OuterRadius));
            Assert.InRange(Math.Sqrt(system.Wrecks.X * system.Wrecks.X + system.Wrecks.Y * system.Wrecks.Y),
                system.Belt.InnerRadius, system.Belt.OuterRadius);
            Assert.Equal(new AuroraSite("AR-BASE", system.StationX + 1120, system.StationY + 480), system.Base);
            counts.Add(giants.Length);
            Assert.Same(system, AuroraSystem.Restore(system, system.Seed));
            foreach (var giant in giants) satellites.Add(system.Satellites.Count(s => s.ParentId == giant.Id));
        }
        Assert.Equal(new[] { 3, 4, 5 }, counts.Order());
        Assert.Equal(Enumerable.Range(0, 13), satellites.Order());
        using var game = ChapterFlow.Start();
        var before = game.CaptureSaveState().GameState;
        Assert.Null(before.ClusterMap);
        Assert.NotNull(before.AuroraSystem);
        AuroraFlow.Reload(game);
        Assert.Equal(JsonSerializer.Serialize(before.AuroraSystem), JsonSerializer.Serialize(game.CaptureSaveState().GameState.AuroraSystem));
    }
}
