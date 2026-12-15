using System.Collections.Immutable;
using DeepSpaceSaga.Contracts;
using DeepSpaceSaga.Motion;

namespace DeepSpaceSaga.Engine.Scenario;

public sealed record AuroraOrbit(string Id, AuroraBodyKind Kind, OrbitalElements Elements);
public sealed record AuroraSatellite(string Id, string ParentId, OrbitalElements Elements);
public sealed record AuroraSite(string Id, double X, double Y);

/// <summary>Materialized once. Satellite elements are relative to their giant.</summary>
public sealed record AuroraSystem(ulong Seed, BeltMapData Belt, ImmutableArray<AuroraOrbit> Bodies,
    ImmutableArray<AuroraSatellite> Satellites, AuroraSite Base, AuroraSite Wrecks)
{
    internal const int PortX = 10000, PortY = 20000, RouteLength = 10640;
    internal const int StartY = PortY + RouteLength;
    private const int OriginalBeltEdge = 23500;
    private const int BeltEdge = OriginalBeltEdge + RouteLength;
    // The materialized belt distinguishes existing Save22 systems without rewriting their objects.
    private int Extension => Belt.OuterRadius == OriginalBeltEdge ? 0 : RouteLength;
    internal int StationY => PortY - RouteLength + Extension;
    internal int BeaconY => StationY + RouteLength;

    // The authored job coordinates use the original port as their reference point.
    internal AuroraTarget Place(AuroraTarget target) =>
        target with { Y = target.Y + Extension };

    internal (SolarSystemMapSnapshot Map, AuroraSurvey Survey) Project(AuroraKnowledge knowledge,
        ImmutableArray<ObjectMotionSnapshot>.Builder objects, long motionMs)
    {
        var visible = knowledge.Bodies.ToHashSet(StringComparer.Ordinal);
        var bodies = ImmutableArray.CreateBuilder<SurveyBody>();
        var planets = ImmutableArray.CreateBuilder<PlanetMapData>();
        var orbits = ImmutableArray.CreateBuilder<OrbitMapData>();
        foreach (var body in Bodies)
        {
            if (!visible.Contains(body.Id)) continue;
            bool giant = body.Kind == AuroraBodyKind.GasGiant;
            var pose = OrbitalMotionMath.At(new(body.Id, 0, 0, 0, 0, ObjectType: SpaceObjectType.Planet,
                RenderObjectType: SpaceObjectType.Planet, DisplayName: body.Id), body.Elements, motionMs);
            objects.Add(pose);
            bodies.Add(new(body.Id, body.Kind, pose.X, pose.Y, SurveySource.ShipSurvey));
            planets.Add(new(body.Id, giant ? "Gas" : "Rocky", giant ? 380 : body.Kind == AuroraBodyKind.Earthlike ? 160 : 40));
            orbits.Add(new(body.Id, body.Elements));
        }
        objects.Add(new("AR-SUN", 0, 0, 0, 0, ObjectType: SpaceObjectType.Sun, RenderObjectType: SpaceObjectType.Sun));
        var signal = knowledge.Beacon;
        objects.Add(new(signal.Id, signal.X, signal.Y, 0, 0, ObjectType: "Beacon", RenderObjectType: "Beacon", DisplayName: "17b"));
        // No world seed or undiscovered orbit references in the client projection.
        return (new(1, 0, 72000 + Extension, [Belt], planets.ToImmutable(), orbits.ToImmutable()),
            new(bodies.ToImmutable(), signal, knowledge.Freeport));
    }

    internal static AuroraSystem Create(ulong seed)
    {
        var random = new SolarSystemGenerator.GeneratorRng(seed, "aurora/chapter-one", 0);
        OrbitalElements Orbit(int radius, int days) =>
            new(radius, radius, days * 86400000L, random.NextInt(0, 360), 0, 0, "clockwise");
        int giants = random.NextInt(3, 6);
        var bodies = ImmutableArray.CreateBuilder<AuroraOrbit>();
        var moons = ImmutableArray.CreateBuilder<AuroraSatellite>();
        bodies.Add(new("AR-TERRA", AuroraBodyKind.Earthlike, Orbit(8200, 365)));
        for (int i = 1; i <= giants; i++)
        {
            string id = $"AR-G{i}";
            bodies.Add(new(id, AuroraBodyKind.GasGiant, Orbit(24000 + RouteLength + i * 8400, 1100 + i * 750)));
            int count = random.NextInt(0, 13);
            for (int j = 1; j <= count; j++)
                moons.Add(new($"{id}-M{j}", id, Orbit(450 + j * 160, 3 + j * 2)));
        }
        for (int i = 0; i < 8; i++)
            bodies.Add(new($"AR-P{i + 1}", AuroraBodyKind.MinorPlanet, Orbit(13100 + 1350 * i, 520 + 55 * i)));
        return new(seed, new("AR-BELT", 12500, BeltEdge, random.Next()), bodies.ToImmutable(), moons.ToImmutable(),
            new("AR-BASE", PortX + 1120, PortY + 480), new("AR-WRECKS", PortX + 12, StartY + 8));
    }

    internal static AuroraSystem Restore(AuroraSystem? saved, ulong seed)
    {
        if (saved is null || saved.Seed != seed || saved.Bodies.IsDefault || saved.Satellites.IsDefault ||
            saved.Belt is not { Id: "AR-BELT", InnerRadius: 12500, OuterRadius: OriginalBeltEdge or BeltEdge } ||
            saved.Base != new AuroraSite("AR-BASE", PortX + 1120, saved.StationY + 480) ||
            saved.Wrecks != new AuroraSite("AR-WRECKS", PortX + 12, saved.BeaconY + 8) ||
            saved.Bodies.Any(b => b?.Elements == null || !Enum.IsDefined(b.Kind)) ||
            saved.Satellites.Any(s => s?.Elements == null) ||
            saved.Bodies.Count(b => b.Kind == AuroraBodyKind.Earthlike) != 1 ||
            saved.Bodies.Count(b => b.Kind == AuroraBodyKind.MinorPlanet) != 8 ||
            saved.Bodies.Count(b => b.Kind == AuroraBodyKind.GasGiant) is < 3 or > 5 ||
            saved.Satellites.GroupBy(s => s.ParentId).Any(g => g.Count() > 12 ||
                !saved.Bodies.Any(b => b.Id == g.Key && b.Kind == AuroraBodyKind.GasGiant)))
            throw new ScenarioException("Invalid Aurora system.");
        var ids = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        foreach (var (id, elements) in saved.Bodies.Select(b => (b.Id, b.Elements)).Concat(saved.Satellites.Select(s => (s.Id, s.Elements))))
        {
            if (string.IsNullOrWhiteSpace(id) || !id.StartsWith("AR-", StringComparison.Ordinal) || !ids.Add(id))
                throw new ScenarioException("Duplicate or invalid chapter orbit.");
            SolarSystemGeneration.ValidateOrbit(elements, id);
        }
        return saved;
    }
}
