using DeepSpaceSaga.Contracts;
using DeepSpaceSaga.Engine;
using DeepSpaceSaga.Engine.Content;
using static DeepSpaceSaga.Client.Tests.Demo.DemoEp0037Us0001Tk0001Tests;

namespace DeepSpaceSaga.Client.Tests.Demo;

public sealed class DemoEp0037Us0003Tk0001Tests
{
    private static void FundEquipFixture(SimulationEngine engine)
    {
        AtDock(engine, Start);
        var save = engine.CaptureSaveState();
        engine.LoadScenario(save with { GameState = save.GameState with { PlayerTokens = 5000 } }, true);
    }

    [Fact]
    public void Upgrade_UsesCompatibleCatalogIds()
    {
        using var engine = StartDemo();
        FundEquipFixture(engine);
        var definitions = DemoCampaignDefinitions.Load(AppContext.BaseDirectory);
        var ids = definitions.Services!.UpgradeOffers.Select(o => o.CatalogId).ToArray();
        Assert.Equal(new[] { "gun.spear.t1", "plate.heavy", "shield.t1" }, ids);
        var ship = engine.CaptureSnapshot().CarrierOperations!.OwnedDrones.First(d => d.ShieldCount == d.ShieldSlots);
        var state = engine.CaptureSnapshot().DemoCampaign!;
        var denied = engine.ExecuteDemoCampaign(new EquipDroneCommand("full-shields", state.Revision, ship.Id, "equipment.shield"));
        Assert.False(denied.Applied);
        Assert.Equal(5000, engine.PlayerCredits);
        var save = engine.CaptureSaveState();
        var carrier = save.GameState.SpaceObjects.Single(o => o.ObjectId == Ship);
        var refit = carrier.CarrierState! with
        {
            OwnedDrones = carrier.CarrierState!.OwnedDrones!
            .Select(d => d.DroneId == ship.Id ? d with { ShieldCount = d.ShieldCount - 1, ShieldId = d.ShieldCount == 1 ? null : d.ShieldId } : d).ToArray()
        };
        engine.LoadScenario(save with
        {
            GameState = save.GameState with
            {
                SpaceObjects = save.GameState.SpaceObjects
            .Select(o => o.ObjectId == Ship ? o with { CarrierState = refit } : o).ToArray()
            }
        }, true);
        Assert.True(engine.ExecuteDemoCampaign(new EquipDroneCommand("replace-shield", state.Revision, ship.Id, "equipment.shield")).Applied);
        var after = engine.CaptureSnapshot().CarrierOperations!.OwnedDrones.Single(d => d.Id == ship.Id);
        Assert.Equal(ship.ShieldSlots, after.ShieldCount);
        Assert.Equal(ship.AmmoCurrent, after.AmmoCurrent);
    }

    [Fact]
    public void FirstUpgrade_IsAffordableInBaseline()
    {
        using var engine = StartDemo();
        AtDock(engine, Start);
        var quote = engine.CaptureSnapshot().DemoCampaign!.Company!.Replacement!.Offers.Single(o => o.Id == "equipment.spear");
        Assert.True(quote.Total > engine.PlayerCredits);
        ulong sequence = 0;
        for (int route = 0; route < 3 && engine.PlayerCredits < quote.Total + 100; route++)
        {
            Execute(engine, Quote(engine, TradeCommandTypes.Buy, Alloy, 24), ++sequence);
            AtDock(engine, Mining);
            Execute(engine, Quote(engine, TradeCommandTypes.Sell, Alloy, 24), ++sequence);
            AtDock(engine, Start);
        }
        Assert.True(engine.PlayerCredits >= quote.Total + 100, $"available {engine.PlayerCredits}, price {quote.Total}");
    }

    [Fact]
    public void Resale_DoesNotCreateFreeTokens()
    {
        using var engine = StartDemo();
        FundEquipFixture(engine);
        var before = engine.CaptureSnapshot();
        var offer = before.DemoCampaign!.Company!.Replacement!.Offers.Single(o => o.Id == "equipment.spear");
        string id = before.CarrierOperations!.OwnedDrones.First(d => d.WeaponId != offer.CatalogId).Id;
        var purchase = new EquipDroneCommand("equip-once", before.DemoCampaign.Revision, id, offer.Id);
        var applied = engine.ExecuteDemoCampaign(purchase);
        Assert.True(applied.Applied);
        Assert.True(engine.ExecuteDemoCampaign(purchase).Applied);
        Assert.False(engine.ExecuteDemoCampaign(new EquipDroneCommand("identical", applied.Revision, id, offer.Id)).Applied);
        Assert.Equal(before.PlayerCredits - offer.Total, engine.PlayerCredits);
        Assert.Equal(offer.Stock - 1, engine.CaptureSnapshot().DemoCampaign!.Company!.Replacement!.Offers.Single(o => o.Id == offer.Id).Stock);
    }
}
