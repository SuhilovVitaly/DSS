using DeepSpaceSaga.Contracts;
using Xunit.Abstractions;

namespace DeepSpaceSaga.Engine.Tests;

internal sealed class AlphaVoyageLedger(SimulationEngine game, ITestOutputHelper output)
{
    private long _receipts, _spent, _previous;
    private int _orders;

    internal void Paid(JobObligation job, long previousDebt)
    {
        var board = ChapterFlow.Board(game);
        var receipt = board.Obligations.Single(x => x.ContractId == job.ContractId).Payment!;
        Assert.Equal(Math.Min(previousDebt, job.Payout), receipt.DebtPaid);
        Assert.Equal(job.Payout, receipt.DebtPaid + receipt.Credited);
        Assert.Equal(previousDebt - receipt.DebtPaid, board.Debt);
        _receipts += receipt.Credited;
        _orders++;
        if (_orders <= 5) Assert.InRange(board.EarnedTokens, 0, 1525);
        Trace($"{job.OfferId} gross={job.Payout} withheld={receipt.DebtPaid} credited={receipt.Credited}");
    }

    internal void Debit(string operation, long amount)
    {
        _spent += amount;
        Trace($"{operation} debit={amount}");
    }

    internal void Trace(string label)
    {
        var s = game.CaptureSnapshot();
        var ship = s.Objects.Single(o => o.ObjectId == s.PlayerShipObjectId);
        var board = s.DemoCampaign!.Transport!.StationJobs!;
        var shop = s.DemoCampaign.Shop!;
        var ledger = game.CaptureSaveState().GameState.DemoCampaign!.Ledger;
        long mass = ledger?.Seals.Sum(x => x.MassKg) ?? 0;
        output.WriteLine(FormattableString.Invariant($"{label} | t={s.GameTimeMs} motion={s.MotionTimeMs} xy={ship.X:F1},{ship.Y:F1} heading={ship.Direction:F1} speed={ship.SpeedKmS:F3} cash={_previous}->{s.PlayerCredits} debt={board.Debt} fuel={shop.FuelKg:F4} food={shop.FoodDays} cargoKg={mass} cabinsFree={shop.FreeCabins} orders={board.CompletedOrders} trips={board.CompletedTrips} visits={ledger?.Visits}"));
        Assert.Equal(_orders, board.CompletedOrders);
        Assert.Equal(_receipts - _spent, s.PlayerCredits);
        _previous = s.PlayerCredits;
    }
}
