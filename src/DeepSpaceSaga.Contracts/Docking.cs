using System.Collections.Immutable;

namespace DeepSpaceSaga.Contracts;

/// <summary>One-based berth. Bit 0 marks berth 01. Angle is in [0,360000).</summary>
public sealed record DockPermit(string AttemptId, string ShipId, string StationId, int Dock, int BusyMask,
    int OffsetSign, int AngleMilliDeg, int StationDegPerSec, long Fee);

/// <summary>Only finish carries inputs. Retry, cancel and finish refer to the current attempt.</summary>
public sealed record DockRequest(string Operation, string? AttemptId, ImmutableArray<DockInput> Inputs);
public sealed record DockInput(long AtMs, string Key, int? SpeedTenths = null);
