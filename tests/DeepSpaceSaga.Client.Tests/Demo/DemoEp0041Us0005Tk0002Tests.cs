using DeepSpaceSaga.Client.Audio;
using DeepSpaceSaga.Contracts;
using static DeepSpaceSaga.Client.Tests.Demo.DemoEp0037Us0001Tk0001Tests;
namespace DeepSpaceSaga.Client.Tests.Demo;

public sealed class DemoEp0041Us0005Tk0002Tests
{
    [Fact]
    public void SixShotSalvoUsesPresentationTimesAndNeverReplaysOnRepeatedSnapshots()
    {
        using var engine = StartDemo();
        AtDock(engine, Start);
        var carrier = engine.CaptureSnapshot().CarrierOperations!;
        var battle = engine.StartTacticalBattle(new("audio", 1, "initial") { SourceShipId = carrier.ShipId, ExpectedCarrierRevision = carrier.Revision }).State!;
        var target = battle.Units.First(u => u.Side != battle.PlayerSide && u.Kind == TacticalUnitKind.Drone);
        var hit = new TacticalShotSnapshot(battle.Turn, "shooter", target.Id, default, target.Pose, 1, true, 4, false, false, true);
        var salvo = new DeepSpaceSaga.Client.UI.Screens.TacticalBattle.TacticalBattleResults(battle,
            System.Collections.Immutable.ImmutableArray.CreateRange(Enumerable.Repeat(hit, 6)), [], 0);
        var sounds = new List<string>();
        var events = new DemoAudioEvents(sounds.Add);
        events.ObserveSalvo(salvo, 299);
        Assert.Empty(sounds);
        events.ObserveSalvo(salvo, 300);
        events.ObserveSalvo(salvo, 300);
        Assert.Equal(new[] { "battle-fire" }, sounds);
        events.ObserveSalvo(salvo, 300 + (long)Math.Ceiling(salvo.LaunchInterval));
        Assert.Equal(2, sounds.Count(s => s == "battle-fire"));
        Assert.Single(sounds, s => s == "battle-hit");
        Assert.Single(sounds, s => s == "drone-destroyed");
        events.ObserveSalvo(salvo with { Skipped = true }, 2400);
        events.ObserveSalvo(salvo, 2400);
        Assert.Equal(4, sounds.Count);
    }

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
        events.Observe(With(claimable));
        events.Confirm(new("reject", false, "unavailable", 2));
        Assert.Empty(sounds);
        var paid = claimable with { State = BountyPaymentStates.Paid, PaidTokens = 100, PostingId = "receipt" };
        events.Observe(With(paid));
        events.Observe(With(paid));
        events.Reset();
        events.Observe(With(paid));
        Assert.Equal(new[] { "reward-paid" }, sounds);
    }
}
