using DeepSpaceSaga.Contracts;
using DeepSpaceSaga.Engine.Content;
using DeepSpaceSaga.Engine.Scenario;

namespace DeepSpaceSaga.Engine;

public sealed class PointException(PointFailure reason) : InvalidOperationException(reason.ToString())
{
    public PointFailure Reason => reason;
}
// The adapter owns World. Disposing the lease releases the source clock only.
public sealed class PointCandidate(SimulationEngine world, int number, Action release, Action<Action> publish) : IDisposable
{
    private Action? _release = release;
    public SimulationEngine World => world;
    public int Number => number;
    public void Publish(Action write) { ObjectDisposedException.ThrowIf(_release == null, this); publish(write); }
    public void Dispose() => Interlocked.Exchange(ref _release, null)?.Invoke();
}

public sealed partial class SimulationEngine
{
    public ScenarioFile? PointRescue { get; private set; }
    private void ReplayPrefix(int number, bool fresh)
    {
        for (int i = fresh ? 1 : number; i <= number; i++)
        {
            ReplayPoint(i);
            if (RescueOrigin is { ArrivalReached: false } && (!_demoDefinitions.ChapterOne || i == 4)) PointRescue = CaptureSaveState();
        }
    }
    private void ReplayPoint(int number)
    {
        var point = PointCatalog.Points[number - 1];
        int step = 0;
        foreach (var action in point.Recipe)
        {
            string key = $"point/{number}/{step++}";
            if (_demoDefinitions.ChapterOne && action.Op is not ("victory" or "dialogue"))
            {
                ChapterPointAction(action, key);
                continue;
            }
            switch (action.Op)
            {
                case "approach": ApproachPoint(action.Args.StationId!); break;
                case "capture": CapturePointPilot(); break;
                case "advanceMotion": AdvanceToSabotage(action.Args.MovingMs!.Value); break;
                case "victory": MaterializePointVictory(action.Args); break;
                case "dialogue":
                    var args = action.Args;
                    // An unnumbered step after the briefing starts with the service already chosen.
                    if (ChapterServices && args.DialogueId == "security") break;
                    if (_dialogue.Active == null)
                    {
                        ReceiveDialogueCommand(new(key + "/start", DialogueAction.Start, "", 0, DialogueDefinitionId: args.DialogueId, ParticipantId: PlayerShipObjectId));
                        CaptureSnapshot();
                    }
                    if (_dialogue.Active is not { } line || line.DialogueDefinitionId != args.DialogueId) throw new PointException(PointFailure.Incompatible);
                    ReceiveDialogueCommand(new(key, DialogueAction.Choose, line.InstanceId, line.Revision, args.ChoiceId));
                    CaptureSnapshot();
                    if (_dialogue.Active == line) throw new PointException(PointFailure.Incompatible);
                    break;
                default: throw new PointException(PointFailure.Incompatible);
            }
        }
        _clock.Reset(_processedWorldTimeMs, SimulationSpeed.Speed0, _processedSimulationTimeMs, _clock.Capture().MotionQuarterRemainder);
        if (ListScenarioPoints().LastReached != number) throw new PointException(PointFailure.Incompatible);
    }
}
