using DeepSpaceSaga.Contracts;
namespace DeepSpaceSaga.Client.Audio;

internal sealed class DemoAudioEvents(Action<string> play)
{
    private readonly HashSet<string> _paid = new(StringComparer.Ordinal);
    private readonly Dictionary<string, string> _pursuit = new(StringComparer.Ordinal);
    private bool _initialized;
    private string? _port, _battle;
    private int _turn = -1, _fired = -1, _arrived = -1;
    private AuthoritativeSnapshot? _world;
    internal void Reset()
    {
        _paid.Clear(); _pursuit.Clear(); _initialized = false;
        _world = null; _port = null; _battle = null; _turn = _fired = _arrived = -1;
    }

    // GameSessionHandle delivers a response at most once per command ID.
    internal void Confirm(DemoCampaignResponse response) { if (response.Applied) play("ui-confirm"); }

    internal void Observe(AuthoritativeSnapshot? world)
    {
        bool baseline = !_initialized;
        if (world is not null && !ReferenceEquals(world, _world))
        {
            _world = world;
            string? port = world.Objects.FirstOrDefault(o => o.ObjectId == world.PlayerShipObjectId && o.IsDocked)?.DockedStationObjectId;
            if (!baseline && port is not null && port != _port) play("dock-complete");
            _port = port;
            foreach (var payment in world.DemoCampaign?.Rewards?.BountyPayment?.Entries ?? [])
                if (payment.State == BountyPaymentStates.Paid && payment.PaidTokens > 0 && payment.PostingId is { } id &&
                    _paid.Add(id) && !baseline) play("reward-paid");
            foreach (var group in world.DemoCampaign?.Encounters?.Groups ?? [])
                if (!group.IsDebugVisible && group.Pursuit is { ObservedStatus: PursuitStatuses.Approaching or PursuitStatuses.Captured } pursuit &&
                    _pursuit.GetValueOrDefault(group.Id) != pursuit.EventId)
                {
                    _pursuit[group.Id] = pursuit.EventId;
                    if (!baseline) play("encounter-warning");
                }
            _initialized = true;
        }
    }

    internal void ObserveSalvo(DeepSpaceSaga.Client.UI.Screens.TacticalBattle.TacticalBattleResults? salvo, long now)
    {
        if (salvo is null || salvo.Shots.IsEmpty) return;
        string id = salvo.Battle.BattleId;
        int turn = salvo.Shots[0].Turn;
        if (_battle != id) { _battle = id; _turn = -1; }
        if (_turn > turn) return;
        if (_turn != turn) { _turn = turn; _fired = -1; _arrived = -1; }
        int last = salvo.Shots.Length - 1;
        if (salvo.Skipped) { _fired = last; _arrived = last; return; }
        double elapsed = now - salvo.StartedMs - DeepSpaceSaga.Client.UI.Screens.TacticalBattle.TacticalBattleResults.InitialDelayMs;
        int due = (int)Math.Floor(elapsed / salvo.LaunchInterval);
        int launch = Math.Min(last, due), impact = Math.Min(last, due - 1);
        if (launch > _fired)
        {
            _fired = launch;
            if (due <= last) play("battle-fire");
        }
        if (impact <= _arrived) return;
        _arrived = impact;
        if (due > last + 1) return;
        var shot = salvo.Shots[impact];
        if (shot.Hit) play("battle-hit");
        if (shot.Killed && salvo.Battle.Units.Any(u => u.Id == shot.TargetId && u.Kind == TacticalUnitKind.Drone))
            play("drone-destroyed");
    }
}
