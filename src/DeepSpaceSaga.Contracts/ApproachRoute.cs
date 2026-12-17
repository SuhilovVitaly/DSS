namespace DeepSpaceSaga.Contracts;

/// <summary>Observed target at the origin of a moving pass. The course is ApproachRoute.TargetDirection.</summary>
public sealed record ApproachTrack(double X, double Y, double SpeedKmS);

/// <summary>
/// Immutable constant-speed path through a fixed point. Distances are world
/// units; headings use the map convention. ElapsedMs is relative to the route's
/// origin and is persisted, so a save resumes the same curve without replanning.
/// </summary>
public sealed record ApproachRoute(
    double X, double Y, double Direction, double SpeedKmS, int TurnRate,
    string Type, double First, double Second, double Third,
    double TargetX, double TargetY, double TargetDirection,
    double ElapsedMs = 0,
    [property: System.Text.Json.Serialization.JsonIgnore(Condition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull)]
    ApproachTrack? Track = null)
{
    public double Length => First + Second + Third;
    public double DurationMs => SpeedKmS > 0 ? Length / (SpeedKmS * 10) * 1000 : 0;
}
