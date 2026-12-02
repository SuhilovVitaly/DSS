using DeepSpaceSaga.Client.UI.Demo;
using DeepSpaceSaga.Contracts;
using static DeepSpaceSaga.Client.Tests.Demo.DemoEp0037Us0001Tk0001Tests;

namespace DeepSpaceSaga.Client.Tests.Demo;

public sealed class DemoEp0040Us0002Tk0002Tests
{
    [Fact]
    public void FuelHintFollowsSelectedDestination()
    {
        using var engine = StartDemo();
        AtDock(engine, Start);
        var world = engine.CaptureSnapshot();
        var shortRoute = new VoyageEstimateOption("near", "Near", 100, 10, 10, 0, true, null);
        var farRoute = shortRoute with { StationId = "far", StationName = "Far Port", CanDepart = false, BlockReason = CommandReasonCodes.InsufficientVoyageFuel };
        var ready = new VoyageReadinessSnapshot("near", 1, 20, 1, 1, null, [shortRoute, farRoute]);
        var campaign = world.DemoCampaign! with { ThreatRoutes = null, VoyageReadiness = ready };
        string warning = string.Format(Localization.Get("Demo.Hints.Threat.fuelAt"), "Far Port");
        Assert.DoesNotContain(warning, ThreatGuidance.Journal(campaign, world, true));
        Assert.Contains(warning, ThreatGuidance.Journal(campaign with { VoyageReadiness = ready with { SelectedStationId = "far" } }, world, true));
    }

    [Theory]
    [InlineData("English")]
    [InlineData("Russian")]
    public void KnownEvasionAndResourceBlockersExplainAvailableActions(string language)
    {
        using var locale = Localization.UseLocaleForTests(language);
        using var engine = StartDemo();
        AtDock(engine, Start);
        var world = engine.CaptureSnapshot();
        var current = world.DemoCampaign!;
        var template = new PirateGroupSnapshot("g", 0, 0, 0, 0, 8000, true, PirateGroupStatuses.LastKnown);
        var escaped = template with { Pursuit = new("g", "contact", PursuitStatuses.Escaped, 200, -2, 8000, "contact_lost") };
        var campaign = current with { Encounters = new() { Groups = [escaped] }, VoyageReadiness = new(null, 0, 0, 0, 0, null, []) };
        var catalog = CampaignHintCatalog.Read("ThreatGuidance");
        Assert.Equal(11, catalog.Steps.Length);
        Assert.False(string.IsNullOrWhiteSpace(ThreatGuidance.Warning()));
        var hints = ThreatGuidance.Journal(campaign, world with { PlayerCredits = 0 }, true).ToArray();
        foreach (string key in new[] { "emptyWing", "fuel", "cabins", "funds", "contact_lost" })
            Assert.Contains(catalog.Text(key), hints);
        Assert.DoesNotContain(catalog.Text("start_safe"), hints);
        Assert.DoesNotContain(hints, line => line.Contains("Demo.", StringComparison.Ordinal));
        Assert.Empty(ThreatGuidance.Journal(campaign, world, false));
    }
}
