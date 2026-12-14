using System.Text.Json;
using DeepSpaceSaga.Contracts;
using DeepSpaceSaga.Engine.Scenario;

namespace DeepSpaceSaga.Engine.Tests;

public sealed class Ep0053Us0011Tk0005Tests
{
    [Fact]
    public void SettlementAcceptance()
    {
        JobObligation job = new("job", "offer", "inspection", "SPC-0002", "", 1, 0, 300, 0, 100, "active", "normal") { LoyaltyDelta = 2 };
        var ledger = new AuroraLedger { Contracts = [job] };
        Assert.Equal(0, SimulationEngine.SettleOrder(ledger, "job", 101).Payment);
        var (closed, payment) = SimulationEngine.SettleOrder(ledger, "job", 100);
        Assert.Equal(300, payment);
        var restored = JsonSerializer.Deserialize<AuroraLedger>(JsonSerializer.Serialize(closed))!;
        Assert.Equal(0, SimulationEngine.SettleOrder(restored, "job", 100).Payment);
        Assert.Equal(2, restored.Contracts.Single(c => c.Status == "completed").LoyaltyDelta);
    }
}
