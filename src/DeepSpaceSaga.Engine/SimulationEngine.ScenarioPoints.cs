using DeepSpaceSaga.Engine.Content;
using DeepSpaceSaga.Engine.Scenario;
using DeepSpaceSaga.Contracts;
using System.Collections.Immutable;

namespace DeepSpaceSaga.Engine;

public sealed partial class SimulationEngine
{
    public ScenarioContext? PointOwner { get { lock (_worldStateLock) return _scenarioContext; } }
    public string ScenarioPointRevision => PointCatalog.Revision;
    private string? _pointSettings;
    internal ScenarioPointCatalog PointCatalog { get; private set; } = ScenarioPointCatalog.Empty;

    internal void BindScenarioPoints(string settings, ScenarioContext? saved = null)
    {
        var catalog = ScenarioPointReader.Read(_registry.Scope);
        if (saved is { BranchKind: "debug" } && (catalog.Points.IsEmpty || saved.PointRevision != catalog.Revision))
            throw new ScenarioException("Incompatible debugPoints revision.");
        _pointSettings = Path.GetFullPath(settings);
        PointCatalog = catalog;
    }

    public ScenarioPointList ListScenarioPoints()
    {
        lock (_worldStateLock)
        {
            if (_scenarioContext is not { } context || PointCatalog.Points.IsEmpty) return ScenarioPointList.Unavailable("empty");
            if (CampaignEnded || context.AmbushLoss != null) return ScenarioPointList.Unavailable("ended");
            var rescue = _demoCampaign.AuroraRescue;
            string? node = rescue == null ? context.NodeId : PointCatalog.Points.LastOrDefault(p => p.When == "arrivalReached")?.NodeId;
            var reached = PointCatalog.Points.LastOrDefault(p => p.NodeId == node && p.When switch
            {
                "resultsOpen" => LootOpen,
                "arrivalReached" => context.ArrivalReached,
                _ => true
            });
            int? last = _demoDefinitions.ChapterOne ? ReachedChapterPoint(context) : reached?.Number;
            bool advanced = _demoDefinitions.ChapterOne ? _dialogue.Active?.Revision > 0 : _demoCampaign.AuroraMotionMs is > 0 and < 2500 || rescue != null && _processedSimulationTimeMs > (context.ArrivalMotionMs ?? rescue.MotionMs) || _dialogue.Active?.Revision > 0;
            int? next = last == PointCatalog.Points.Length ? null : (last ?? 0) + 1;
            var position = last == null ? PointPosition.Before : !advanced ? PointPosition.At : next == null ? PointPosition.After : PointPosition.Between;
            long revision;
            lock (_commandGate) revision = HashCode.Combine(HashCode.Combine(_receivedCommandCount, _clock.Speed, context.CampaignRunId, context.Revision), _demoCampaign.Revision, _dialogue.Active?.Revision, _processedSimulationTimeMs, _processedWorldTimeMs, context.ArrivalReached, PointCatalog.Revision);
            return new(context.ScenarioId, context.StoryVersion, Guid.Empty, revision, position, last, next,
            PointCatalog.Points.Select(p => new ScenarioPointEntry(p.Number, p.TitleKey, p.DescriptionKey)).ToImmutableArray());
        }
    }

    private bool _pointFrozen;
    private bool PointBusy
    {
        get { lock (_commandGate) return _pendingCommands.Count != 0 || _pendingDialogueCommands.Count != 0 || _lootOperations.Count != 0 || _encounterStoragePending; }
    }
    private bool MatchesBattle(ScenarioPointRequest request) => _tacticalBattleSession == null ?
 request.BattleId == null && request.BattleRevision == null :
 _demoDefinitions.OpeningOnly && _demoCampaign.Opening is { Phase: DemoOpeningPhase.Ambush } a && a.BattleId == _tacticalBattleSession.Id &&
 request.BattleId == a.BattleId && request.BattleRevision == _tacticalBattleSession.Revision;
    private bool Matches(ScenarioPointRequest request) => MatchesBattle(request) && !_disposed && !PointBusy && ListScenarioPoints().Revision == request.ExpectedRevision;
    public PointCandidate PreparePoint(ScenarioPointRequest request)
    {
        lock (_worldStateLock)
        {
            if (PointCatalog.Points.IsEmpty || _pointSettings == null || _scenarioContext == null) throw new PointException(PointFailure.NoPoints);
            if (CampaignEnded || _scenarioContext.AmbushLoss != null) throw new PointException(PointFailure.Terminal);
            if (_dialogue.Active != null) throw new PointException(PointFailure.Dialogue);
            if (_pointFrozen || PointBusy) throw new PointException(PointFailure.Busy);
            if (!Matches(request)) throw new PointException(PointFailure.Stale);
            if (request.Number is { } requested && (requested < 1 || requested > PointCatalog.Points.Length)) throw new PointException(PointFailure.InvalidNumber);
            int number = request.Number ?? ListScenarioPoints().Next ?? throw new PointException(PointFailure.End);
            _pointFrozen = true;
            SimulationEngine? candidate = null;
            try
            {
                ScenarioFile? save = null;
                lock (_commandGate)
                {
                    if (!Matches(request)) throw new PointException(PointFailure.Stale);
                    if (request.Number == null && !IsTacticalBattleActive) save = CaptureSaveStateCore(_clock.Capture());
                }
                candidate = EngineContentLoader.CreateEngineFromScenarioFile(_pointSettings, Path.Combine(_registry.Scope!.Root, "scenario.json"), (ulong)PointCatalog.Seed);
                if (candidate.PointCatalog.Revision != PointCatalog.Revision) throw new PointException(PointFailure.Incompatible);
                if (save != null) candidate.LoadScenario(save, true);
                candidate._scenarioContext = candidate._scenarioContext! with { CampaignRunId = _scenarioContext.CampaignRunId, BranchKind = "debug", PointRevision = PointCatalog.Revision, DebugGeneration = null };
                candidate.ReplayPrefix(number, save == null);
                return new(candidate, number, Finish, commit =>
                {
                    lock (_worldStateLock)
                        lock (_commandGate)
                        {
                            if (!_pointFrozen || !Matches(request)) throw new PointException(PointFailure.Stale);
                            commit();
                        }
                });
            }
            catch { candidate?.Dispose(); Finish(); throw; }
        }
        void Finish() { lock (_worldStateLock) { _clock.ResetRealBaseline(); _pointFrozen = false; } }
    }

    internal void MaterializePointVictory(PointArguments args)
    {
        if (!_demoDefinitions.OpeningOnly) throw new PointException(PointFailure.Incompatible);
        if (_demoCampaign.Opening?.Phase == DemoOpeningPhase.Intro)
            foreach (string choice in _demoDefinitions.ChapterOne
                ? new[] { "display", "protocol", "check", "enter", "hail", "retry", "report", "launch" }
                : new[] { "continue", "sound-alarm", "enter-battle" })
            {
                var dialogue = _dialogue.Active ?? throw new PointException(PointFailure.Incompatible);
                ReceiveDialogueCommand(new("ambush/" + choice, DialogueAction.Choose, dialogue.InstanceId, dialogue.Revision, choice));
                CaptureSnapshot();
            }
        var ship = CaptureSnapshot().CarrierOperations!;
        string id = $"{_scenarioContext!.ScenarioId}-{_scenarioContext.StoryVersion}-{PointCatalog.Seed}-1";
        if (!StartTacticalBattle(new(id, 1, "initial") { SourceShipId = ship.ShipId, ExpectedCarrierRevision = ship.Revision, RequireBattleResults = true }).Accepted)
            throw new PointException(PointFailure.Incompatible);
        if (_demoDefinitions.ChapterOne) _tacticalBattleSession!.FinishPointVictory(399, [11, 11, 5, 5]);
        else _tacticalBattleSession!.FinishPointVictory(args.Hull!.Value, args.Ammo);
        FreezeBattleResults();
        if (!ExecuteDemoCampaign(new OpenBattleResultsCommand("point/open", _demoCampaign.Revision, id)).Applied ||
        _demoCampaign.LootSession is not { } loot ||
        (_demoDefinitions.ChapterOne ? _demoCampaign.Prisoners.Length != 1 : OpeningEscapePod(loot.Map) == null))
            throw new PointException(PointFailure.Incompatible);
    }
}
