using System.Collections.Immutable;
using DeepSpaceSaga.Contracts;
using DeepSpaceSaga.Engine.TacticalBattle.Content;
using DeepSpaceSaga.Engine.TacticalBattle.Ai;
using DeepSpaceSaga.Motion.TacticalBattle;

namespace DeepSpaceSaga.Engine.TacticalBattle;

internal enum TacticalDroneStatus { Air, Disabled, Destroyed, Recovered }
internal readonly record struct TacticalOrder(double Speed, double Turn);
internal sealed class TacticalEngineState(BattleEngine definition)
{
    public BattleEngine Definition { get; } = definition;
    public double Factor { get; set; } = TacticalBattleConstants.IntactEngineFactor;
    public TacticalDrive Motion => new(Definition.MassKg, Definition.SpeedBonus, Definition.SpeedChange, Definition.TurnDeg, Factor);
}

internal abstract class TacticalUnit(string id, string side, TacticalPose pose, int hull, int armor, int maneuver)
{
    public string Id { get; } = id;
    public string Side { get; } = side;
    public TacticalPose Pose { get; set; } = pose;
    public int MaxHull { get; } = hull;
    public int Hull { get; set; } = hull;
    public int MaxArmor { get; } = armor;
    public int Armor { get; set; } = armor;
    public int Maneuver { get; } = maneuver;
    public abstract bool IsActive { get; }
}

internal sealed class TacticalCarrier(string id, string side, TacticalPose pose, int hull, int armor, int maneuver)
    : TacticalUnit(id, side, pose, hull, armor, maneuver)
{
    public override bool IsActive => Hull > 0;
}

internal sealed class TacticalDrone(string id, string side, TacticalPose pose, int hull, int armor, int maneuver,
    int accuracy, string pilotId, BattleLayout layout, BattleFrame frame, BattleWeapon weapon, BattleArmor plates,
    BattleShield? shield, int shieldCount, ImmutableArray<TacticalEngineState> engines, double speed, BattleDecoy? decoy = null)
    : TacticalUnit(id, side, pose, hull, armor, maneuver)
{
    public string PilotId { get; } = pilotId;
    public string? OriginCarrierId { get; init; }
    /// <summary>
    /// Persistent pilot identity for an owned drone (EP-0029 US-0005): display name, gender, portrait
    /// and role from the same crew record as <see cref="PilotId"/> (a CrewId). Null for scenario /
    /// diagnostic drones, whose <see cref="PilotId"/> is the catalog alias.
    /// </summary>
    public string? PilotName { get; init; }
    public CrewGender? PilotGender { get; init; }
    public string? PilotPortraitAssetId { get; init; }
    public CrewRole? PilotRole { get; init; }
    public BattleLayout Layout { get; } = layout;
    public BattleFrame Frame { get; } = frame;
    public BattleWeapon Weapon { get; } = weapon;
    public BattleArmor Plates { get; } = plates;
    public BattleShield? Shield { get; } = shield;
    public int ShieldCount { get; } = shieldCount;
    public ImmutableArray<TacticalEngineState> Engines { get; } = engines;
    public int Accuracy { get; } = accuracy;
    public int Initiative { get; internal set; } = 50;
    public int Consciousness { get; internal set; }
    public BattleDecoy? Decoy { get; } = decoy;
    public int DecoyCharges { get; internal set; } = decoy?.Charges ?? 0;
    public double Speed { get; set; } = speed;
    public string? TrackingTargetId { get; set; }
    public double TrackingBonus { get; set; }
    public string? TrackingBreak { get; set; }

    public void BreakTrack(string reason)
    {
        TrackingTargetId = null;
        TrackingBonus = 0;
        TrackingBreak = reason;
    }
    public bool Returning { get; set; }
    public bool IsLoss => Status is TacticalDroneStatus.Destroyed or TacticalDroneStatus.Disabled;
    public double PreviousTurn { get; set; }
    public TacticalDroneStatus Status { get; set; } = TacticalDroneStatus.Air;
    public bool Jammed { get; set; }
    /// <summary>Remaining torpedoes. Zero means fire is unavailable; movement/E/D remain usable.</summary>
    public int AmmoCurrent { get; internal set; }
    public int AmmoCapacity { get; internal set; }
    public double AmmoUnitMassKg { get; internal set; }
    public string Role { get; set; } = TacticalBattleConstants.InitialRole;
    public int RoleSince { get; set; }
    public string StrikeMode { get; set; } = TacticalBattleConstants.InitialStrikeMode;
    public string? Hunt { get; set; }
    public int Dry { get; set; }
    public int Extend { get; set; }
    public TacticalOrder Order { get; set; } = new(speed, 0);
    public override bool IsActive => Status == TacticalDroneStatus.Air;
    public TacticalLimits Limits => TacticalLimits.Of(new(Frame.FrameMassKg, Frame.ReferenceMassKg, Frame.MinSpeed,
        Frame.MaxSpeedCap, Frame.TurnCapDeg), Plates.MassKg, Weapon.MassKg, Shield?.MassKg ?? 0, ShieldCount,
        Engines.Select(e => e.Motion).ToArray(), moduleMass: (Decoy?.MassKg ?? 0) + AmmoCurrent * AmmoUnitMassKg);
}

internal sealed partial class TacticalBattle(TacticalBattleCatalog catalog, string scenarioId, long seed,
    ImmutableArray<TacticalDrone> drones, ImmutableArray<TacticalCarrier> carriers, ImmutableArray<string> tactics, Mulberry32 random)
{
    public TacticalBattleCatalog Catalog { get; } = catalog;
    public string ScenarioId { get; } = scenarioId;
    public string? ScenarioDisplayName { get; init; }
    public long Seed { get; } = seed;
    public ImmutableArray<TacticalAnomaly> Anomalies { get; init; } = [];
    public ImmutableArray<TacticalDrone> Drones { get; } = drones;
    public ImmutableArray<TacticalCarrier> Carriers { get; } = carriers;
    public ImmutableArray<string> Tactics { get; } = tactics;
    public Mulberry32 Random { get; } = random;
    public string? SelfDestructEnemySide { get; set; }
    public SortedSet<string> SelfDestructedCarrierIds { get; } = new(StringComparer.Ordinal);
    public Mulberry32 InitiativeRandom { get; } = new(unchecked((uint)seed ^ 0x494E4954u));
    public int Turn { get; set; }
    public int RoleChanges { get; set; }
    public List<TacticalAiEvent> AiEvents { get; } = [];
    // Equal weighting of side centroids, so a squad does not pull the combat center toward its side.
    public (double X, double Y) Midpoint
    {
        get
        {
            var centers = Carriers.GroupBy(c => c.Side).Select(g => (X: g.Average(c => c.Pose.X), Y: g.Average(c => c.Pose.Y))).ToArray();
            return (centers.Average(c => c.X), centers.Average(c => c.Y));
        }
    }
    public IEnumerable<TacticalDrone> ActiveDrones(string side) => Drones.Where(d => d.Side == side && d.IsActive);
    public TacticalCarrier Carrier(string side) => Carriers.First(c => c.Side == side);
    public IEnumerable<TacticalCarrier> ActiveCarriers(string side) => Carriers.Where(c => c.Side == side && c.IsActive);
    public TacticalCarrier CarrierFor(TacticalDrone drone, bool enemy = false)
    {
        string side = enemy ? EnemySide(drone.Side) : drone.Side;
        var live = ActiveCarriers(side).ToArray();
        if (!enemy && live.FirstOrDefault(c => c.Id == drone.OriginCarrierId) is { } origin) return origin;
        return live.OrderBy(c => TacticalGeometry.Dist(drone.Pose.X, drone.Pose.Y, c.Pose.X, c.Pose.Y))
            .ThenBy(c => c.Id, StringComparer.Ordinal).FirstOrDefault() ?? Carrier(side);
    }
    public string EnemySide(string side) => side == TacticalBattleConstants.SideOrder[0] ? TacticalBattleConstants.SideOrder[1] : TacticalBattleConstants.SideOrder[0];
}
