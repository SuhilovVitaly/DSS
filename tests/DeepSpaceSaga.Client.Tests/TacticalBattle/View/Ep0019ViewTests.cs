using System.Text.Json;
using DeepSpaceSaga.Contracts;

namespace DeepSpaceSaga.Client.Tests.TacticalBattle.View;

[Collection("InterfaceLog")]
public sealed partial class Ep0019ViewTests
{
    public static TheoryData<string> Scenes => new() { "1-move", "1-move-no-hover", "2-fire", "2-fire-hover-own", "3-salvo-flight", "4-salvo-results", "5-outcome" };
    [Theory, Trait("Category", "Ep0019View")]
    [InlineData("classic")]
    [InlineData("tabletop")]
    public async Task Seed1_battle_data_matches_assets(string skin)
    {
        bool captureReference = Environment.GetEnvironmentVariable("DSS_EP0019_CAPTURE_REFERENCE") == "1";
        using var profile = skin == "tabletop" ? new TabletopTestProfile() : null;
        var states = new List<TacticalBattleSnapshot>();
        foreach (string name in new[] { "1-move", "2-fire", "4-salvo-results", "5-outcome" })
        {
            await using var scene = await Ep0019Scenes.Create(name, settingsPath: profile?.SettingsPath);
            Assert.Equal(skin, scene.Screen.SkinId);
            var state = scene.Screen.Flow.State!;
            states.Add(state with { BattleId = "seed1" });
            if (captureReference) continue;
            if (name == "1-move")
            {
                Assert.Equal(1, state.Turn);
                Assert.Equal(4, state.Suggestions.Length);
                Assert.InRange(state.Suggestions[0].Speed, 77.03, 77.05);
                Assert.InRange(state.Suggestions[0].Turn, 5.45, 5.55);
            }
            if (name == "2-fire")
            {
                var frame = scene.Screen.CaptureFrame(1920, 1080)!;
                Assert.Equal("Audrey Bennett", frame.FirePlan!.Selected!.Drone.Build!.PilotName);
                Assert.InRange(frame.FirePlan.Selected.Target!.Chance, 0.723, 0.725);
                Assert.InRange(frame.FirePlan.Selected.Target.Distance, 75.37, 75.39);
            }
            if (name == "4-salvo-results")
            {
                Assert.Equal(5, state.Shots.Length);
                Assert.Equal(3, state.Shots.Count(s => s.Hit));
                Assert.True(state.Shots.Single(s => s.ShooterId == scene.OwnedDroneId("Марта")).Decoyed);
                Assert.Equal(new[] { "Таг-1", "Таг-6" }, state.DecoysLaunched.OrderBy(id => id, StringComparer.Ordinal));
                Assert.Equal(80, state.Units.Single(u => u.Build?.PilotName == "Claire Morgan").Armor);
            }
            if (name == "5-outcome")
            {
                Assert.Equal(18, state.Outcome!.Turns);
                Assert.Equal(TacticalBattleOutcomeCode.A, state.Outcome.Kind);
                Assert.Equal(29, state.Outcome.Statistics.Shots);
                Assert.Equal(17, state.Outcome.Statistics.Hits);
            }
        }
        string json = JsonSerializer.Serialize(states, new JsonSerializerOptions { WriteIndented = true });
        if (captureReference)
            File.WriteAllText(Path.Combine(Environment.GetEnvironmentVariable("DSS_VALIDATION_ROOT")!, skin == "classic" ? "battle-data-seed1.txt" : "battle-data-seed1-tabletop.txt"), json);
        else
            Assert.Equal(File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "battle-data-seed1.txt")).Replace("\r\n", "\n"), json.Replace("\r\n", "\n"));
    }

}
