using DeepSpaceSaga.Client.Audio;
using DeepSpaceSaga.Contracts;
using static DeepSpaceSaga.Client.Tests.Demo.DemoEp0037Us0001Tk0001Tests;
namespace DeepSpaceSaga.Client.Tests.Demo;

public sealed class DemoEp0041Us0005Tk0002Tests
{
    [Fact]
    public void OnlyPaidReceiptsSoundOnceAndLoadStartsSilent()
    {
        using var engine = StartDemo();
        var world = engine.CaptureSnapshot();
        var campaign = world.DemoCampaign!;
        var sounds = new List<string>();
        var events = new DemoAudioEvents(sounds.Add);
        var claimable = new BountyPaymentEntry("order", Start, "group", "battle", BountyPaymentStates.Claimable, 100, 0, null, null, null);
        AuthoritativeSnapshot With(BountyPaymentEntry entry) => world with
        { DemoCampaign = campaign with { Rewards = new() { BountyPayment = new([entry]) } } };
        events.Observe(With(claimable), null);
        events.Confirm(new("reject", false, "unavailable", 2));
        Assert.Empty(sounds);
        var paid = claimable with { State = BountyPaymentStates.Paid, PaidTokens = 100, PostingId = "receipt" };
        events.Observe(With(paid), null);
        events.Observe(With(paid), null);
        events.Reset();
        events.Observe(With(paid), null);
        Assert.Equal(new[] { "reward-paid" }, sounds);
    }
}
