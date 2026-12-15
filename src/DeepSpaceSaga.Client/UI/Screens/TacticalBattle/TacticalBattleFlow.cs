using System.Collections.Immutable;
using DeepSpaceSaga.Client.UI.Controls;
using DeepSpaceSaga.Contracts;
using Silk.NET.Input;
using SkiaSharp;

namespace DeepSpaceSaga.Client.UI.Screens.TacticalBattle;

/// <summary>One modal lifetime; all combat facts come from the session connection.</summary>
public sealed class TacticalBattleFlow(GameSessionHandle session)
{
    private TacticalBattleOptions? _options;
    private sealed record BattleObservation(TacticalBattleSnapshot State, TacticalBattleSnapshot Presentation);
    private BattleObservation? _observed;
    private string _error = "";
    private int _pending;
    private string? _pendingCheckpointBattleId;
    private CancellationTokenSource? _optionsCancellation;
    public GameSessionHandle Session { get; } = session;
    public TacticalBattleOptions? Options => Volatile.Read(ref _options);
    public TacticalBattleSnapshot? State => Volatile.Read(ref _observed)?.State;
    internal TacticalBattleSnapshot? PresentationState => Volatile.Read(ref _observed)?.Presentation;
    public string Error => Volatile.Read(ref _error);
    public bool Pending => Volatile.Read(ref _pending) != 0;
    /// <summary>
    /// The engine settled the battle, but the campaign-continuation write failed. The battle modal
    /// must stay open (navigation would silently lose the result); the next exit retries only the
    /// storage phase through the LocalClient's cached accepted receipt.
    /// </summary>
    public bool CheckpointPending => Volatile.Read(ref _pendingCheckpointBattleId) is not null;
    public Task? OptionsTask { get; private set; }
    public StartTacticalBattleRequest? LastStart { get; private set; }
    /// <summary>Client-only tutorial mode: mid-battle exit leads to the main menu and a finished battle only returns to the map.</summary>
    public bool IsTutorial { get; init; }
    public bool IsOpeningAmbush { get; init; }
    internal bool RequireBattleResults { get; init; }
    internal bool RestoreResultsModal { get; set; }
    public WorldEncounterSnapshot? CampaignEncounter { get; init; }
    public bool IsBaseOrder { get; init; }
    public bool IsCampaign => IsBaseOrder || CampaignEncounter is not null;
    internal bool ConfirmLootDiscard { get; set; }
    private FinishBattleLootCommand? _pendingLootFinish;
    private DemoCampaignCommand? _pendingResultsCommand;
    internal DemoCampaignResponse? OpenedResultsReceipt { get; private set; }
    internal bool ResultsCloseCheckpointPending => Volatile.Read(ref _pendingResultsCommand) is AcknowledgeBattleResultsCommand;
    internal bool AdoptRecoveredEncounter(TacticalBattleSnapshot state)
    {
        if (CampaignEncounter?.Binding.BattleId != state.BattleId &&
            !(RequireBattleResults && state.Phase == TacticalBattlePhase.Over && Session.DemoCampaign?.BattleResults?.BattleId == state.BattleId))
            return false;
        Volatile.Write(ref _observed, new(state, state));
        return true;
    }
    internal bool AdoptRecoveredLoot(TacticalBattleSnapshot state)
    {
        if (state.Phase != TacticalBattlePhase.Over ||
            Session.DemoCampaign?.Rewards?.Loot is not { Phase: LootPhases.Open } loot || loot.BattleId != state.BattleId)
            return false;
        Volatile.Write(ref _observed, new(state, state));
        return true;
    }
    public async Task<bool> StartEncounterAsync()
    {
        if (CampaignEncounter is null || Interlocked.CompareExchange(ref _pending, 1, 0) != 0) return false;
        try
        {
            if (await Session.GetTacticalBattleStateAsync() is { } recovered && AdoptRecoveredEncounter(recovered)) return true;
            var current = Session.DemoCampaign;
            var response = await Session.ExecuteDemoCampaignAsync(new BeginEncounterBattleCommand(
                NewIdentity("encounter"), current?.Revision ?? 0, CampaignEncounter.Binding.EncounterId)
            { RequireBattleResults = RequireBattleResults });
            var state = await Session.GetTacticalBattleStateAsync();
            if (state is not null && state.BattleId == CampaignEncounter.Binding.BattleId)
            {
                Volatile.Write(ref _observed, new(state, state));
                Volatile.Write(ref _error, "");
                return true;
            }
            string key = "Demo.Encounter." + response.Reason;
            string reason = Localization.Get(key);
            if (reason == key) reason = Localization.Get("Demo.Encounter.Unavailable");
            Volatile.Write(ref _error, string.Format(Localization.Get("Demo.Encounter.Refused"), reason));
            return false;
        }
        catch (Exception)
        {
            Volatile.Write(ref _error, Localization.Get("Demo.Encounter.Unavailable"));
            return false;
        }
        finally { Volatile.Write(ref _pending, 0); }
    }
    public void BeginLoadOptions() => OptionsTask ??= LoadOptionsAsync();
    private async Task LoadOptionsAsync()
    {
        using var cancellation = new CancellationTokenSource();
        Volatile.Write(ref _optionsCancellation, cancellation);
        try
        {
            var options = await Session.GetTacticalBattleOptionsAsync(cancellation.Token);
            if (!cancellation.IsCancellationRequested)
            {
                Volatile.Write(ref _options, options);
                if (!options.Availability.Available)
                    Volatile.Write(ref _error, BattleFormat.Localize("Unavailable") + " " + Issue(options.Availability.Issue));
            }
        }
        catch (OperationCanceledException) when (cancellation.IsCancellationRequested) { }
        catch (Exception error) { Volatile.Write(ref _error, BattleFormat.Localize("Unavailable") + " " + error.Message); }
        finally { Volatile.Write(ref _optionsCancellation, null); }
    }
    public void AbortOptionsLoad()
    {
        try { Volatile.Read(ref _optionsCancellation)?.Cancel(); }
        catch (ObjectDisposedException) { } // query completion raced this UI deactivation
    }
    private static string Issue(TacticalContentIssue? issue) => issue is null ? "" :
        BattleFormat.Text(string.Join(" · ", new[] { issue.File, issue.Field, issue.Message }.Where(s => s.Length > 0)));
    public async Task<TacticalBattleResponse?> StartAsync(StartTacticalBattleRequest request)
    {
        request = request with { RequireBattleResults = RequireBattleResults };
        var response = await Submit(() => Session.StartTacticalBattleAsync(request), starting: true);
        if (response?.Accepted == true) LastStart = request;
        return response;
    }
    public Task<TacticalBattleResponse?> MoveAsync(MoveTacticalBattleRequest request) => Submit(() => Session.MoveTacticalBattleAsync(request));
    public Task<TacticalBattleResponse?> FireAsync(FireTacticalBattleRequest request) => Submit(() => Session.FireTacticalBattleAsync(request));
    /// <summary>Debug console kill: adopts the accepted state like a turn; null while another request is pending.</summary>
    public Task<TacticalBattleResponse?> DebugDestroyAsync(DebugDestroyTacticalUnitRequest request) => Submit(() => Session.DebugDestroyTacticalUnitAsync(request));
    /// <summary>Exits the battle the engine reports, which can differ from ours after a lost response; true once none is active.</summary>
    public async Task<bool> ExitAsync()
    {
        if (RequireBattleResults && State?.Phase == TacticalBattlePhase.Over) return false;
        var loot = Session.DemoCampaign?.Rewards?.Loot;
        if (_pendingLootFinish is not null || loot is { Phase: LootPhases.Open } && loot.BattleId == State?.BattleId)
        {
            if (Interlocked.CompareExchange(ref _pending, 1, 0) != 0) return false;
            try
            {
                _pendingLootFinish ??= new FinishBattleLootCommand(NewIdentity("loot-finish"),
                    Session.DemoCampaign!.Revision, loot!.BattleId, ConfirmLootDiscard);
                var response = await Session.ExecuteDemoCampaignAsync(_pendingLootFinish);
                if (response.Reason != DemoCampaignReasons.Unavailable) _pendingLootFinish = null;
                if (response.Applied) return Forget();
                Volatile.Write(ref _error, Localization.Get("loot." + (response.Reason == DemoCampaignReasons.Unavailable ? "loot_unavailable" : response.Reason)));
                return false;
            }
            finally { Volatile.Write(ref _pending, 0); }
        }
        if (IsCampaign && !CheckpointPending && State?.Phase != TacticalBattlePhase.Over) return false;
        // A mapped Unavailable after the engine committed means the engine no longer has a battle
        // but the continuation checkpoint was not written. Retry only that pending BattleId: the
        // LocalClient cache replays the accepted settlement receipt and writes the file without
        // settling the losses a second time.
        if (Volatile.Read(ref _pendingCheckpointBattleId) is { } checkpointBattleId)
        {
            var retry = await Submit(() => Session.ExitTacticalBattleAsync(
                new(NewIdentity("exit"), checkpointBattleId)), exiting: true, exportMetrics: false);
            if (retry is null) return false;
            if (retry.Accepted)
            {
                Volatile.Write(ref _pendingCheckpointBattleId, null);
                return true;
            }
            SetCheckpointError();
            return false;
        }
        for (int attempt = 0; attempt < 2; attempt++)
        {
            var state = State ?? await Session.GetTacticalBattleStateAsync();
            if (state is null) return Forget();
            string battleId = state.BattleId;
            var response = await Submit(() => Session.ExitTacticalBattleAsync(new(NewIdentity("exit"), battleId)), exiting: true);
            if (response is null) return false;
            if (response.Accepted) return true;
            if (response.Code == TacticalBattleRejectionCode.NoBattle) return Forget();
            if (response.Code == TacticalBattleRejectionCode.WrongBattle && response.State is not null) continue; // Submit adopted the live battle
            if (response.Code == TacticalBattleRejectionCode.Unavailable &&
                await Session.GetTacticalBattleStateAsync() is null)
            {
                Volatile.Write(ref _pendingCheckpointBattleId, battleId);
                SetCheckpointError();
                return false;
            }
            return await Session.GetTacticalBattleStateAsync() is null && Forget();
        }
        return false;
    }

    internal Task<bool> OpenResultsAsync(bool adoptLegacyCheckpoint = false) =>
        SubmitResultsAsync(open: true, confirmDiscard: false, adoptLegacyCheckpoint);
    internal Task<bool> AcknowledgeResultsAsync(bool confirmDiscard) => SubmitResultsAsync(open: false, confirmDiscard);

    private async Task<bool> SubmitResultsAsync(bool open, bool confirmDiscard, bool adoptLegacyCheckpoint = false)
    {
        if (State is not { Phase: TacticalBattlePhase.Over } state ||
            Interlocked.CompareExchange(ref _pending, 1, 0) != 0) return false;
        try
        {
            long revision = Session.DemoCampaign?.Revision ?? 0;
            for (int attempt = 0; attempt < 2; attempt++)
            {
                _pendingResultsCommand ??= open
                    ? new OpenBattleResultsCommand(NewIdentity("results"), revision, state.BattleId) { AdoptLegacyCheckpoint = adoptLegacyCheckpoint }
                    : new AcknowledgeBattleResultsCommand(NewIdentity("results-end"), revision, state.BattleId, confirmDiscard);
                var response = await Session.ExecuteDemoCampaignAsync(_pendingResultsCommand);
                if (response.Reason != DemoCampaignReasons.Unavailable) _pendingResultsCommand = null;
                if (response.Applied)
                {
                    Volatile.Write(ref _error, "");
                    if (open) OpenedResultsReceipt = response;
                    else { ExportMetrics(state, exited: true); Forget(); }
                    return true;
                }
                if (response.Reason == DemoCampaignReasons.StaleRevision) { revision = response.Revision; continue; }
                Volatile.Write(ref _error, response.Reason == DemoCampaignReasons.Unavailable
                    ? BattleFormat.Localize("CheckpointRetry") : Localization.Get("loot." + response.Reason));
                return false;
            }
            return false;
        }
        finally { Volatile.Write(ref _pending, 0); }
    }
    private void SetCheckpointError() =>
        Volatile.Write(ref _error, BattleFormat.Localize("CheckpointSaveFailed") + " " + BattleFormat.Localize("CheckpointRetry"));
    private bool Forget()
    {
        Volatile.Write(ref _observed, null);
        return true;
    }
    private static bool IsLiveBattleRefusal(TacticalBattleResponse response) => !response.Accepted &&
        response.Code is TacticalBattleRejectionCode.AlreadyActive or TacticalBattleRejectionCode.WrongBattle;
    private async Task<TacticalBattleResponse?> Submit(Func<ValueTask<TacticalBattleResponse>> send, bool starting = false, bool exiting = false, bool exportMetrics = true)
    {
        if (Interlocked.CompareExchange(ref _pending, 1, 0) != 0) return null;
        try
        {
            var response = await send();
            // Storage may fail after the winning command has already committed. Recover the
            // frozen map, but preserve Unavailable so durability is still retried separately.
            if (response.Code == TacticalBattleRejectionCode.Unavailable &&
                await Session.GetTacticalBattleStateAsync() is { Phase: TacticalBattlePhase.Over } frozen &&
                frozen.BattleId == State?.BattleId)
                response = response with { State = frozen };
            var previous = Volatile.Read(ref _observed);
            if (response.Accepted && exiting)
            {
                if (previous is not null && exportMetrics) ExportMetrics(previous.State, exited: true);
                Forget();
            }
            else if (response.State is { } state && (starting && response.Accepted || IsLiveBattleRefusal(response) || previous is not null && state.BattleId == previous.State.BattleId && state.Revision >= previous.State.Revision))
            {
                Volatile.Write(ref _observed, new(state, WithRecentPaths(state, previous?.Presentation)));
                if (response.Accepted && (previous?.State.BattleId != state.BattleId || previous.State.Revision != state.Revision))
                    ExportMetrics(state, exited: false);
            }
            Volatile.Write(ref _error, response.Accepted ? "" : BattleFormat.Text(GameSessionHandle.TacticalBattleRefusalText(response.Code) + " " + Issue(response.ContentError)));
            return response;
        }
        finally { Volatile.Write(ref _pending, 0); }
    }

    private static void ExportMetrics(TacticalBattleSnapshot state, bool exited)
    {
        try { TacticalBattleMetrics.Write(state, exited); }
        catch (Exception error) when (error is IOException or UnauthorizedAccessException)
        {
            try { InterfaceLog.Write("TACTICAL METRICS: " + error.Message); }
            catch (Exception logError) when (logError is IOException or UnauthorizedAccessException) { }
        }
    }

    private static TacticalBattleSnapshot WithRecentPaths(TacticalBattleSnapshot state, TacticalBattleSnapshot? previous)
    {
        if (previous?.BattleId != state.BattleId || previous.Paths.IsDefaultOrEmpty || state.Paths.IsDefaultOrEmpty)
            return state;
        int latestTurn = state.Paths.Max(path => path.Turn);
        if (state.Paths.Any(path => path.Turn == latestTurn - 1)) return state;
        var olderPaths = previous.Paths.Where(path => path.Turn == latestTurn - 1).ToImmutableArray();
        return olderPaths.IsEmpty ? state : state with { Paths = olderPaths.AddRange(state.Paths) };
    }

    public static string NewIdentity(string operation) => "TB-" + operation + "-" + Guid.NewGuid().ToString("N");
}

/// <summary>
/// Concrete connection-backed modal base. Rich setup/map views extend its presentation in dependent tickets.
/// The compact default view remains functional: it submits actual AI orders/default targets and shows real units.
/// </summary>
public class TacticalBattleModalScreen : IScreen
{
    private readonly ShortcutButton _action = new("");
    private readonly ShortcutButton _close = new("");
    private readonly ShortcutButton _new = new("");
    private readonly ShortcutButton _confirm = new("");
    private readonly ShortcutButton _cancel = new("");
    private readonly ScrollTextPanel _error = new() { AutoScroll = false };
    private ScreenEvent _queued;
    public TacticalBattleFlow Flow { get; }
    public bool IsSetup { get; }
    public float UiScale { get; }
    public bool ConfirmExit { get; protected set; }
    internal Key LaunchKey { get; init; } = Key.F8;
    internal Key WorldDebugKey { get; init; } = Key.F12;
    private long _blockedNoticeUntil;
    internal string BlockedNotice => Environment.TickCount64 < _blockedNoticeUntil ? L("WorldActionBlocked") : "";

    internal void NotifyWorldActionBlocked() => _blockedNoticeUntil = Environment.TickCount64 + 4000;

    protected bool BlockWorldKey(Key key, KeyModifiers modifiers, bool editingSeed = false)
    {
        bool speedKey = key is Key.Number1 or Key.Number2 or Key.Number3 or Key.Number4;
        if (speedKey && editingSeed && (modifiers & (KeyModifiers.Control | KeyModifiers.Alt)) == 0) return false;
        if (!speedKey && key != LaunchKey && key != WorldDebugKey && key is not (Key.F5 or Key.F9 or Key.F12 or Key.F8 or Key.I or Key.Space)
            && !(key is Key.F or Key.S && modifiers.HasFlag(KeyModifiers.Control))) return false;
        NotifyWorldActionBlocked();
        return true;
    }
    public bool IsOpaque => true;
    public bool WantsArrowRepeat => true;
    public bool UsesBrowserWheelDelta => true;
    public TacticalBattleModalScreen(TacticalBattleFlow flow, bool isSetup, float uiScale = 1)
    {
        Flow = flow; IsSetup = isSetup;
        UiScale = float.IsFinite(uiScale) && uiScale > 0 ? uiScale : 1;
        _action.Clicked += () => _queued = ActionEvent;
        _close.Clicked += () => { if (IsSetup) _queued = ScreenEvent.CloseTacticalBattle; else ConfirmExit = true; };
        _new.Clicked += () => _queued = ScreenEvent.NewTacticalBattle;
        _confirm.Clicked += () => _queued = ConfirmEvent;
        _cancel.Clicked += () => ConfirmExit = false;
    }
    /// <summary>Before a tutorial battle is over its only exit is the main menu; every other confirmed exit returns to the map.</summary>
    private bool ExitsToMainMenu => Flow.IsTutorial && !IsSetup && Flow.State?.Phase != TacticalBattlePhase.Over;
    protected ScreenEvent ConfirmEvent => ExitsToMainMenu ? ScreenEvent.MainMenu : ScreenEvent.CloseTacticalBattle;
    internal string ExitConfirmationText => L(ExitsToMainMenu ? "ConfirmExitToMenu" : "ConfirmExit");
    internal virtual bool CanStart => IsSetup && !Flow.Pending && Flow.Options is { Availability.Available: true, Scenarios.IsEmpty: false };
    protected ScreenEvent ActionEvent => Flow.Pending ? ScreenEvent.None : IsSetup
        ? CanStart ? ScreenEvent.StartTacticalBattle : ScreenEvent.None
        : Flow.State?.Phase switch { TacticalBattlePhase.Move => ScreenEvent.MoveTacticalBattle, TacticalBattlePhase.Fire => ScreenEvent.FireTacticalBattle, _ => ScreenEvent.None };
    public virtual StartTacticalBattleRequest BuildStartRequest() => Flow.LastStart is { } previous
        ? previous with { CommandId = TacticalBattleFlow.NewIdentity("start") } : new(TacticalBattleFlow.NewIdentity("start"), 1);
    public virtual MoveTacticalBattleRequest BuildMoveRequest()
    {
        var state = Flow.State;
        return new(TacticalBattleFlow.NewIdentity("move"), state?.BattleId ?? "", state?.Revision ?? 0);
    }
    public virtual FireTacticalBattleRequest BuildFireRequest()
    {
        var state = Flow.State;
        return new(TacticalBattleFlow.NewIdentity("fire"), state?.BattleId ?? "", state?.Revision ?? 0,
            state is not null ? state.Targets.Select(t => new TacticalFireTarget(t.DroneId, t.DefaultTargetId)).ToImmutableArray() : []);
    }
    public virtual void OnBattleUpdated(TacticalBattleSnapshot? before, TacticalBattleResponse response) { }
    protected static string L(string key) => BattleFormat.Localize(key);
    public virtual void Render(SKCanvas canvas, int width, int height)
    {
        canvas.Clear(IsSetup ? TabletopStyle.Background : new SKColor(2, 12, 22));
        float s = UiScale;
        if (!IsSetup && TacticalBattleSkinRenderScope.HasBoxStyle("modal.background"))
            TacticalBattleSkinRenderScope.Box(canvas, "modal.background", SKRect.Create(width, height), new(2, 12, 22), null, s);
        ControlVisuals.Label(canvas, L(IsSetup ? "SetupTitle" : "BattleTitle"), new(24 * s, 12 * s, width - 24 * s, 52 * s), true, s, role: "modal.background.title");
        if (IsSetup)
        {
            var options = Flow.Options;
            string text = options is null ? L("Loading") : !options.Availability.Available ? L("Unavailable") :
                string.Join("\n\n", options.Scenarios.Select(scenario => scenario.Name + "\n" + scenario.Description));
            _error.Layout(new(24 * s, 72 * s, width - 24 * s, height - 120 * s), s);
            _error.SetText(Flow.Error.Length > 0 ? Flow.Error : text);
            TabletopStyle.Panel(canvas, new(20 * s, 68 * s, width - 20 * s, height - 116 * s));
            _error.Draw(canvas);
        }
        else if (Flow.State is { } state)
        {
            string header = state.ScenarioName + " · " + L("Turn") + " " + BattleFormat.Number(state.Turn) + " · " + L("Phase." + state.Phase);
            ControlVisuals.Label(canvas, header, new(24 * s, 60 * s, width - 24 * s, 90 * s), true, s, role: "modal.background.summary");
            float y = 105 * s;
            foreach (var unit in state.Units)
            {
                string row = unit.Id + " · " + L("Hull") + " " + BattleFormat.Number(unit.Hull) + "/" + BattleFormat.Number(unit.MaxHull)
                    + " · " + L("Armor") + " " + BattleFormat.Number(unit.Armor) + " · " + L("Speed") + " " + BattleFormat.Number(unit.Speed, 1)
                    + " · " + L("UnitState." + unit.State);
                ControlVisuals.Label(canvas, row, new(24 * s, y, width - 24 * s, y + 24 * s), true, s, role: "modal.background.row");
                y += 26 * s;
            }
            if (Flow.Error.Length > 0) ControlVisuals.Label(canvas, Flow.Error, new(24 * s, height - 115 * s, width - 24 * s, height - 80 * s), true, s, role: "modal.error");
        }
        _action.Label = L(IsSetup ? "Start" : Flow.State?.Phase == TacticalBattlePhase.Fire ? "Fire" : "Move");
        _action.Primary = IsSetup;
        _action.KeyHint = "Enter"; _action.Enabled = ActionEvent != ScreenEvent.None;
        bool showAction = IsSetup ? Flow.Options is { Availability.Available: true, Scenarios.IsEmpty: false }
            : Flow.State?.Phase is TacticalBattlePhase.Move or TacticalBattlePhase.Fire;
        _action.Bounds = showAction ? SKRect.Create(24 * s, height - 64 * s, 230 * s, 40 * s) : SKRect.Empty;
        _close.Label = L("ToMap"); _close.KeyHint = "Esc"; _close.Enabled = !Flow.Pending;
        _close.Bounds = SKRect.Create(width - 254 * s, height - 64 * s, 230 * s, 40 * s);
        _new.Label = L("NewBattle"); _new.Enabled = !Flow.Pending && Flow.State?.Phase == TacticalBattlePhase.Over;
        _new.Bounds = !IsSetup && !Flow.IsTutorial && Flow.State?.Phase == TacticalBattlePhase.Over ? SKRect.Create(270 * s, height - 64 * s, 230 * s, 40 * s) : SKRect.Empty;
        if (showAction) _action.Draw(canvas, s);
        _close.Draw(canvas, s);
        if (!IsSetup && !Flow.IsTutorial && Flow.State?.Phase == TacticalBattlePhase.Over) _new.Draw(canvas, s);
        if (Flow.Pending) ControlVisuals.Label(canvas, L("Waiting"), new(24 * s, height - 100 * s, width - 24 * s, height - 70 * s), true, s, role: "modal.background.waiting");
        if (ConfirmExit) DrawExitConfirmation(canvas, width, height);
        if (BlockedNotice is { Length: > 0 } notice)
            ControlVisuals.Label(canvas, notice, new(24 * s, height - 96 * s, width - 24 * s, height - 65 * s), true, s, role: "modal.error.notice");
    }
    protected void DrawExitConfirmation(SKCanvas canvas, int width, int height)
    {
        if (!IsSetup)
        {
            float scale = (float)(height / 720d);
            var box = SKRect.Create(width * .5f - 260 * scale, height * .5f - 90 * scale, 520 * scale, 180 * scale);
            BattleDesign.Round(canvas, SKRect.Create(width, height), new(0, 0, 0, 180), radius: 0, role: "modal.exit.dim");
            BattleDesign.PanelBox(canvas, box, radius: 6 * scale, role: "modal.exit");
            BattleDesign.T(canvas, ExitConfirmationText, box.Left + 24 * scale, box.Top + 44 * scale, 16 * scale, BattleDesign.Text, true);
            _confirm.Bounds = SKRect.Create(box.Left + 24 * scale, box.Bottom - 68 * scale, 220 * scale, 40 * scale);
            _cancel.Bounds = SKRect.Create(box.Right - 244 * scale, box.Bottom - 68 * scale, 220 * scale, 40 * scale);
            _confirm.Enabled = !Flow.Pending;
            BattleDesign.Button(canvas, _confirm.Bounds, L("ExitBattle"), big: true, pending: !_confirm.Enabled);
            BattleDesign.Button(canvas, _cancel.Bounds, L("Cancel"));
            if (_confirm.Enabled && _confirm.Hovered) BattleDesign.ButtonHover(canvas, _confirm.Bounds);
            if (!Flow.Pending && _cancel.Hovered) BattleDesign.ButtonHover(canvas, _cancel.Bounds);
            return;
        }

        float s = UiScale;
        TacticalBattleSkinRenderScope.Box(canvas, "modal.exit.dim", SKRect.Create(width, height), new(0, 0, 0, 180), null, s, antialias: false);
        var rect = SKRect.Create((float)(width / 2.0) - 260 * s, (float)(height / 2.0) - 90 * s, 520 * s, 180 * s);
        if (TacticalBattleSkinRenderScope.HasBoxStyle("modal.exit"))
            TacticalBattleSkinRenderScope.Box(canvas, "modal.exit", rect, new(2, 12, 22), XenonStyle.Cyan, s);
        else
            GenericWindowTypeA.DrawOpaque(canvas, rect);
        ControlVisuals.Label(canvas, ExitConfirmationText, new(rect.Left + 24 * s, rect.Top + 24 * s, rect.Right - 24 * s, rect.Top + 72 * s),
            true, s, role: "modal.exit.title");
        _confirm.Label = L("ExitBattle"); _confirm.Enabled = !Flow.Pending;
        _cancel.Label = L("Cancel");
        _confirm.Bounds = SKRect.Create(rect.Left + 24 * s, rect.Bottom - 68 * s, 220 * s, 40 * s);
        _cancel.Bounds = SKRect.Create(rect.Right - 244 * s, rect.Bottom - 68 * s, 220 * s, 40 * s);
        using (TacticalBattleSkinRenderScope.EnterRole("modal.exit.confirm"))
            _confirm.Draw(canvas, s);
        using (TacticalBattleSkinRenderScope.EnterRole("modal.exit.cancel"))
            _cancel.Draw(canvas, s);
    }
    public virtual ScreenEvent OnMouseDown(float x, float y, MouseButton button)
    {
        if (Flow.Pending) return ScreenEvent.None;
        _queued = ScreenEvent.None;
        if (ConfirmExit) { _confirm.OnMouseDown(x, y, button); _cancel.OnMouseDown(x, y, button); return _queued; }
        _action.OnMouseDown(x, y, button); _close.OnMouseDown(x, y, button);
        if (!IsSetup && !Flow.IsTutorial && Flow.State?.Phase == TacticalBattlePhase.Over) _new.OnMouseDown(x, y, button);
        if (IsSetup) _error.OnMouseDown(x, y, button);
        return _queued;
    }
    public virtual bool OnMouseMove(float x, float y) => ConfirmExit
        ? (_confirm.OnMouseMove(x, y) | _cancel.OnMouseMove(x, y)) && !Flow.Pending
        : _action.OnMouseMove(x, y) | _close.OnMouseMove(x, y) | _new.OnMouseMove(x, y) | (IsSetup && _error.OnMouseMove(x, y));
    public virtual void OnMouseUp(float x, float y, MouseButton button) { if (IsSetup) _error.OnMouseUp(button); }
    public virtual ScreenEvent OnMouseWheel(float x, float y, float delta) { if (IsSetup) _error.OnMouseWheel(x, y, delta); return ScreenEvent.None; }
    public virtual void OnKeyUp(Key key) { }
    public virtual ScreenEvent OnKeyDown(Key key) => OnKeyDown(key, KeyModifiers.None, false);
    public virtual ScreenEvent OnKeyDown(Key key, KeyModifiers modifiers, bool repeat)
    {
        if (BlockWorldKey(key, modifiers)) return ScreenEvent.None;
        if (Flow.Pending) return ScreenEvent.None;
        if (key == Key.Escape)
        {
            if (Flow.IsCampaign && (IsSetup || Flow.State?.Phase != TacticalBattlePhase.Over)) return ScreenEvent.None;
            if (ConfirmExit) ConfirmExit = false;
            else if (IsSetup) return ScreenEvent.CloseTacticalBattle;
            else ConfirmExit = true;
        }
        if (key is Key.Enter or Key.KeypadEnter && !repeat) return ConfirmExit ? ConfirmEvent : ActionEvent;
        return ScreenEvent.None;
    }
    public virtual void OnInputReset()
    {
        _action.ResetInput(); _close.ResetInput(); _new.ResetInput(); _confirm.ResetInput(); _cancel.ResetInput(); _error.ResetInput();
    }
    public virtual void OnActivated() { }
    public virtual void OnDeactivated() { OnInputReset(); Flow.AbortOptionsLoad(); }
    public virtual void OnTextInput(char c) { }
}
