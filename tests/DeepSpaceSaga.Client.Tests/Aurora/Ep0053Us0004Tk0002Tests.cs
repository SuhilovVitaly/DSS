using System.Text.Json;
using DeepSpaceSaga.Engine.Scenario;

namespace DeepSpaceSaga.Client.Tests;

public sealed class Ep0053Us0004Tk0002Tests
{
    [Fact]
    public void CaptainAcceptance()
    {
        var root = TestPaths.ClientOutput;
        var file = ScenarioLoader.LoadFromFile(Path.Combine(root, "Scenarios/AuroraV2/scenario.json"), contentRoot: root);
        var ship = file.GameState.SpaceObjects.Single(o => o.ObjectId == "SPC-0001");
        var captain = ship.Crew!.Single(c => c.CrewId == "CHR-0001");
        Assert.Equal("Marek Havel", captain.DisplayName);
        Assert.Equal(ship.CaptainDisplayName, captain.DisplayName);
        Assert.Equal(ship.CaptainPortraitImage, captain.PortraitAssetId);
        Assert.Equal(64, captain.AccuracySkill);
        Assert.Equal(58, captain.ManeuverabilitySkill);
        Assert.Equal(61, captain.Initiative);
        var original = StarterCarrierManifest.Load(Path.Combine(root, "Data/Ships/demo-starter-carrier.json"));
        Assert.Equal("Dunkan Su", original.Crew![0].DisplayName);
        Assert.Equal(JsonSerializer.Serialize(original.CarrierState), JsonSerializer.Serialize(ship.CarrierState));
    }
}
