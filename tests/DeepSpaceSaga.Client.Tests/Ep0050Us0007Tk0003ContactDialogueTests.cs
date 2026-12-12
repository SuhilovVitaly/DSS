using DeepSpaceSaga.Engine.Content;
using DeepSpaceSaga.Engine.LocalClient;

namespace DeepSpaceSaga.Client.Tests;

public sealed class Ep0050Us0007Tk0003ContactDialogueTests
{
    [Fact]
    public void VerifyContactDialogue()
    {
        var client = Path.Combine(TestPaths.Repository, "src", "DeepSpaceSaga.Client");
        string root = Path.Combine(client, "Scenarios");
        Assert.False(File.Exists(Path.Combine(root, "_Shared", "scenario.json")));
        Assert.False(File.Exists(Path.Combine(client, "Data/Dialogues/sensor-pirate-contact.json")));
        Assert.DoesNotContain(ScenarioRepository.ListScenarios(root), s => s.ScenarioPath.Contains("_Shared"));
        foreach (string folder in new[] { "Default", "Default_500", "Demo", "Docked", "MarketProfiles", "PlayerShipOnly", "Tutorial", "Undocked" })
        {
            string path = Path.Combine(root, folder, "scenario.json");
            string id = DemoContentProbe.Read(path).GetProperty("scenarioMetadata").GetProperty("scenarioId").GetString()!;
            var package = ScenarioContent.Load(path, id)!;
            Assert.Equal(folder == "Demo", package.Dialogues.Any(d => d.DialogueId == "dialogue.sensor-pirate-contact"));
            Assert.Equal(folder != "PlayerShipOnly", package.Dialogues.Any(d => d.DialogueId == "dialogue.station-docking"));
            Assert.Equal(folder != "PlayerShipOnly", package.Quests.Any(q => q.QuestId == "quest.station-arrival"));
            using var engine = EngineContentLoader.CreateEngineFromScenarioFile(Path.Combine(client, "Settings.json"), path);
            var snapshot = engine.CaptureSnapshot();
            Assert.Equal(id, snapshot.Scenario!.ScenarioId);
            if (folder != "Demo")
            {
                Assert.DoesNotContain(snapshot.Quests, q => q.QuestId == "demo.main");
                Assert.Null(snapshot.ActiveDialogue);
            }
        }
    }
}
