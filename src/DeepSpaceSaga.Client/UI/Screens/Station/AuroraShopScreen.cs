using DeepSpaceSaga.Client.UI.Controls;
using DeepSpaceSaga.Client.UI.Screens.GameSession;
using DeepSpaceSaga.Contracts;
using Silk.NET.Input;
using SkiaSharp;

namespace DeepSpaceSaga.Client.UI.Screens.Station;

internal sealed partial class AuroraShopScreen(GameSessionHandle session, string initial, bool alpha = false) : IScreen
{
    internal static bool Finished(bool alpha, DemoCampaignSnapshot? campaign, bool writing = false) =>
        alpha && !writing && campaign?.WreckScan?.ChapterComplete == true;

    private readonly ChapterStoragePrompt _storage = new();
    internal void CancelDiscard() => _storage.Reset();
    internal bool StorageActive => alpha && (_failed != null || _pending != null && _submitted is ShopCommand or ScanWrecksCommand);

    private string _section = initial;
    private string? _selectedJob;
    private readonly CancelOrderPrompt _cancel = new();
    private readonly List<(SKRect Rect, Action Click)> _buttons = [];
    private SKRect _bounds;
    private SKRect RetryBounds => SKRect.Create(_bounds.Left + 280, _bounds.Top + 518, 450, 44);
    private bool _close, _launch;
    private float _x, _y;

    internal static string? Entry(AuroraOpeningSnapshot? opening) =>
        opening is { Phase: "freeport", FreeportSection: "orders" or "shop" } ? opening.FreeportSection : null;

    private static string L(string key) => Localization.Get("Aurora." + key);
    private void Button(SKCanvas canvas, SKRect bounds, string text, Action click, bool enabled = true)
    {
        if (enabled) _buttons.Add((bounds, click));
        GenericButtonTypeA.Draw(canvas, bounds, ControlText.Ellipsize(text, bounds.Width - 24, MenuStyle.TextButton),
            !enabled ? ButtonState.Disabled : bounds.Contains(_x, _y) ? ButtonState.Hovered : ButtonState.Normal);
    }

    public void Render(SKCanvas canvas, int width, int height)
    {
        _buttons.Clear();
        var snapshot = session.Buffer.Latest?.Snapshot;
        float x = width / 2f - 505, y = height / 2f - 320;
        _bounds = SKRect.Create(x, y, 1010, 640);
        canvas.DrawColor(new SKColor(0, 0, 0, 145));
        TabletopStyle.Panel(canvas, _bounds);
        void Label(int offset, string value, float width = 958) => TabletopStyle.Label(canvas,
            SKRect.Create(x + 26, y + offset, width, 34),
            ControlText.Ellipsize(value, width - 16, MenuStyle.TextStatus), MenuStyle.TextStatus);
        Label(14, $"Aurora   ·   {L(_section)}   ·   {snapshot?.PlayerCredits:N0} ₮");
        var jobs = _section == "orders" ? snapshot?.DemoCampaign?.Transport?.StationJobs : null;
        var next = jobs == null ? null : ChapterAction.Resolve(jobs, _selectedJob);
        var state = snapshot?.DemoCampaign;
        if (state != null) Poll(state);
        if (StorageActive)
        {
            _storage.Draw(canvas, width, height, _submitted is ScanWrecksCommand ? "scan" : "shop",
                ChapterStoragePrompt.Failed(session), _pending != null);
            return;
        }
        if (_cancel.Open)
        {
            if (_cancel.Matches(jobs, state?.Revision))
            {
                DrawCancellation(canvas, x, y);
                return;
            }
            _cancel.Back();
            _message = "Alpha.cancel.changed";
        }
        bool writing = _pending != null && _submitted is ScanWrecksCommand || _failed is ScanWrecksCommand;
        if (_section == "shop" && state?.Shop is { LightCarrier: true } carrier && !writing)
        {
            var reserve = BeaconReserveView.Create(carrier.BeaconRange, Localization.Get);
            TripSummary.Print(canvas, reserve.Values, x + 30, y + 72, 950,
                reserve.Shortfall ? TabletopStyle.Danger : TabletopStyle.Gold);
            TripSummary.Print(canvas, reserve.Note, x + 30, y + 102, 950, TabletopStyle.Ink);
        }
        else if (Finished(alpha, state, writing))
        {
            Label(50, L("Alpha.ending.title") + " · " + L("Alpha.ending.summary"));
            Label(84, L("Alpha.ending.later"));
        }
        else if (alpha && writing)
        {
            Label(50, L(_failed == null ? "Job.pending" : "Wreck.retry"));
        }
        else if (state?.WreckScan is { ChapterComplete: true })
        {
            Label(50, L("Wreck.title"));
            Label(84, L("Wreck.next"));
        }
        else
        {
            string mission = snapshot?.DemoCampaign?.Shop is { LightCarrier: true } ship
                ? L(Route(ship)) : ChapterAction.Text("carrier");
            if (next != null && jobs != null)
            {
                if (_selectedJob != next.Job?.ContractId) _selectedJob = null;
                Label(50, next.Key == "choose" && jobs.DockedStationId == null
                    ? ChapterAction.Text("choose") + " · " + L("Job.port") : next.Instruction(), 638);
                Label(84, next.Key == "handoff" ? ChapterAction.Text("inTime") : mission, 638);
            }
            else
            {
                Label(50, L("goal"));
                Label(84, mission);
            }
            if (_section == "orders" && snapshot?.DemoCampaign?.WreckScan is { ModuleId: not null } scan)
            {
                var command = ScanCommand(scan, snapshot.DemoCampaign.Revision);
                if (scan.Blocker == "distance" && snapshot.DemoCampaign.Survey?.LocalBeacon is { } signal)
                    Button(canvas, SKRect.Create(x + 672, y + 58, 316, 46), ChapterAction.Text("preview") + " · 17b",
                        () => Course(snapshot, new(signal.Id, "beacon", "Aurora.Alpha.journal.beacon", signal.X, signal.Y, scan.RadiusKm)),
                        snapshot.Objects.Any(o => o.ObjectId == snapshot.PlayerShipObjectId && !o.IsDocked && !o.IsDestroyed));
                else
                    Button(canvas, SKRect.Create(x + 672, y + 58, 316, 46),
                        $"{L("Wreck.scan")} · {scan.RadiusKm:0.#} {L("Job.km")}", () => Submit(command!),
                        command != null && _pending == null);
            }
        }
        Button(canvas, SKRect.Create(x + 24, y + 570, 300, 46), L("orders"), () => Switch("orders"));
        Button(canvas, SKRect.Create(x + 354, y + 570, 300, 46), L("shop"), () => Switch("shop"),
            snapshot?.Objects.Any(o => o.ObjectId == snapshot.PlayerShipObjectId && o.IsDocked) == true);
        Button(canvas, SKRect.Create(x + 684, y + 570, 300, 46), L("back"), () => _close = true);
        if (snapshot?.DemoCampaign is not { } campaign) return;
        if (_section == "buyer" && campaign.Shop?.Invitation == null) Switch("shop");
        if (_section == "buyer" && campaign.Shop is { Invitation: { } invitation } store)
            DrawBuyer(canvas, store, invitation, x, y);
        else if (jobs != null && next != null)
            DrawOrders(canvas, snapshot, jobs, next, x, y);
        else if (_section == "shop" && campaign.Shop is { } shop) DrawStore(canvas, shop, x, y);
        else Label(286, L("empty"));
        if (_failed != null)
            Button(canvas, RetryBounds, L(_failed is ScanWrecksCommand ? "Wreck.retry" : "Store.retry"), () => Submit(_failed));
        else if (_pending != null) Label(528, L("Job.pending"));
        else if (Finished(alpha, state) && next != null)
            Label(528, _message == null ? next.Instruction() : $"{L(_message)} · {next.Instruction()}");
        else if (_message != null) Label(528, L(_message));
    }

    public ScreenEvent OnMouseDown(float x, float y, MouseButton button)
    {
        if (button != MouseButton.Left || _pending != null) return ScreenEvent.None;
        if (_failed != null)
        {
            if (alpha) return _storage.Click(x, y, ChapterStoragePrompt.Failed(session), () => Submit(_failed));
            if (RetryBounds.Contains(x, y)) Submit(_failed);
            return ScreenEvent.None;
        }
        if (!_bounds.Contains(x, y)) return _cancel.Open ? ScreenEvent.None : ScreenEvent.CloseContracts;
        var click = _buttons.FirstOrDefault(b => b.Rect.Contains(x, y)).Click;
        // No handler from this layout may act on a new selection before the next frame.
        if (click != null)
        {
            _buttons.Clear();
            click();
        }
        if (_launch) { _launch = false; return ScreenEvent.OpenTacticalBattle; }
        return _close ? ScreenEvent.CloseContracts : ScreenEvent.None;
    }

    public bool OnMouseMove(float x, float y) { _x = x; _y = y; return true; }
    public ScreenEvent OnMouseWheel(float x, float y, float delta)
    {
        if (!StorageActive && !_cancel.Open) _scroll = Math.Max(0, _scroll - Math.Sign(delta));
        return ScreenEvent.None;
    }
    public ScreenEvent OnKeyDown(Key key)
    {
        if (StorageActive && key == Key.Escape && _storage.Confirming) _storage.Back();
        if (key != Key.Escape || _pending != null || _failed != null) return ScreenEvent.None;
        if (!_cancel.Open) return ScreenEvent.CloseContracts;
        BackToOrders();
        return ScreenEvent.None;
    }
    public void OnActivated() { }
    public void OnDeactivated() { }

    private DemoCampaignCommand? _failed, _submitted;
    private Task<DemoCampaignResponse>? _pending;
    private string? _message;
    private int _scroll;

    internal bool Writing => _pending != null;
    internal string? Message => _message;
    internal void Poll(DemoCampaignSnapshot campaign)
    {
        if (_pending is not { IsCompleted: true } task) return;
        if (task.IsCompletedSuccessfully && task.Result.Applied && campaign.Revision < task.Result.Revision) return;
        _message = task.IsCompletedSuccessfully && task.Result.Applied ? "Job.sent" : "Job.failure";
        if (alpha && task.IsCompletedSuccessfully && _submitted is ShopCommand or ScanWrecksCommand)
            _message = task.Result.Applied ? "Alpha.storage.durable" : "Alpha.storage.rejected";
        if (task.IsCompletedSuccessfully && task.Result.Applied && _submitted is ShopCommand { Action: ShopAction.Exchange })
            _message = "Store.saved";
        if (_submitted is ScanWrecksCommand && task.IsCompletedSuccessfully && task.Result.Applied &&
            Finished(alpha, campaign))
            _message = "Alpha.ending.saved";
        if (_submitted is CancelTransportCommand && task.IsCompletedSuccessfully &&
            task.Result.Reason is "quote_changed" or DemoCampaignReasons.StaleRevision or "missing_order")
            _message = "Alpha.cancel.changed";
        if (task.IsCompletedSuccessfully && task.Result.Reason == "occupied") _message = "Store.occupied";
        if (!task.IsCompletedSuccessfully || _submitted is ShopCommand or ScanWrecksCommand &&
            GameSessionHandle.NeedsCheckpointRetry(task)) _failed = _submitted;
        _ = task.Exception;
        _pending = null;
    }

    internal void Submit(DemoCampaignCommand command)
    {
        if (_pending != null || _failed != null && _failed != command) return;
        _message = null;
        _storage.Reset();
        _submitted = command;
        _failed = null;
        _pending = session.ExecuteDemoCampaignAsync(command).AsTask();
    }

    private static string Id() => Guid.NewGuid().ToString("N");
    internal static bool Acceptable(JobOffer offer, StationJobsSnapshot board) =>
        offer.Reason == null && StationJobReasons.AcceptBlocker(board, offer.Id) == null;

    internal static FlightRequest JournalPoint(double x, double y) =>
        new(FlightModes.Route, Points: [new(x, y)], FinalMode: FlightFinal.Stop);

    private void Course(AuthoritativeSnapshot snapshot, AuroraTarget target, string? contractId = null)
    {
        if (snapshot.PlayerShipObjectId is not { } ship || _close) return;
        session.JournalCourse = new(snapshot.WorldRevision, ship, target, contractId);
        _close = true;
    }

    internal static bool CanInspect(JobObligation job) =>
        job is { Type: "inspection", Status: "active", Reason: null, Target.Kind: "point" };

    internal static bool CanDeliver(JobObligation job) =>
        job.Status == "active" && job.Type is "passenger" or "cargo" && job.ContactAtMs != null;

    internal static string PaymentText(JobObligation job) =>
        job.Payment is { DebtPaid: > 0 } receipt
            ? $"+{receipt.Credited} ₮ ({job.Payout} − {receipt.DebtPaid} {L("Job.withheld")})"
            : $"+{job.Payout} ₮";

    internal static string OfferBudget(StationJobsSnapshot board, RouteBudget cost, Func<string, string> translate)
    {
        string T(string key) => translate("Aurora." + key);
        return T("Alpha.trip.alone") + " · " + (cost.UnavailableReason is { } risk ? T("Job." + risk) + " · " : "") +
            $"{T("Job.round")} {cost.RoundTripKm:0.#} {T("Job.km")} · {cost.FuelKg:0.#} {T("Job.kg")} · " +
            $"{T("Job.cost")} {cost.RefillTokens} ₮ · {T(board.Debt > 0 ? "Job.beforeDebt" : "Job.net")} {cost.NetTokens} ₮";
    }

    private void DrawOrders(SKCanvas canvas, AuthoritativeSnapshot snapshot, StationJobsSnapshot board, ChapterAction next, float x, float y)
    {
        long revision = snapshot.DemoCampaign!.Revision;
        int row = 0;
        int count = board.Obligations.Length + board.Offers.Length;
        var summary = TripSummary.Lines(board, Localization.Get);
        bool warning = board.TripEstimate?.Reason != null;
        if (summary.Length == 0 && snapshot.DemoCampaign.Shop is { LightCarrier: true } carrier)
        {
            var reserve = BeaconReserveView.Create(carrier.BeaconRange, Localization.Get);
            summary = [reserve.Values, reserve.Note];
            warning = reserve.Shortfall;
        }
        int visible = TripSummary.Rows(summary.Length);
        _scroll = Math.Clamp(_scroll, 0, Math.Max(0, count - visible));
        for (int i = 0; i < summary.Length; i++)
            TripSummary.Print(canvas, summary[i], x + 26, y + 172 + i * 22, 956,
                i == 0 && warning ? TabletopStyle.Danger : TabletopStyle.Gold);
        TabletopStyle.Label(canvas, SKRect.Create(x + 25, y + 122, 960, 30),
            next.Totals(board) + $"   ·   {L("Job.free")} {board.FreeHoldKg} {L("Job.kg")} · {snapshot.DemoCampaign.Transport?.PassengerCapacity?.FreeCabins} {L("Job.seats")}" +
            $" · {L("Job.debt")} {board.Debt} ₮ · {L("Job.loyalty")} {board.Loyalty}  ·  {Math.Min(count, _scroll + 1)}–{Math.Min(_scroll + visible, count)} / {count}", MenuStyle.TextStatus);
        void Row(string text, string action, Action click, bool enabled, JobObligation? active = null, string? budget = null)
        {
            int index = row++ - _scroll;
            if (index < 0 || index >= visible) return;
            float top = y + 160 + (7 - visible + index) * 52;
            if (active != null)
            {
                _buttons.Add((SKRect.Create(x + 20, top, 665, 42), () => _selectedJob = active.ContractId));
                if (active.ContractId == next.Job?.ContractId)
                {
                    using var accent = new SKPaint { Color = new SKColor(255, 211, 128) };
                    canvas.DrawRect(SKRect.Create(x + 17, top + 2, 3, 38), accent);
                }
            }
            TabletopStyle.Label(canvas, SKRect.Create(x + 20, top, active == null ? 700 : 665, budget == null ? 42 : 23),
                ControlText.Ellipsize(text, active == null ? 684 : 649, MenuStyle.TextStatus), MenuStyle.TextStatus);
            if (budget != null)
            {
                TripSummary.Print(canvas, budget, x + 26, top + 43, active == null ? 684 : 649, MenuStyle.ColorText);
            }
            Button(canvas, SKRect.Create(x + (active == null ? 725 : 690), top, active == null ? 260 : 143, 42), action, click, enabled && _pending == null);
            if (active != null)
                Button(canvas, SKRect.Create(x + 838, top, 147, 42), L("Alpha.cancel.terminate"), () =>
                {
                    _message = _cancel.Begin(board, revision, active) ? null : "Alpha.cancel.unavailable";
                    _buttons.Clear();
                }, _pending == null);
        }
        string Detail(string type, AuroraTarget target, long tokens, int loyalty, long duration) =>
            $"{L("Job." + type)} · {Localization.Get(target.NameKey)} · {duration / 3600000d:0.#} {L("Job.hours")} · {tokens} ₮ · +{loyalty}";
        foreach (var job in board.Obligations.Where(j => j.Status == "active"))
        {
            var target = job.Target!;
            string text = Detail(job.Type, target, job.Payout, job.LoyaltyDelta, ChapterAction.Remaining(job, board));
            if (job.MassKg > 0) text += $" · {job.MassKg} {L("Job.kg")}";
            if (job.Reason != null) text = L("Job." + job.Reason) + " · " + text;
            if (CanLaunch(job))
                Row(text, L("Job.launch"), () => _launch = true, true, job);
            else if (CanInspect(job))
                Row(text, L("Job.inspect"), () => Submit(new InspectPointCommand(Id(), revision, job.ContractId, target.Id)), true, job);
            else if (CanDeliver(job))
                Row($"{L("Job." + job.Type)} · {Localization.Get(target.NameKey)} · {job.Payout} ₮",
                    L("Job.handoff"), () => Submit(new HandoffCommand(Id(), revision, job.ContractId, target.Id)),
                    true, job, ChapterAction.Text("inTime"));
            else Row(text, ChapterAction.Text("preview"), () => Course(snapshot, target, job.ContractId),
                board.DockedStationId == null && job.Reason is null or "distance", job);
        }
        foreach (var offer in board.Offers)
        {
            string line = Detail(offer.Type, offer.Target!, offer.Payout, offer.LoyaltyDelta, offer.DeadlineDurationMs);
            string? budget = offer.Budget is { } cost ? OfferBudget(board, cost, Localization.Get) : null;
            Row($"{line} · {offer.RouteDistanceKm} {L("Job.km")}", L("Job." + (offer.Reason ?? "accept")),
                () => Submit(new AcceptJobOfferCommand(Id(), revision, offer.Id)), Acceptable(offer, board), budget: budget);
        }
        foreach (var job in board.Obligations.Reverse().Where(j => j.Status != "active"))
            Row(Localization.Get(job.Target!.NameKey) + " · " + L("Job." + job.Type) +
                (job.Status == "completed" ? $" · {PaymentText(job)} · +{job.LoyaltyDelta}" : " · 0 ₮"),
                L("Job." + (job.ReturnRequired ? "return" : job.Status)), () => { }, false);
    }

    private string? _item;
    private int _platform;
    private int _quantity = 1;
    private ShopCommand? _quote;

    private void Switch(string section)
    {
        _scroll = 0;
        _item = _message = null;
        _quote = null;
        _section = section;
    }

    internal static ShopAction ActionFor(ShopOffer offer, AuroraSlot? slot) => offer.Category switch
    {
        "hull" => ShopAction.Exchange,
        "fuel" or "food" => ShopAction.Refill,
        "drone" => ShopAction.BuyDrone,
        "hire" => ShopAction.Hire,
        _ => slot?.ItemId == null ? ShopAction.Install : slot.ItemId == offer.Id ? ShopAction.Remove : ShopAction.Replace
    };

    private void DrawStore(SKCanvas canvas, AuroraShop shop, float x, float y)
    {
        string S(string key) => L("Store." + key);
        void Info(int top, string label) => TabletopStyle.Label(canvas, SKRect.Create(x + 26, y + top, 958, 36),
            ControlText.Ellipsize(label, 936, MenuStyle.TextStatus), MenuStyle.TextStatus);
        Info(119, $"{S("fuel")} {shop.FuelKg:0.##}/{shop.TankKg}   ·   {S("food")} {shop.FoodDays}/{shop.FoodCapacity}   ·   {shop.FreeHoldKg} {L("Job.kg")}   ·   {S("seats")} {shop.FreeCabins}");
        string K(string key) => L("Alpha.kit." + key);
        if (_quote != null && !ChapterStoreView.Current(shop, _quote))
        {
            _quote = null;
            _message = "Store.stale";
        }
        var offers = ChapterStoreView.Catalog(shop, alpha);
        if (offers.FirstOrDefault(i => i.Id == _item) is not { } item)
        {
            _item = null;
            var summary = ChapterStoreView.Lines(shop, Localization.Get);
            for (int i = 0; i < summary.Length; i++)
                TripSummary.Print(canvas, summary[i], x + 26, y + 168 + i * 20, 956, i < 2 ? TabletopStyle.Gold : TabletopStyle.Ink);
            for (int i = 0; i < offers.Length; i++)
            {
                var offer = offers[i];
                string price = alpha && ChapterStoreView.Restricted(offer)
                    ? S("owned") : $"{offer.Due} ₮";
                string text = $"{Localization.Get(offer.NameKey)} · {price}";
                if (offer.Category is "drone" or "hire") text = K("extra") + " · " + text;
                Button(canvas, SKRect.Create(x + 24 + i % 2 * 486, y + 238 + i / 2 * 40, 476, 36), text,
                    () => { _item = offer.Id; _quantity = 1; _message = null; _quote = null; });
            }
            return;
        }
        Info(168, $"{Localization.Get(item.NameKey)}   ·   {S("stock")} {item.Stock}   ·   {S("stored")} {item.Stored}");
        var mounts = shop.Slots.Where(s => s.Kind == AuroraSlotKind.Equipment).ToArray();
        var selected = mounts.ElementAtOrDefault(_platform);
        var action = ActionFor(item, selected);
        bool remove = action == ShopAction.Remove;
        long money = session.Buffer.Latest?.Snapshot.PlayerCredits ?? 0;
        int limit = action == ShopAction.Refill ? RefillLimit(shop, item, money) : 1;
        _quantity = Math.Clamp(_quantity, 1, Math.Max(limit, 1));
        long due = remove ? 0 : item.Due * _quantity;
        string? slotId = action is ShopAction.Install or ShopAction.Remove or ShopAction.Replace ? selected?.Id : null;
        if (_quote != null && !ChapterStoreView.Matches(_quote, item.Id, action, slotId, _quantity))
        {
            _quote = null;
            _message = "Store.stale";
        }
        Info(209, $"{S("price")} {item.Price} ₮   ·   {S("trade")} {item.TradeIn} ₮   ·   {S("due")} {due} ₮");
        if (action == ShopAction.Refill)
        {
            Info(258, $"{S("quantity")} {_quantity} / {limit}   ·   {S("net")} {money - due} ₮");
            int index = 0;
            foreach (int change in new[] { -10, -1, 1, 10 })
                Button(canvas, SKRect.Create(x + 44 + 235 * index++, y + 307, 210, 44), change.ToString("+0;-0"),
                    () => { _quantity = Math.Clamp(_quantity + change, 1, limit); _quote = null; },
                    limit > 0 && (change > 0 ? _quantity < limit : _quantity > 1) && _pending == null);
        }
        else if (item.Category == "hull") Info(258, S("kitInfo"));
        else if (item.Category is "hire" or "drone" && shop.LightCarrier)
        {
            var crew = session.Buffer.Latest?.Snapshot.CarrierOperations?.Crew ?? [];
            string Describe(AuroraSlot bay)
            {
                var name = crew.FirstOrDefault(p => p.Id == bay.PilotId)?.DisplayName;
                return S(bay.Id) + " · " + S(bay.ItemId ?? "free") + (bay.ItemId == null ? "" :
                    " · " + (name ?? S("noPilot")) + (bay.PilotId != null && !bay.Operational ? " !" : ""));
            }
            Info(250, string.Join("     ", shop.Slots.Where(s => s.Kind == AuroraSlotKind.Drone).Select(Describe)));
            Info(294, item.Category == "hire" ? $"Alma Castaneda   ·   {S("wage")} {shop.DailyWage} ₮" : S("pilotHint"));
            if (item.Category == "drone" && NeedsPilot(shop))
                Button(canvas, SKRect.Create(x + 660, y + 339, 300, 50), S("hire"),
                    () => { _item = "pilot"; _quote = null; }, _pending == null);
        }
        else if (mounts.Length == 2)
        {
            for (int i = 0; i < 2; i++)
            {
                int index = i;
                var slot = mounts[i];
                string text = S(slot.Id) + " · " + S(slot.ItemId ?? "free") + (slot.Operational ? "" : " · " + S("fault"));
                Button(canvas, SKRect.Create(x + 24 + i * 486, y + 264, 476, 44), (_platform == i ? "✓ " : "") + text,
                    () => { _platform = index; _quote = null; });
            }
            if (item.Id != "optical") Info(314, string.Join("     ", shop.Slots.Where(s => s.Kind == AuroraSlotKind.Drone)
                .Select(s => S(s.Id) + " · " + S(s.ItemId ?? "free"))));
        }
        bool ownedOnly = alpha && !ChapterStoreView.Allowed(item, action);
        string? blocker = remove ? null : ownedOnly ? "owned" : item.Blocker;
        if (blocker != null) Info(360, S(blocker));
        string outgoing = (remove || action == ShopAction.Replace) && selected?.ItemId is { } old
            ? K("removed").Replace("{item}", S(old)) + "  ·  " : "";
        if (action != ShopAction.Refill)
            TripSummary.Print(canvas, $"{outgoing}{S("net")} {money - due} ₮", x + 30, y + 421, 940, TabletopStyle.Gold);
        if (item.Id == "optical")
            TripSummary.Print(canvas, K("optical"), x + 30, y + 340, 940, TabletopStyle.Ink);
        TripSummary.Print(canvas, K("reserves"), x + 30, y + 511, 940, TabletopStyle.Ink);
        string verb = action switch
        {
            ShopAction.BuyDrone => "buy",
            _ => action.ToString().ToLowerInvariant()
        };
        bool confirming = _quote != null;
        Button(canvas, SKRect.Create(x + (confirming ? 540 : 70), y + 438, 400, 52), S(_quote == null ? "return" : "cancel"),
            () => { if (_quote == null) _item = null; _quote = null; });
        Button(canvas, SKRect.Create(x + (confirming ? 70 : 540), y + 438, 400, 52), S(_quote == null ? verb : "confirm") + $" · {due} ₮",
            () =>
            {
                if (_quote == null)
                    _quote = new(Id(), shop.Revision, shop.VisitId, item.Id, action, slotId, _quantity);
                else if (ChapterStoreView.Current(session.Buffer.Latest?.Snapshot.DemoCampaign?.Shop, _quote))
                {
                    Submit(_quote);
                    _quote = null;
                    _item = null;
                }
                else { _quote = null; _message = "Store.stale"; }
            }, blocker == null && limit > 0 && _pending == null);
    }

    private void DrawBuyer(SKCanvas canvas, AuroraShop shop, BuyerInvitation buyer, float x, float y)
    {
        string key = buyer.DialogueId;
        var hull = shop.Offers.Single(i => i.Category == "hull");
        using var image = ScenarioResources.Current?.Copy(key == "buyers" ? "asset:buyer" : "asset:collector");
        if (image != null)
            canvas.DrawBitmap(image, SKRect.Create(x + 36, y + 146, 220, 260).AspectFit(new(image.Width, image.Height)));
        TabletopStyle.Label(canvas, SKRect.Create(x + 280, y + 144, 680, 42), L(key + ".name"), MenuStyle.TextButton);
        int row = 0;
        foreach (var line in ControlText.Wrap(L(key + ".offer"), 660, MenuStyle.TextStatus))
            TabletopStyle.Label(canvas, SKRect.Create(x + 280, y + 200 + 32 * row++, 680, 32), line, MenuStyle.TextStatus);
        TabletopStyle.Label(canvas, SKRect.Create(x + 280, y + 382, 680, 40),
            $"{L("Store.trade")} {hull.TradeIn} ₮   ·   {L("Store.due")} {hull.Due} ₮", MenuStyle.TextStatus);
        Button(canvas, SKRect.Create(x + 50, y + 450, 440, 48), L(key + ".offer.later"),
            () => Submit(new ShopCommand(Id(), shop.Revision, shop.VisitId, buyer.Id, ShopAction.Defer)), _pending == null);
        Button(canvas, SKRect.Create(x + 520, y + 450, 440, 48), L(key + ".offer.quote"),
            () => { Switch("shop"); _item = hull.Id; }, _pending == null);
    }

    internal static string Route(AuroraShop shop) =>
        shop.Slots.Any(s => s is { Kind: AuroraSlotKind.Equipment, ItemId: "wreck", Operational: true })
            ? "Store.route" : "Store.needed";

    internal static bool NeedsPilot(AuroraShop shop) =>
        shop.Slots.Any(s => s is { Kind: AuroraSlotKind.Drone, ItemId: not null, PilotId: null });

    internal static bool CanLaunch(JobObligation job) =>
        job is { Type: "base", Status: "active", ObjectiveId: "AR-BASE", Reason: null };

    internal static ScanWrecksCommand? ScanCommand(WreckScan state, long revision) =>
        state is { ChapterComplete: false, Blocker: null, ModuleId: { } module }
            ? new(Id(), revision, state.BeaconId, module) : null;

    internal static int RefillLimit(AuroraShop shop, ShopOffer offer, long money)
    {
        int room = offer.Category == "fuel" ? shop.TankKg - (int)decimal.Ceiling(shop.FuelKg) : shop.FoodCapacity - shop.FoodDays;
        return (int)Math.Max(0, Math.Min(Math.Min(room, offer.Stock), money / offer.Price));
    }
}
