using System.Text.Json;

namespace DeepSpaceSaga.Contracts.Tests;

public sealed class Ep0053Us0011Tk0001Tests
{
    [Fact]
    public void OfferAcceptance()
    {
        string[] types = [StationJobTypes.Passenger, StationJobTypes.Cargo, AuroraOrders.Inspection, AuroraOrders.Base];
        Assert.Equal(4, types.Distinct().Count());
        var command = new AcceptJobOfferCommand("id", 1, "offer");
        Assert.DoesNotContain("Payout", JsonSerializer.Serialize(command));
        Assert.DoesNotContain("Price", JsonSerializer.Serialize(command));
        var legacy = JsonSerializer.Deserialize<StationJobsSnapshot>("{}")!;
        Assert.Equal(0, legacy.Loyalty);
        Assert.IsAssignableFrom<DemoCampaignCommand>(new HandoffCommand("id", 1, "contract", "objective"));
    }
}
