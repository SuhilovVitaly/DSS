using DeepSpaceSaga.Contracts;
using DeepSpaceSaga.Motion.TacticalBattle;
using SkiaSharp;
using static DeepSpaceSaga.Client.UI.Screens.TacticalBattle.BattleDesign;
using static DeepSpaceSaga.Motion.TacticalBattle.TacticalGeometry;

namespace DeepSpaceSaga.Client.UI.Screens.TacticalBattle;

internal enum Access { Unknown, Impossible, Possible, Guaranteed }

internal static class MovementContacts
{
    internal sealed record Contact(TacticalUnitSnapshot Target, Access Access, double? Chance, string? Blocker);
    internal static TacticalPose Pose(TacticalPoseSnapshot p) => new(p.X, p.Y, p.Course);
    internal static string? Blocked(TacticalBattleSnapshot battle, TacticalUnitSnapshot unit, TacticalPose pose) =>
        unit.Jammed ? "Jam" : unit.AmmoCurrent == 0 ? "Empty" :
        AnomalyPresentation.Inside(battle, TacticalAnomalyKind.Dust, new(pose.X, pose.Y, pose.Course)) ? "Dust" : null;

    internal static double Absorption(TacticalBattleSnapshot battle, TacticalPose a, TacticalPose b) =>
        battle.Rules.Anomalies is { } rules ? TacticalAnomalyMath.Absorption(AnomalyFieldLayer.ToMotion(battle.Anomalies),
            a, b, rules.Background, rules.ZoneEdge, rules.AbsorbSamples) : 0;

    internal static IEnumerable<TacticalUnitSnapshot> Targets(TacticalBattleSnapshot battle) =>
        battle.Units.Where(u => u.Side != battle.PlayerSide && u.State is TacticalUnitState.Air or TacticalUnitState.Alive);

    internal static Contact Evaluate(TacticalBattleSnapshot battle, TacticalOrderPreview row, TacticalUnitSnapshot target)
    {
        if (row.Returning) return new(target, Access.Impossible, null, null);
        var own = row.Unit;
        var start = Pose(row.Path[^1]);
        if (Blocked(battle, own, start) is { } reason) return new(target, Access.Impossible, null, reason);
        if (own.Build is not { } gun || own.AmmoCurrent is null || (target.Kind == TacticalUnitKind.Drone && target.Limits is null)
            || (!battle.Anomalies.IsDefaultOrEmpty && battle.Rules.Anomalies is null))
            return new(target, Access.Unknown, null, null);
        var domain = target.Kind == TacticalUnitKind.Drone ? new ManeuverEnvelope(target, battle.Rules) : null;
        var end = domain?.Straight.Pose ?? Pose(target.Pose);
        var straight = Classify(new(end, 0, 0));
        var access = domain?.Classify(Classify) ?? straight;
        double? chance = straight == Access.Guaranteed ?
            TacticalBattleForecastTab.Predict(battle, own, start, target, end, row.Order.Turn)?.Chance : null;
        return new(target, access, chance, null);

        Access Classify(ManeuverEnvelope.Cell cell)
        {
            var p = cell.Center;
            double distance = Dist(start.X, start.Y, p.X, p.Y);
            double angle = Math.Abs(Norm(Bearing(start.X, start.Y, p.X, p.Y) - start.Course));
            double error = cell.BearingError(distance);
            if (distance - cell.Radius > gun.Range || angle - error > gun.ArcDegrees) return Access.Impossible;
            if (distance + cell.Radius <= gun.Range && angle + error <= gun.ArcDegrees) return Access.Guaranteed;
            return Access.Unknown;
        }
    }

    // The subdivision limit alone permits thousands of full 200-point field scans
    // during a single pointer move. Budget actual field samples independently per arc.
    internal const int FieldSamplesPerArc = 640;

    // An attack must have a single witness. A favorable bearing at a different
    // endpoint or with a different final heading cannot authorize the warning.
    internal static string? Rear(TacticalBattleSnapshot battle, TacticalPose end, TacticalUnitSnapshot enemy)
    {
        if (enemy.Kind != TacticalUnitKind.Drone || enemy.State != TacticalUnitState.Air ||
            enemy.AmmoCurrent == 0 || enemy.Jammed) return null;
        if (enemy.Limits is null || enemy.AmmoCurrent is null || enemy.Build is not { } gun) return "Uncertain";
        var envelope = new ManeuverEnvelope(enemy, battle.Rules);
        var fields = AnomalyFieldLayer.ToMotion(battle.Anomalies);
        HashSet<TacticalPose>? blocked = null;
        int remaining = FieldSamplesPerArc;
        bool intercepted = false;
        var bonus = Find(battle.Rules.Hit.RearBonusArc);
        if (bonus == Access.Possible) return "Bonus";
        remaining = FieldSamplesPerArc;
        var outer = Find(battle.Rules.RearArc);
        if (outer == Access.Possible) return "Rear";
        if (outer == Access.Unknown) return "Uncertain";
        return intercepted ? "Absorbed" : null;

        Access Find(double arc) => envelope.Classify(cell =>
        {
            var p = cell.Center;
            double distance = Dist(p.X, p.Y, end.X, end.Y);
            double error = cell.BearingError(distance);
            double rear = TacticalHitChance.RearAngle(p, end);
            double aim = Math.Abs(Norm(Bearing(p.X, p.Y, end.X, end.Y) - p.Course));
            if (distance - cell.Radius > gun.Range || rear - error > arc ||
                aim - error - cell.HeadingError > gun.ArcDegrees) return Access.Impossible;
            if (cell.Radius != 0 || cell.HeadingError != 0) return Access.Unknown;
            if (!fields.IsEmpty && battle.Rules.Anomalies is { } rules)
            {
                if (blocked?.Contains(p) == true) return Access.Impossible;
                if (remaining == 0) return Access.Unknown;
                remaining--;
                if (TacticalAnomalyMath.Inside(fields, TacticalAnomalyKind.Dust, p.X, p.Y, rules.Background, rules.ZoneEdge))
                {
                    (blocked ??= []).Add(p);
                    return Access.Impossible;
                }
                // Never subsample a ray. Only a complete test can rule this pose out.
                if (rules.AbsorbSamples > remaining) return Access.Unknown;
                remaining -= rules.AbsorbSamples;
                if (TacticalAnomalyMath.Absorption(fields, p, end, rules.Background, rules.ZoneEdge, rules.AbsorbSamples) == 1)
                {
                    (blocked ??= []).Add(p);
                    intercepted = true;
                    return Access.Impossible;
                }
            }
            return Access.Guaranteed;
        }, witnessOnly: true);
    }

    private sealed record Line(Contact Contact, string? Warning);
    private static readonly System.Runtime.CompilerServices.ConditionalWeakTable<TacticalBattleSnapshot,
        System.Runtime.CompilerServices.ConditionalWeakTable<TacticalOrderPreview, Line[]>> Cache = new();

    private static Line[] Lines(TacticalBattleFrame f, TacticalOrderPreview row) =>
        Cache.GetOrCreateValue(f.Battle).GetValue(row, key => Targets(f.Battle)
            .Select(target => new Line(Evaluate(f.Battle, key, target), Rear(f.Battle, Pose(key.Path[^1]), target))).ToArray());

    internal static string AimHint(TacticalMovementLimits limits, TacticalDroneOrder order, TacticalModifierRules rules)
    {
        if (FireModifiers.CanAim(limits.MinSpeed, limits.MaxSpeed, order.Speed, order.Turn, rules.AimSpeedFraction, rules.AimTurn))
            return M("Command.Bonus", BattleFormat.Number(rules.AimBonus));
        double cap = limits.MinSpeed + rules.AimSpeedFraction * (limits.MaxSpeed - limits.MinSpeed);
        return order.Speed > cap ? M("Command.SpeedLimit", BattleFormat.Number(cap, 1)) :
            M("Command.TurnLimit", BattleFormat.Number(rules.AimTurn));
    }

    internal static string? Tracking(TacticalBattleSnapshot battle, TacticalUnitSnapshot unit)
    {
        if (unit.TrackingTargetId is { } id)
        {
            var target = battle.Units.FirstOrDefault(u => u.Id == id);
            string change = unit.TrackingBreak == "Changed" ? M("Command.Changed") + " · " : "";
            return change + M("Command.Tracking", target is null ? id : PilotCardModel.Name(target), BattleFormat.Number(unit.TrackingBonus));
        }
        return unit.TrackingBreak is { } reason ? reason == "Fired" ? M("Command.Fired") :
            M("Command.Lost", M("Command." + reason)) : null;
    }

    internal static float Height(TacticalBattleFrame f) =>
        f.Pending || f.Movement?.SelectedOrder is null ? 0 : (f.Battle.Rules.Modifiers is null ? 13 : 58) + (Tracking(f.Battle, f.Movement.SelectedOrder.Unit) is null ? 0 : 24) + Lines(f, f.Movement.SelectedOrder).Sum(l => l.Warning is null ? 13 : 24);

    internal static void Draw(SKCanvas canvas, PilotCardColumn column, TacticalBattleFrame f, TacticalOrderPreview row, float left, float right, float top)
    {
        if (Height(f) == 0) return;
        float width = right - left;
        if (f.Battle.Rules.Modifiers is { } rules && row.Unit.Limits is { } limits)
        {
            string? blocked = TacticalBattleOrders.ReturnBlock(f.Battle, row.Unit);
            if (blocked is null || row.Returning)
            {
                var bounds = SKRect.Create(left, top, width, 16);
                PilotCardColumn.CommandButton(canvas, bounds, M(row.Returning ? "Command.CancelReturn" : "Command.Return"), row.Returning, 8);
                column.RegisterCommand(row.Unit.Id, "return", bounds);
            }
            else T(canvas, M("Command." + blocked), left, top + 10, FitSize(M("Command." + blocked), 8, width), Muted);
            top += 18;
            if (row.Returning)
            {
                string landing = row.Arriving(f.Battle) ? M("Command.Arriving", row.Unit.OriginCarrierId) : M("Command.TooFar", rules.RecoveryRadius);
                T(canvas, landing, left, top + 10, FitSize(landing, 8, width), Orange);
            }
            top += 14;
            string hint = row.Returning ? M("Command.DefenseOnly") : M("Command.Aim") + " · " + AimHint(limits, row.Order, rules);
            T(canvas, hint, left, top + 9, FitSize(hint, 8, width), Text);
            top += 13;
        }
        if (!row.Returning && Tracking(f.Battle, row.Unit) is { } track)
        {
            T(canvas, track, left, top + 9, FitSize(track, 8, width), Yellow);
            top += 12;
            if (row.Unit.TrackingTargetId is { } id && f.Battle.Rules.Modifiers is { } m)
            {
                var state = Lines(f, row).FirstOrDefault(l => l.Contact.Target.Id == id)?.Contact.Access;
                string risk = Math.Abs(row.Order.Turn) > m.TrackTurn ? M("Command.Lost", M("Command.Turn")) :
                    state == Access.Impossible ? M("Command.Lost", M("Command.Contact")) :
                    state == Access.Guaranteed ? M("Command.BreakTurn", m.TrackTurn) : M("Command.Risk");
                T(canvas, risk, left, top + 9, FitSize(risk, 8, width), Orange);
            }
            top += 12;
        }
        T(canvas, M("Contact.Straight"), left, top + 9, FitSize(M("Contact.Straight"), 8, width), Muted);
        foreach (var (contact, warning) in Lines(f, row))
        {
            var target = contact.Target;
            string chance = contact.Chance is { } p ? BattleFormat.Probability(p) : "—";
            string label = row.Returning ? "—" : M("Contact." + contact.Access) + " · " + (contact.Blocker is { } b ? M("Contact." + b) : chance);
            string name = BuildCardModel.Ellipsize(f.UnitName(target), width - Measure(label, 8) - 4, 8, false);
            top += 13;
            T(canvas, name, left, top + 9, 8, Text);
            T(canvas, label, right, top + 9, 8, contact.Access == Access.Guaranteed ? Green : Muted, align: SKTextAlign.Right);
            if (warning is not null)
            {
                top += 11;
                T(canvas, M("Contact." + warning), left, top + 9, 8, warning is "Bonus" or "Rear" ? Orange : Muted, true);
            }
        }
    }
}
