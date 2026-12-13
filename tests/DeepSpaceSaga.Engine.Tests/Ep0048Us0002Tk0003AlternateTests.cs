using DeepSpaceSaga.Contracts;
using DeepSpaceSaga.Engine.Content;
using DeepSpaceSaga.Engine.Scenario;
using DeepSpaceSaga.Engine.Tests.Demo;
using DeepSpaceSaga.Engine.TacticalBattle;
using DeepSpaceSaga.Engine.LocalClient;

namespace DeepSpaceSaga.Engine.Tests;

public sealed class Ep0048Us0002Tk0003AlternateTests
{
    [Fact]
    public void VerifyAlternate()
    {
        var root = TestPaths.Repository + "/src/DeepSpaceSaga.Client/";
        string settings = root + "Settings.json", path = root + "Scenarios/Aurora/scenario.json";
        using var e = EngineContentLoader.CreateEngineFromScenarioFile(settings, path);

        var directory = Directory.CreateTempSubdirectory().FullName;
        try
        {
            string a = Path.Combine(directory, "aurora.json"), b = Path.Combine(directory, "old.json"), bad = Path.Combine(directory, "broken.json");
            File.WriteAllText(a, ScenarioLoader.Serialize(e.CaptureSaveState()));
            using var demo = DemoEp0033Us0001Tk0003Tests.Demo();
            var save = demo.CaptureSaveStateForTests(0, SimulationSpeed.Speed0, 0);
            var station = demo.CaptureSnapshotForTests().Objects.Single(x => x.ObjectId == "SPC-0002");
            var world = save.GameState;
            var ship = world.SpaceObjects.Single(x => x.ObjectId == world.PlayerShipObjectId) with { PositionX = station.X, PositionY = station.Y, SpeedMps = 0, IsDocked = true, DockedStationObjectId = station.ObjectId, FirstPortFeeGameTimeMs = 0, NextPortFeeDueGameTimeMs = GameCalendar.DayMs };
            demo.LoadScenario(save with { GameState = world with { DemoCampaign = world.DemoCampaign! with { Opening = null }, DialogueState = null, ScenarioContext = null, SpaceObjects = world.SpaceObjects.Select(o => o.ObjectId == ship.ObjectId ? ship : o).ToArray() } }, true);
            demo.CaptureSnapshotForTests();
            var receipt = demo.ExecuteDemoCampaign(new AcceptJobOfferCommand("pax", 0, "jobs:SPC-0002:0:0"));
            Assert.True(receipt.Applied, receipt.Reason);
            var old = demo.CaptureSaveState();
            Assert.Equal(22, old.SaveFormatVersion);
            File.WriteAllText(b, ScenarioLoader.Serialize(old with { GameState = old.GameState with { ScenarioContext = null } }));
            File.WriteAllText(bad, "{");
            File.SetLastWriteTimeUtc(a, DateTime.UtcNow.AddMinutes(-1));
            var original = File.ReadAllBytes(b);
            Assert.Equal("old", SaveSlotRepository.GetLatestValidSlot(directory, settings)?.SlotId);
            foreach (var file in new[] { a, b, a })
            {
                using var loaded = EngineContentLoader.CreateEngineFromSaveFile(file == a ? root + "Settings.Public.json" : settings, file);
                var snapshot = loaded.CaptureSnapshot();
                Assert.Equal(file == a ? "aurora" : "demo", snapshot.Scenario!.ScenarioId);
                Assert.Equal(file == a ? 1 : 5, snapshot.DemoCampaign!.Start!.Stations.Length);
                if (file == b) Assert.Single(snapshot.DemoCampaign.Transport!.PassengerContracts!.Contracts);
                else Assert.Equal(e.CaptureSnapshot().ActiveDialogue!.TextKey, snapshot.ActiveDialogue!.TextKey);
            }
            Assert.Throws<ScenarioException>(() => EngineContentLoader.CreateEngineFromSaveFile(settings, bad));
            Assert.Equal(original, File.ReadAllBytes(b)); Assert.Equal("aurora", e.CaptureSnapshot().Scenario!.ScenarioId);
        }
        finally { Directory.Delete(directory, true); }
    }
}
