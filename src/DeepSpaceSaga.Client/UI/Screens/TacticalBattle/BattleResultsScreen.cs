using DeepSpaceSaga.Client.UI.Controls;
using DeepSpaceSaga.Client.UI.Demo;
using DeepSpaceSaga.Client.UI.Screens.Station;
using DeepSpaceSaga.Contracts;
using DeepSpaceSaga.Motion.TacticalBattle;
using Silk.NET.Input;
using SkiaSharp;
using static DeepSpaceSaga.Client.UI.Screens.TacticalBattle.BattleDesign;

namespace DeepSpaceSaga.Client.UI.Screens.TacticalBattle;

internal sealed partial class BattleResultsScreen(TacticalBattleFlow flow, float uiScale, bool hintsEnabled = false)
    : TacticalBattleModalScreen(flow, isSetup: false, uiScale)
{
    internal enum LootStep { Pilots, Components, Scrap }
    private LootStep? _lootStep;
    internal static LootStep FirstStep(LootSessionSnapshot loot) =>
        loot.RequiresPrisonerBeforeExit || loot.Objects.Any(source => source.Pilot is { Alive: true, Captured: false, CaptureReason: null })
            ? LootStep.Pilots : LootStep.Components;
    internal LootStep? CurrentStep => _lootStep ??= CurrentLoot is { } loot ? FirstStep(loot) : null;
    private bool CaptureRequired => CurrentLoot?.RequiresPrisonerBeforeExit == true;

    private readonly ScrollTextPanel _recoveryHints = new() { AutoScroll = false, HasFocus = true };
    private SKRect _recoveryBounds;
    private SKRect _exitBounds;
    private bool _acknowledgeRequested;
    internal bool ConfirmDiscard { get; private set; }
    private readonly TacticalBattleSnapshot? _terminalBattle = flow.State;
    private readonly BattleLootPresentation _lootPresentation = CreateLootPresentation(flow);
    internal SKRect PanelBounds { get; private set; }
    internal SKRect Contents { get; private set; }
    internal SKRect ExitBounds => _exitBounds;

    private static BattleLootPresentation CreateLootPresentation(TacticalBattleFlow flow)
    {
        var presentation = new BattleLootPresentation(command => flow.Session.ExecuteDemoCampaignAsync(command).AsTask());
        if (flow.OpenedResultsReceipt is { Rewards.Loot: { } loot } receipt && loot.BattleId == flow.State?.BattleId)
            presentation.Observe(loot, receipt.Revision);
        return presentation;
    }

    internal Summary? Report
    {
        get
        {
            var campaign = Flow.Session.DemoCampaign;
            return _terminalBattle is { } battle
                ? Summary.From(battle, campaign?.BattleResults, _lootPresentation.State ?? campaign?.Rewards?.Loot)
                : null;
        }
    }

    internal static string? AmbushResult(DemoCampaignSnapshot? campaign, string battleId)
    {
        if (campaign?.BattleResults is not { } result || result.BattleId != battleId) return null;
        if (campaign.Aurora?.Terminal == true) return "loss";
        return ChapterCustody(campaign, battleId) && result.CanLoot ? "victory" : null;
    }

    internal static string? ChapterOutcome(ScenarioView? owner, DemoCampaignSnapshot? campaign, string battleId) =>
        owner is { ScenarioId: "aurora", StoryVersion: 2 } ? AmbushResult(campaign, battleId) : null;

    private string? ChapterResult => _terminalBattle is { } battle
        ? ChapterOutcome(Flow.Session.Buffer.Latest?.Snapshot.Scenario, Flow.Session.DemoCampaign, battle.BattleId) : null;

    private bool WaitingForAmbushResult
    {
        get
        {
            if (!Flow.IsOpeningAmbush || _terminalBattle is not { } battle ||
                Flow.OpenedResultsReceipt is not { } receipt) return false;
            var campaign = Flow.Session.DemoCampaign;
            return campaign == null || campaign.Revision < receipt.Revision ||
                campaign.BattleResults is not { Stage: BattleResultsStage.Open } result || result.BattleId != battle.BattleId;
        }
    }

    public override void Render(SKCanvas canvas, int width, int height)
    {
        canvas.Clear(MapBg);
        float left = StationLayout.PanelLeft(width);
        float top = StationLayout.PanelTop(height);
        PanelBounds = new(left, top, left + StationLayout.PanelWidth, top + StationLayout.PanelHeight);
        MenuStyle.DrawPanel(canvas, PanelBounds);
        // Station chrome keeps its fixed geometry. Keep controls reachable inside its visible part.
        var panel = SKRect.Intersect(PanelBounds, new(0, 0, width, height));
        T(canvas, Localization.Get("TacticalBattle.Results"), panel.Left + 20, panel.Top + 42, 26, Text, true);
        if (WaitingForAmbushResult)
        {
            _exitBounds = Contents = _recoveryBounds = default;
            T(canvas, Localization.Get("TacticalBattle.Waiting"), panel.Left + 20, panel.Top + 78, 20, Yellow);
            return;
        }
        if (Report is { } report) DrawSummary(canvas, report, panel);
        if (CurrentLoot is { } loot && ChapterCustody(Flow.Session.DemoCampaign, loot.BattleId) &&
            loot.Objects.FirstOrDefault(o => o.Pilot?.Captured == true)?.Pilot is { } captive)
        {
            if (!_captives.TryGetValue(captive.SourcePilotId, out var portraits))
                _captives[captive.SourcePilotId] = portraits = new(AppContext.BaseDirectory);
            if (portraits.Get(captive) is { } picture)
                canvas.DrawBitmap(picture, SKRect.Create(panel.Right - 395, panel.Top + 7, 56, 56));
            string caption = Localization.Get("Aurora.Captive.Human") + " · " + captive.DisplayName;
            T(canvas, caption, panel.Right - 330, panel.Top + 42, FitSize(caption, 17, 310), Text, true);
        }
        _exitBounds = new(panel.Right - 220, panel.Bottom - 65, panel.Right - 20, panel.Bottom - 20);
        var step = CurrentStep;
        if (step is { } activeStep && !ConfirmDiscard)
            T(canvas, ResultsText("Step" + activeStep), panel.Left + 20, panel.Top + 143, 20, Text, true);
        Contents = new(panel.Left + 20, panel.Top + (step is null || ConfirmDiscard ? 148 : 158), panel.Right - 20, _exitBounds.Top - 53);
        var result = ChapterResult;
        if (result != null && !ConfirmDiscard)
        {
            var message = Localization.Get("Aurora.Alpha.ambush." + result);
            T(canvas, message, Contents.Left, Contents.Top + 19, FitSize(message, 17, Contents.Width), Yellow, true);
            Contents = new(Contents.Left, Contents.Top + 30, Contents.Right, Contents.Bottom);
        }
        _recoveryBounds = default;
        if (hintsEnabled && !ConfirmDiscard && _terminalBattle is { } ended && Flow.Session.DemoCampaign is { } campaign)
        {
            var lines = ThreatGuidance.AfterBattle(campaign, Flow.Session.Buffer.Latest?.Snapshot, ended);
            if (lines.Length > 0 && Contents.Height > 145)
            {
                _recoveryBounds = new(Contents.Left, Contents.Top, Contents.Right, Contents.Top + (float)PyMath.Min(90, Contents.Height / 3d));
                _recoveryHints.Layout(_recoveryBounds, 1);
                _recoveryHints.SetText(string.Join("\n", lines));
                _recoveryHints.Draw(canvas);
                Contents = new(Contents.Left, _recoveryBounds.Bottom + 6, Contents.Right, Contents.Bottom);
            }
        }
        if (_terminalBattle is { } battle && Flow.Session.DemoCampaign?.Transport?.StationJobs?.Obligations
            .FirstOrDefault(j => j.Type == "base" && "base/" + j.ContractId == battle.BattleId) is { } objective)
        {
            string outcome = objective.Status == "completed"
                ? $"{Localization.Get("Aurora.Job.baseFell")}   {AuroraShopScreen.PaymentText(objective)}   +{objective.LoyaltyDelta}"
                : Localization.Get("Aurora.Job.baseStands");
            T(canvas, outcome, Contents.Left, Contents.Top + 20, 18, Text, true);
            Contents = new(Contents.Left, Contents.Top + 32, Contents.Right, Contents.Bottom);
        }
        if (ConfirmDiscard) DrawLeaveWarning(canvas);
        else DrawSources(canvas);
        string nextLabel = step switch
        {
            LootStep.Pilots => ResultsText("NextComponents"),
            LootStep.Components => ResultsText("NextScrap"),
            _ when result == "loss" => Localization.Get("Aurora.Alpha.ambush.menu"),
            _ when result == "victory" => Localization.Get("Aurora.Alpha.ambush.interrogate"),
            _ => Localization.Get("TacticalBattle.ToMap")
        };
        MenuStyle.DrawButton(canvas, _exitBounds, ConfirmDiscard ? ResultsText("Leave") : nextLabel,
            ExitBlocked || CaptureRequired ? ButtonState.Disabled : ButtonState.Normal);
        if (CaptureRequired)
            T(canvas, Localization.Get("loot." + BattleLootReasons.PrisonerRequired), Contents.Left, _exitBounds.Top - 34, 16, Yellow);
        DrawCapacity(canvas);
        if (!ConfirmDiscard) DrawLootFooter(canvas);
        if (Flow.Error.Length > 0)
            T(canvas, Flow.Error, panel.Left + 20, _exitBounds.Top - 35, 16, Red);
    }

    private static void DrawSummary(SKCanvas canvas, Summary report, SKRect panel)
    {
        string outcome = Localization.Get("TacticalBattle.Outcome." + report.Outcome);
        T(canvas, outcome, panel.Left + 20, panel.Top + 78, 22, report.Outcome == "Victory" ? Yellow : Text, true);
        if (report.Recovered.Length > 0)
        {
            string text = BattleFormat.Localize("Command.OnBoard") + " · " + report.Recovered;
            T(canvas, text, panel.Left + 180, panel.Top + 78, FitSize(text, 16, panel.Width - 210), Text);
        }
        string losses = string.Format(Localization.Get("TacticalBattle.Ui.LossValue"), report.OwnLosses, report.EnemyLosses);
        string stats = string.Join("    ", $"{Localization.Get("TacticalBattle.Ui.Turns")} {report.Turns}",
            $"{Localization.Get("TacticalBattle.Ui.Shots")} {report.Shots}", $"{Localization.Get("TacticalBattle.Ui.Hits")} {report.Hits}",
            $"{Localization.Get("TacticalBattle.Ui.Losses")} · {losses}");
        if (report.ConsumedTorpedoes is { } torpedoes)
            stats += "    " + string.Format(Localization.Get("TacticalBattle.Results.Torpedoes"), torpedoes);
        T(canvas, stats, panel.Left + 20, panel.Top + 112, FitSize(stats, 18, panel.Width - 40), Text);
    }

    internal sealed record Summary(string Outcome, int Turns, long Shots, long Hits, int OwnLosses, int EnemyLosses,
        int? ConsumedTorpedoes, bool CanLoot)
    {
        public string Recovered { get; init; } = "";
        internal static Summary? From(TacticalBattleSnapshot battle, BattleResultsSnapshot? result, LootSessionSnapshot? loot)
        {
            if (result?.BattleId != battle.BattleId) result = null;
            if ((result?.Outcome ?? battle.Outcome) is not { } outcome) return null;
            bool canLoot = result?.CanLoot ?? (loot is { Phase: LootPhases.Open } && loot.BattleId == battle.BattleId);
            return new(PhasePanel.OutcomeTitle(battle with { Outcome = outcome }, campaign: false), outcome.Turns,
                outcome.Statistics.Shots, outcome.Statistics.Hits, outcome.Losses.Where(loss => loss.Side == battle.PlayerSide).Sum(loss => loss.Count),
                outcome.Losses.Where(loss => loss.Side != battle.PlayerSide).Sum(loss => loss.Count), result?.ConsumedTorpedoes, canLoot)
            { Recovered = string.Join(", ", battle.Units.Where(u => u.State == TacticalUnitState.Recovered && u.Side == battle.PlayerSide).Select(u => u.Id)) };
        }
    }

    private ScreenEvent RequestExit()
    {
        if (WaitingForAmbushResult || ExitBlocked || CaptureRequired) return ScreenEvent.None;
        if (CurrentStep is { } step && step != LootStep.Scrap)
        {
            _lootStep = step == LootStep.Pilots ? LootStep.Components : LootStep.Scrap;
            _expandedSources = _expandedSources.Clear();
            _sourceHits.Clear();
            _rowHits.Clear();
            _retryBounds = _collectAllBounds = default;
            _scroll = _maxScroll = 0;
            return ScreenEvent.None;
        }
        if (!ConfirmDiscard && CurrentLoot is { HasUnclaimed: true })
        {
            ConfirmDiscard = true;
            _warningScroll = 0;
            return ScreenEvent.None;
        }
        _acknowledgeRequested = true;
        return ScreenEvent.AcknowledgeBattleResults;
    }

    internal bool ConsumeAcknowledgeRequest()
    {
        bool requested = _acknowledgeRequested;
        _acknowledgeRequested = false;
        return requested;
    }

    public override ScreenEvent OnMouseDown(float x, float y, MouseButton button)
    {
        if (WaitingForAmbushResult || button != MouseButton.Left) return ScreenEvent.None;
        if (!_recoveryBounds.IsEmpty && _recoveryHints.OnMouseDown(x, y, button)) return ScreenEvent.None;
        if (ConfirmDiscard && StayBounds.Contains(x, y) && !Flow.Pending)
        {
            ConfirmDiscard = false;
            return ScreenEvent.None;
        }
        if (_exitBounds.Contains(x, y)) return RequestExit();
        if (!ConfirmDiscard && !ClickLootAction(x, y) && Contents.Contains(x, y)) ToggleSource(x, y);
        return ScreenEvent.None;
    }
    public override bool OnMouseMove(float x, float y) => (!_recoveryBounds.IsEmpty && _recoveryHints.OnMouseMove(x, y)) || _exitBounds.Contains(x, y) || Contents.Contains(x, y);
    public override void OnMouseUp(float x, float y, MouseButton button) => _recoveryHints.OnMouseUp(button);
    public override ScreenEvent OnMouseWheel(float x, float y, float delta)
    {
        if (_recoveryBounds.Contains(x, y)) { _recoveryHints.OnMouseWheel(x, y, delta); return ScreenEvent.None; }
        if (!Contents.Contains(x, y) || !float.IsFinite(delta)) return ScreenEvent.None;
        if (ConfirmDiscard) _warningScroll = (float)PyMath.Clamp(_warningScroll + delta, 0, _warningMaxScroll);
        else
        {
            float offset = (float)PyMath.Clamp(_scroll + delta, 0, _maxScroll);
            if (offset != _scroll)
            {
                _scroll = offset;
                _sourceHits.Clear();
                _rowHits.Clear();
            }
        }
        return ScreenEvent.None;
    }
    public override ScreenEvent OnKeyDown(Key key, KeyModifiers modifiers, bool repeat)
    {
        if (Flow.Pending || repeat || modifiers != KeyModifiers.None) return ScreenEvent.None;
        if (!_recoveryBounds.IsEmpty && _recoveryHints.OnKeyDown(key)) return ScreenEvent.None;
        if (key is Key.F5 or Key.F9)
            return CanSaveLoad ? (key == Key.F5 ? ScreenEvent.QuickSave : ScreenEvent.QuickLoad) : ScreenEvent.None;
        if (key == Key.Escape) ConfirmDiscard = false;
        return !ConfirmDiscard && key is Key.Enter or Key.KeypadEnter ? RequestExit() : ScreenEvent.None;
    }

    private int _saveLoadInProgress;
    internal bool SaveLoadInProgress => Volatile.Read(ref _saveLoadInProgress) != 0;
    internal bool CanSaveLoad => !WaitingForAmbushResult && ChapterResult != "loss" && !ConfirmDiscard && !ExitBlocked && !Flow.ResultsCloseCheckpointPending;
    internal bool TryBeginSaveLoad()
    {
        if (!CanSaveLoad || Interlocked.CompareExchange(ref _saveLoadInProgress, 1, 0) != 0) return false;
        if (!ConfirmDiscard && !HasLootActivity && !Flow.ResultsCloseCheckpointPending && CurrentLoot?.Operations.IsEmpty != false) return true;
        EndSaveLoad();
        return false;
    }

    internal void EndSaveLoad() => Volatile.Write(ref _saveLoadInProgress, 0);
}
