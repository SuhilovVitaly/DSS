using System.Collections.Immutable;
using System.Text.Json.Serialization;

namespace DeepSpaceSaga.Contracts;

public static class FlightModes
{
    public const string SetSpeed = "SetSpeed", Route = "Route", AlignTo = "AlignTo", MatchVelocity = "MatchVelocity",
        Intercept = "Intercept", KeepDistance = "KeepDistance", Follow = "Follow", OrbitObject = "OrbitObject",
        AutoDock = "AutoDock", Escape = "Escape", Cancel = "Cancel", Pause = "Pause", Resume = "Resume", EditLimit = "EditLimit";
}

public static class FlightFinal
{
    public const string Stop = "StopAtEnd", Pass = "PassThrough", Near = "Near", Dock = "Dock", Follow = "Follow";
}

public enum FlightStatus { Pending, Running, Paused, Completed, Cancelled, Rejected, Failed }

[Flags]
public enum FlightAxes { None = 0, Speed = 1, Heading = 2, Both = Speed | Heading }

/// <summary>World coordinates (100 m per unit) or a live object in the last slot.</summary>
public readonly record struct FlightPoint(double? X, double? Y, string? ObjectId = null)
{
    [JsonIgnore]
    public bool IsCoordinate => ObjectId is null && X is double x && Y is double y && double.IsFinite(x) && double.IsFinite(y);

    [JsonIgnore]
    public bool IsObject => X is null && Y is null && !string.IsNullOrWhiteSpace(ObjectId);
}

public sealed record FlightRequest(
    string Mode,
    double? SpeedMps = null,
    double? DistanceKm = null,
    bool? Clockwise = null,
    [property: JsonConverter(typeof(ImmutableArrayDefaultJsonConverter<FlightPoint>))]
    ImmutableArray<FlightPoint> Points = default,
    string? FinalMode = null,
    string? ExpectedId = null,
    double? HeadingDeg = null,
    string? InterceptKind = null,
    string? RadiusSource = null,
    string? ObjectiveId = null,
    double? LimitMps = null,
    double? LimitPercent = null,
    bool SlowOnArrival = false,
    bool PauseInZone = false,
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)] bool PilotSpeed = false,
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)] ImmutableArray<string> ContractIds = default)
{
    // Distinct from the original powered "Fast" orders in existing saves.
    public const string CoastIntercept = "Coast";

    public bool HasValidRoute()
    {
        if (Points.IsDefaultOrEmpty || Points.Length > 16) return false;
        for (int i = 0; i < Points.Length - 1; i++)
            if (!Points[i].IsCoordinate) return false;
        var last = Points[^1];
        return (FinalMode ?? FlightFinal.Stop) switch
        {
            FlightFinal.Stop => last.IsCoordinate,
            FlightFinal.Pass => last.IsCoordinate || (PilotSpeed && Points.Length == 1 && last.IsObject && HeadingDeg == null),
            FlightFinal.Dock => last.IsObject,
            FlightFinal.Follow => last.IsObject && DistanceKm is > 0 and < double.PositiveInfinity,
            FlightFinal.Near => (last.IsObject || last.IsCoordinate) && (RadiusSource switch
            {
                "Objective" => !string.IsNullOrWhiteSpace(ObjectiveId),
                "Manual" => DistanceKm is > 0 and < double.PositiveInfinity,
                _ => false
            }),
            _ => false
        };
    }
}

/// <summary>MeetingMs counts down from ContactMs to capture or the start of final matching.
/// A compound curve is sampled from its original pose across ticks and save/load.</summary>
public sealed record InterceptCourse(double Rate, double TurnMs, long ContactMs, double SpeedKmS,
    double TurnDegS, double TargetDirection, double TargetSpeedKmS, bool LinearTarget,
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] ApproachRoute? Curve = null);

/// <summary>Committed meeting approach. Direction is -1 for left, +1 for right.
/// A null curve type denotes a turn followed by a tangent.</summary>
public sealed record MeetingTurnLock(int Direction, string? CurveType, long RemainingMs)
{
    public const long DurationMs = 5000;
}

/// <summary>Confirmed order only. A rejected replacement belongs in CommandResults.</summary>
public sealed record FlightState(
    string Id, string ObjectId, string ModuleId, FlightRequest Request,
    string? TargetId = null, double? X = null, double? Y = null,
    FlightAxes Axes = FlightAxes.Both, FlightStatus Status = FlightStatus.Running,
    string Phase = "Start", string? Reason = null, long RemainingMs = 0, int Index = 0,
    double? LeaderHeading = null, double? ErrorKm = null, double? RelativeKmS = null,
    long NoProgressMs = 0, bool Correcting = false, double? MeetingX = null, double? MeetingY = null,
    long? MeetingMs = null, bool AutoDockAvailable = false, string? DockReason = null, double DockRangeKm = 200,
    long HorizonMs = 600000, double? SpeedLimitKmS = null, double TravelledKm = 0, string? DockRequestId = null,
    long EscapeRemainingMs = 60000, bool Slowed = false, bool ZoneHandled = false, string? TimeReason = null,
    FlightState? SuspendedRoute = null, double? InterceptHeading = null, double? InterceptSpeedKmS = null,
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] double? PilotTargetMps = null,
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] ApproachRoute? PassRoute = null,
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] InterceptCourse? CoastCourse = null,
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] MeetingTurnLock? TurnLock = null,
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] GuidanceSlice? Slice = null,
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] WaypointBrakeArc? BrakeArc = null);

/// <summary>Committed coordinate path. The first arc ends in a straight leg or an opposite turn.</summary>
public sealed record WaypointBrakeArc(double DegreesPerKm, double TurnKm, double DistanceKm,
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)] bool Reverse = false);

/// <summary>Origin of an unfinished physical steering sample, independent of presentation ticks.</summary>
public sealed record GuidanceSlice(long StartMs, long ElapsedMs, double DistanceKm,
    GuidancePose Ship, GuidancePose End, GuidancePose? Target, double? PresetMps,
    long RemainingMs, double? Bearing, MeetingTurnLock? TurnLock, MeetingTurnLock? PreviousTurn,
    double Acceleration, double Brake, double MaxSpeed, double TurnRate,
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)] bool WasCorrecting = false);

public readonly record struct GuidancePose(double X, double Y, double Speed, double Heading);

public sealed record FlightFrame(FlightState State, ObjectMotionSnapshot Ship, ObjectMotionSnapshot? Target,
    double AccelerationKmS2, double BrakeKmS2, double MaxSpeedKmS, double TurnDegS, long MotionTimeMs, long DeltaMs);

public sealed record FlightStep(ObjectMotionSnapshot Ship, FlightState State, double DistanceKm, long UsedMs);

/// <summary>Free fuel excludes reservations. Coverage belongs only to the identified voyage.</summary>
public sealed record FlightFuelBasis(decimal? FreeKg = null, decimal? KmPerKg = null,
    decimal? ReservedKg = null, string? VoyageId = null, string? DestinationId = null,
    decimal? CoveredKm = null, string? Reason = null, string? BoundaryId = null, double? BoundaryKm = null);

/// <summary>A read-only projection. Motion and calendar durations are in milliseconds.</summary>
public sealed record FlightEstimate(double? DistanceKm = null, long? MotionMs = null, long? CalendarMs = null,
    decimal? CostKg = null, decimal? FreeAfterKg = null, decimal? ReservedAfterKg = null, decimal? MissingKg = null,
    string? Reason = null);
