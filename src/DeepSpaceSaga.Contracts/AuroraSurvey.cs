using System.Collections.Immutable;

namespace DeepSpaceSaga.Contracts;

public enum AuroraBodyKind { Earthlike, GasGiant, MinorPlanet }
public enum SurveySource { ShipSurvey, FleetBeacon, StationEmission }

public sealed record SurveyBody(string Id, AuroraBodyKind Kind, double X, double Y, SurveySource Source);
public sealed record SurveySignal(string Id, double X, double Y, SurveySource Source);
public sealed record AuroraSurvey(ImmutableArray<SurveyBody> RevealedBodies, SurveySignal LocalBeacon, SurveySignal StationSignal);

/// <summary>Straight-line fuel comparison from the current position, without navigation reserves.</summary>
public sealed record ChapterBeaconRange(decimal ToCenterKg, decimal ViaCenterToPortKg, decimal AvailableKg);
