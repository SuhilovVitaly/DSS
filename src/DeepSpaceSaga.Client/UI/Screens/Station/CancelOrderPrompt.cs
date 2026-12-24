using DeepSpaceSaga.Client.UI.Controls;
using DeepSpaceSaga.Contracts;
using SkiaSharp;

namespace DeepSpaceSaga.Client.UI.Screens.Station;

internal sealed class CancelOrderPrompt
{
    internal JobObligation? Job { get; private set; }
    internal ChapterCancellation? Quote { get; private set; }
    internal bool Open => Quote != null;
    private long _revision;

    internal bool Begin(StationJobsSnapshot board, long revision, JobObligation job)
    {
        Back();
        if (job.Status != StationJobStatuses.Active || board.Cancellations.IsDefaultOrEmpty) return false;
        var quote = board.Cancellations.FirstOrDefault(q => q.ContractId == job.ContractId);
        if (quote == null || !board.Obligations.Contains(job)) return false;
        Job = job;
        Quote = quote;
        _revision = revision;
        return true;
    }

    internal bool Matches(StationJobsSnapshot? board, long? revision) =>
        Quote != null && Job != null && revision == _revision && board != null &&
        !board.Cancellations.IsDefaultOrEmpty && board.Cancellations.Contains(Quote) &&
        !board.Obligations.IsDefaultOrEmpty && board.Obligations.Contains(Job);

    internal void Back()
    {
        Job = null;
        Quote = null;
    }

    internal CancelTransportCommand? Confirm(StationJobsSnapshot? board, long? revision)
    {
        var quote = Quote;
        bool valid = Matches(board, revision);
        Back();
        return valid ? new(Guid.NewGuid().ToString("N"), _revision, quote!.ContractId) { ExpectedCancellation = quote } : null;
    }
}

internal sealed partial class AuroraShopScreen
{
    private void BackToOrders()
    {
        _cancel.Back();
        _buttons.Clear();
    }

    // A fast receipt can expose the list between two clicks. Stay left of all order actions.
    internal static SKRect CancelChoice(float x, float y, bool terminate) =>
        SKRect.Create(x + (terminate ? 406 : 144), y + 412, 244, 54);

    private void DrawCancellation(SKCanvas canvas, float x, float y)
    {
        var job = _cancel.Job!;
        var cost = _cancel.Quote!;
        string T(string key) => L("Alpha.cancel." + key);
        TabletopStyle.Field(canvas, SKRect.Create(x + 90, y + 95, 830, 440));
        void Line(int top, string text, SKColor color) => TripSummary.Print(canvas, text, x + 144, y + top, 720, color);
        Line(162, L("Job." + job.Type) + "  ·  " + Localization.Get(job.Target!.NameKey), TabletopStyle.Ink);
        Line(224, T("debit").Replace("{debit}", cost.Debit.ToString()), TabletopStyle.Gold);
        Line(266, T("debt").Replace("{debt}", cost.AddedDebt.ToString()), TabletopStyle.Gold);
        Line(328, T(cost.ReturnRequired ? "return" : "release"), TabletopStyle.Ink);
        Button(canvas, CancelChoice(x, y, false), T("keep"), BackToOrders);
        Button(canvas, CancelChoice(x, y, true), T("terminate"), () =>
        {
            _buttons.Clear();
            var latest = session.Buffer.Latest?.Snapshot.DemoCampaign;
            var command = _cancel.Confirm(latest?.Transport?.StationJobs, latest?.Revision);
            if (command != null) Submit(command);
            else _message = "Alpha.cancel.changed";
        });
    }
}
