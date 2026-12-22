using System.Text.Json.Serialization;

namespace DeepSpaceSaga.Contracts;

/// <summary>Orbit at the beginning of a pass. Epoch and observation time use the motion clock.</summary>
public sealed record ApproachOrbit(OrbitalElements Elements, long SampleMs, double OffsetX, double OffsetY);

/// <summary>Observed target at the origin. Linear tracks use the final course throughout the pass.</summary>
public sealed record ApproachTrack(double X, double Y, double SpeedKmS,
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] ApproachOrbit? Orbit = null);

/// <summary>Signed thrust up to CruiseKmS and absolute segment boundaries relative to the start.</summary>
public sealed record ApproachProfile(double AccelerationKmS2, double CruiseKmS,
    double FirstEndMs, double SecondEndMs, double EndMs);

/// <summary>
/// Immutable pass. SpeedKmS is the initial speed. Distances are world units;
/// headings use the map convention. ElapsedMs is relative to the route's origin.
/// A missing profile denotes the original constant-speed representation.
/// AlignmentMs is the end of steering for a scored linear pursuit. The third
/// distance includes straight travel from alignment to contact. Null preserves
/// the original three-segment format for legacy and non-pursuit routes.
/// </summary>
public sealed record ApproachRoute(
    double X, double Y, double Direction, double SpeedKmS, int TurnRate,
    string Type, double First, double Second, double Third,
    double TargetX, double TargetY, double TargetDirection,
    double ElapsedMs = 0,
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] ApproachTrack? Track = null,
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] ApproachProfile? Profile = null,
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] double? AlignmentMs = null)
{
    public double Length => First + Second + Third;
    public double DurationMs => Profile?.EndMs ?? (SpeedKmS > 0 ? Length / (SpeedKmS * 10) * 1000 : 0);
}
