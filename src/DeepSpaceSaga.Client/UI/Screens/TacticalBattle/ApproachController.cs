using DeepSpaceSaga.Contracts;

namespace DeepSpaceSaga.Client.UI.Screens.TacticalBattle;

/// <summary>Permission to repeat the unchanged Move suggestion, bound to one accepted revision.</summary>
internal sealed class ApproachController
{
    private TacticalBattleSnapshot? _ready;
    internal MoveTacticalBattleRequest? Pending { get; private set; }
    internal bool Active => _ready is not null;
    internal bool Stopped { get; private set; }

    internal static string? Block(TacticalBattleSnapshot battle, TacticalMovementFrame movement)
    {
        if (battle.Phase != TacticalBattlePhase.Move || movement.Orders.Length == 0) return "ManualPlan";
        if (movement.Orders.Any(r => r.Returning || r.Unit.Returning)) return "ReturnActive";
        if (movement.Orders.Any(r => r.Unit.TrackingTargetId is not null)) return "TrackingActive";
        return movement.Orders.Any(r => r.Order != r.Suggestion) ? "ManualPlan" : null;
    }

    internal bool Start(TacticalBattleSnapshot battle, TacticalMovementFrame movement)
    {
        if (Active || Block(battle, movement) is not null) return false;
        _ready = battle;
        Stopped = false;
        return true;
    }

    internal void Stop()
    {
        Stopped |= Active;
        _ready = null;
        Pending = null;
    }

    internal bool Reserve(TacticalBattleSnapshot state, TacticalMovementFrame movement)
    {
        if (_ready is null || Pending is not null) return false;
        if (_ready.BattleId != state.BattleId || _ready.Revision != state.Revision || Block(state, movement) is not null)
        { Stop(); return false; }
        Pending = new(TacticalBattleFlow.NewIdentity("move"), state.BattleId, state.Revision, []);
        return true;
    }

    internal void Observe(TacticalBattleResponse? response)
    {
        if (Pending is not { } sent || _ready is not { } before) return;
        if (response is not { Accepted: true, State: { } next } || response.CommandId != sent.CommandId ||
            next.BattleId != sent.BattleId || next.Revision != sent.ExpectedRevision + 1 || next.Turn != before.Turn + 1 ||
            next.Phase != TacticalBattlePhase.Move || !next.FireSkipped ||
            next.Shots.Any(shot => shot.Turn == before.Turn && next.Units.Any(u => u.Id == shot.TargetId &&
                u.Side == next.PlayerSide && u.Kind == TacticalUnitKind.Carrier)))
        { Stop(); return; }
        Pending = null;
        _ready = next;
    }
}
