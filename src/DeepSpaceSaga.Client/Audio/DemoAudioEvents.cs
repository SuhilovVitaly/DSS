using DeepSpaceSaga.Contracts;
namespace DeepSpaceSaga.Client.Audio;

internal sealed class DemoAudioEvents(Action<string> play)
{
    private readonly HashSet<string> _paid = new(StringComparer.Ordinal);
    private readonly Dictionary<string, string> _pursuit = new(StringComparer.Ordinal);
    private bool _initialized;
    private string? _port, _battle;
    private int _turn = -1, _step = -1;
    private AuthoritativeSnapshot? _world;
    private TacticalBattleSnapshot? _lastBattle;
    internal void Reset()
    {
        _paid.Clear(); _pursuit.Clear(); _initialized = false;
        _world = null; _lastBattle = null; _port = null; _battle = null; _turn = -1; _step = -1;
    }

    // GameSessionHandle delivers a response at most once per command ID.
    internal void Confirm(DemoCampaignResponse response) { if (response.Applied) play("ui-confirm"); }

    internal void Observe(AuthoritativeSnapshot? world, TacticalBattleSnapshot? battle)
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
        if (battle is null || ReferenceEquals(battle, _lastBattle)) return;
        _lastBattle = battle;
        if (_battle != battle.BattleId) { _battle = battle.BattleId; _turn = -1; _step = -1; }
        foreach (var step in battle.FireSteps)
        {
            if (step.Shot is not { } shot || shot.Turn < _turn || shot.Turn == _turn && step.Index <= _step) continue;
            _turn = shot.Turn; _step = step.Index;
            if (baseline) continue;
            play("battle-fire");
            if (shot.Hit) play("battle-hit");
            if (shot.Killed && battle.Units.Any(u => u.Id == shot.TargetId && u.Kind == TacticalUnitKind.Drone)) play("drone-destroyed");
        }
    }
}
