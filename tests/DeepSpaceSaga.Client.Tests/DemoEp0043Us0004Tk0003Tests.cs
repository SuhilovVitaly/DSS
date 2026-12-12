using System.Text.Json;
using DeepSpaceSaga.Client.UI.Portraits;
using DeepSpaceSaga.Contracts;
using DeepSpaceSaga.Engine;
using DeepSpaceSaga.Engine.Scenario;
using DeepSpaceSaga.Engine.TacticalBattle;

namespace DeepSpaceSaga.Client.Tests;

public class DemoEp0043Us0004Tk0003Tests
{
    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void CapturedPilotPortraitDecodesAfterContinue(bool disabled)
    {
        string root = Path.Combine(TestPaths.Repository, "src/DeepSpaceSaga.Client");
        using var engine = SimulationEngine.CreateFromScenarioFile(Path.Combine(root, "Settings.json"), Path.Combine(root, "Scenarios/Demo/scenario.json"));
        void Choose(string id)
        {
            var node = engine.CaptureSnapshot().ActiveDialogue!;
            engine.ReceiveDialogueCommand(new(node.InstanceId + "/" + node.Revision, DialogueAction.Choose, node.InstanceId, node.Revision, id));
            engine.CaptureSnapshot();
        }
        Choose("continue");
        Choose("sound-alarm");
        Choose("enter-battle");
        var wing = engine.CaptureSnapshot().CarrierOperations!;
        var battle = engine.StartTacticalBattle(new("ambush", 1, "initial") { SourceShipId = wing.ShipId, ExpectedCarrierRevision = wing.Revision, RequireBattleResults = true }).State!;
        var pilotBuilds = battle.Units.Where(u => u.Side == battle.PlayerSide && u.Kind == TacticalUnitKind.Drone)
            .Select(u => u.Build!).ToArray();
        Assert.Equal(4, pilotBuilds.Length);
        Assert.Equal(4, pilotBuilds.Select(build => build.PilotPortraitAssetId).Distinct().Count());
        foreach (var build in pilotBuilds)
        {
            var pilot = Assert.Single(wing.Crew, member => member.Id == build.PilotId);
            Assert.Equal(pilot.PortraitAssetId, build.PilotPortraitAssetId);
            Assert.StartsWith("Images/Persons/W10/Whole/", build.PilotPortraitAssetId);
            Assert.True(PackedPortraitCatalog.ContentImageExists(root, build.PilotPortraitAssetId!), build.PilotPortraitAssetId);
        }
        var enemies = engine.TacticalBattleSessionForTests!.Battle.Drones.Where(drone => drone.Side != battle.PlayerSide).ToArray();
        Assert.Equal(6, enemies.Select(enemy => enemy.PilotPortraitAssetId).Distinct().Count());
        foreach (var enemy in enemies.Skip(1))
            enemy.Status = disabled ? TacticalDroneStatus.Disabled : TacticalDroneStatus.Destroyed;
        Assert.True(engine.DebugDestroyTacticalUnit(new("finish", battle.BattleId, battle.Revision, enemies[0].Id)).Accepted);
        var campaign = engine.CaptureSnapshot().DemoCampaign!;
        Assert.True(engine.ExecuteDemoCampaign(new OpenBattleResultsCommand("open", campaign.Revision, battle.BattleId)).Applied);
        campaign = engine.CaptureSnapshot().DemoCampaign!;
        var source = campaign.Rewards!.Loot!.Objects.First(o => o.Pilot?.Alive == true);
        Assert.True(engine.ExecuteDemoCampaign(new ArrestPilotCommand("arrest", campaign.Revision, battle.BattleId, source.ObjectId)).Applied);
        campaign = engine.CaptureSnapshot().DemoCampaign!;
        Assert.True(engine.ExecuteDemoCampaign(new AcknowledgeBattleResultsCommand("leave", campaign.Revision, battle.BattleId, true)).Applied);
        using var owner = new ScenarioResources(engine.CaptureScenarioResources()!);
        using var selected = owner.UseForTests();
        var first = engine.CaptureSnapshot();
        var buffer = new SnapshotBuffer();
        buffer.Update(first);
        var screen = new DeepSpaceSaga.Client.UI.Screens.Dialogue.DialogueScreen(buffer, null, first.ActiveDialogue!);
        Assert.Equal(source.Pilot!.DisplayName, screen.AddressedPrisoner!.DisplayName);
        Choose("continue");
        var saved = engine.CaptureSaveState();
        engine.LoadScenario(ScenarioLoader.LoadFromJson(ScenarioLoader.Serialize(saved), true, true), true);
        var snapshot = engine.CaptureSnapshot();
        var prisoner = Assert.Single(snapshot.DemoCampaign!.Company!.Prisoners!.Prisoners);
        Assert.Equal(source.Pilot!.PortraitAssetId, prisoner.PortraitAssetId);
        Assert.Equal(prisoner.PortraitAssetId, snapshot.ActiveDialogue!.SpeakerPortraitImage);
        using var portraits = new PrisonerPortraits(root);
        Assert.NotNull(portraits.Get(source.Pilot with { Captured = true }));
    }

    [Theory]
    [InlineData("Russian", "Показать на карте")]
    [InlineData("English", "Show on map")]
    public void InterrogationUsesBothLocalesAndRealSpeaker(string language, string action)
    {
        string root = Path.Combine(TestPaths.Repository, "src/DeepSpaceSaga.Client");
        var nodes = DemoContentProbe.Dialogue("dialogue.demo-opening-interrogation", root).GetProperty("nodes");
        foreach (var node in nodes.EnumerateArray())
            Assert.False(string.IsNullOrWhiteSpace(DemoContentProbe.Text(language, node.GetProperty("textKey").GetString()!, root)));
        var outpost = DemoContentProbe.Find(nodes.EnumerateArray(), "nodeId", "outpost");
        Assert.Equal("Prisoner", outpost.GetProperty("speakerRole").GetString());
        var reveal = Assert.Single(outpost.GetProperty("choices").EnumerateArray());
        Assert.Equal(action, DemoContentProbe.Text(language, reveal.GetProperty("textKey").GetString()!, root));
    }
}
