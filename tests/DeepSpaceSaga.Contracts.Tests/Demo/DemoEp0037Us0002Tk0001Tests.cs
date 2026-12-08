using System.Text.Json;
using DeepSpaceSaga.Contracts;

namespace DeepSpaceSaga.Contracts.Tests;

public sealed class DemoEp0037Us0002Tk0001Tests
{
    [Fact]
    public void Payload_RoundTrips()
    {
        var report = new VoyageProfitSnapshot("voyage", [new("wage:day1", "wages", 15)], -7, 15, 8, 60, true, false);
        var copy = JsonSerializer.Deserialize<VoyageProfitSnapshot>(JsonSerializer.Serialize(report))!;
        Assert.Equal(report.VoyageId, copy.VoyageId);
        Assert.Equal(report.Postings.Single(), copy.Postings.Single());
        Assert.Equal((report.CashDelta, report.AccruedCosts, report.Debt, report.Receivables, report.UnknownBasis, report.Estimated),
            (copy.CashDelta, copy.AccruedCosts, copy.Debt, copy.Receivables, copy.UnknownBasis, copy.Estimated));
        var request = new SelectVoyageEstimateCommand("select", 4, "station");
        Assert.Equal(request, JsonSerializer.Deserialize<SelectVoyageEstimateCommand>(JsonSerializer.Serialize(request)));
    }

    [Fact]
    public void LegacyPayload_UsesSafeDefaults()
    {
        Assert.Null(JsonSerializer.Deserialize<DemoCampaignSnapshot>("{}")!.VoyageReadiness);
        Assert.Null(JsonSerializer.Deserialize<VoyageFinanceSnapshot>("{}")!.Profit);
        var option = JsonSerializer.Deserialize<VoyageEstimateOption>("{}")!;
        Assert.Null(option.FuelCostCredits);
        Assert.False(option.CanDepart);
    }

    [Fact]
    public void ReasonCodes_AreStable()
    {
        Assert.Equal("voyage_estimate_not_docked", VoyageProfitReasons.NotDocked);
        Assert.Equal("voyage_estimate_route_unavailable", VoyageProfitReasons.RouteUnavailable);
    }
}
