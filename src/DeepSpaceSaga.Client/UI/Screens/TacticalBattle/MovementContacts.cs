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
            TacticalBattleForecastTab.Predict(battle, own, start, target, end)?.Chance : null;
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

    internal static float Height(TacticalBattleFrame f) =>
        f.Pending || f.Movement?.SelectedOrder is null ? 0 : 13 * (1 + Targets(f.Battle).Count());

    internal static void Draw(SKCanvas canvas, TacticalBattleFrame f, TacticalOrderPreview row, float left, float right, float top)
    {
        if (Height(f) == 0) return;
        float width = right - left;
        T(canvas, M("Contact.Straight"), left, top + 9, FitSize(M("Contact.Straight"), 8, width), Muted);
        foreach (var target in Targets(f.Battle))
        {
            var contact = Evaluate(f.Battle, row, target);
            string chance = contact.Chance is { } p ? BattleFormat.Probability(p) : "—";
            string label = M("Contact." + contact.Access) + " · " + (contact.Blocker is { } b ? M("Contact." + b) : chance);
            string name = BuildCardModel.Ellipsize(f.UnitName(target), width - Measure(label, 8) - 4, 8, false);
            top += 13;
            T(canvas, name, left, top + 9, 8, Text);
            T(canvas, label, right, top + 9, 8, contact.Access == Access.Guaranteed ? Green : Muted, align: SKTextAlign.Right);
        }
    }
}
