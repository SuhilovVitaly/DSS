using DeepSpaceSaga.Engine.Content;
using static DeepSpaceSaga.Client.Tests.Demo.DemoEp0037Us0001Tk0001Tests;
namespace DeepSpaceSaga.Client.Tests.Demo;

public sealed class DemoEp0039Us0003Tk0002Tests
{
    [Fact]
    public void CaptainUsesASeparateArmoredLayoutAndOrdinaryEquipment()
    {
        using var engine = StartDemo();
        var encounter = DemoCampaignDefinitions.Load(AppContext.BaseDirectory).Encounters!;
        var captain = encounter.Captain!;
        Assert.Contains(engine.CaptureSnapshot().DemoCampaign!.Start!.Stations, s => s.StationId == captain.StationId);
        Assert.Contains(captain.EscortLayoutId, encounter.DroneLayouts);
        var ordinary = encounter.Profiles.Single(p => p.SignatureTypeId == captain.SignatureTypeId);
        Assert.NotEqual(ordinary.CarrierLayoutId, captain.LayoutId);
        Assert.Equal(10, ordinary.DroneCount);
        Assert.DoesNotContain("AddCredits", File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "Data/Dialogues/demo-finale.json")));
    }
}
