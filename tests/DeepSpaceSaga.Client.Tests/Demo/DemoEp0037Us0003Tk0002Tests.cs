using DeepSpaceSaga.Client.UI.Demo;
using DeepSpaceSaga.Client.UI.Screens.Ship;
using DeepSpaceSaga.Contracts;
using DeepSpaceSaga.Engine;
using static DeepSpaceSaga.Client.Tests.Demo.DemoEp0037Us0001Tk0001Tests;

namespace DeepSpaceSaga.Client.Tests.Demo;

public sealed class DemoEp0037Us0003Tk0002Tests
{
    private static (SimulationEngine Engine, ShipScreen Screen, string Drone, ReplacementOffer Offer) Setup(long cash)
    {
        var engine = StartDemo();
        AtDock(engine, Start);
        var save = engine.CaptureSaveState();
        engine.LoadScenario(save with { GameState = save.GameState with { PlayerTokens = cash } }, true);
        var state = engine.CaptureSnapshot();
        var screen = new ShipScreen(ShipViewModel.From(state.CarrierOperations), 0, null,
            campaign: () => engine.CaptureSnapshot().DemoCampaign, carrier: () => engine.CaptureSnapshot().CarrierOperations,
            service: (command, _) => ValueTask.FromResult(engine.ExecuteDemoCampaign(command)));
        var offer = state.DemoCampaign!.Company!.Replacement!.Offers.Single(o => o.Id == "equipment.spear");
        return (engine, screen, offer.Comparisons.First(c => c.After is not null).DroneId, offer);
    }

    [Fact]
    public void UpgradeComparison_ShowsFullCost()
    {
        using var locale = Localization.UseLocaleForTests("English");
        var (engine, _, id, offer) = Setup(5000);
        using (engine)
        {
            var view = offer.Comparisons.Single(c => c.DroneId == id);
            string text = DroneReplacementPresentation.Comparison(view);
            Assert.Contains("Range", text);
            Assert.Contains("Mass", text);
            Assert.True(view.After!.Range > view.Before.Range);
            Assert.True(offer.Total > 0 && offer.Stock > 0);
        }
    }

    [Fact]
    public async Task RejectedUpgrade_LeavesOldEquipment()
    {
        var (engine, screen, id, offer) = Setup(1);
        using (engine)
        {
            var before = engine.CaptureSnapshot().CarrierOperations!.OwnedDrones.Single(d => d.Id == id);
            screen.EquipReplacement(offer, id);
            await screen.PendingService!;
            Assert.Equal(before.WeaponId, engine.CaptureSnapshot().CarrierOperations!.OwnedDrones.Single(d => d.Id == id).WeaponId);
            Assert.Equal(1, engine.PlayerCredits);
            Assert.DoesNotContain("service_", screen.ReplacementStatus);
        }
    }

    [Fact]
    public async Task ConfirmedUpgrade_ChangesVisibleStats()
    {
        using var locale = Localization.UseLocaleForTests("English");
        var (engine, screen, id, offer) = Setup(5000);
        using (engine)
        {
            var predicted = offer.Comparisons.Single(c => c.DroneId == id).After!;
            screen.EquipReplacement(offer, id);
            await screen.PendingService!;
            var snapshot = engine.CaptureSnapshot();
            Assert.Equal(offer.CatalogId, snapshot.CarrierOperations!.OwnedDrones.Single(d => d.Id == id).WeaponId);
            var actual = snapshot.DemoCampaign!.Company!.Replacement!.Offers.Single(o => o.Id == offer.Id).Comparisons.Single(c => c.DroneId == id);
            Assert.Equal(predicted, actual.Before);
            Assert.Null(actual.After);
            Assert.Contains("Installed", screen.ReplacementStatus);
            Assert.Equal(5000 - offer.Total, snapshot.PlayerCredits);
        }
    }
}
