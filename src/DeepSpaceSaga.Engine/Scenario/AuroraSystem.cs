using System.Collections.Immutable;
using DeepSpaceSaga.Contracts;

namespace DeepSpaceSaga.Engine.Scenario;

public sealed record AuroraOrbit(string Id, AuroraBodyKind Kind, OrbitalElements Elements);
public sealed record AuroraSatellite(string Id, string ParentId, OrbitalElements Elements);
public sealed record AuroraSite(string Id, double X, double Y);

/// <summary>Materialized once. Satellite elements are relative to their giant.</summary>
public sealed record AuroraSystem(ulong Seed, BeltMapData Belt, ImmutableArray<AuroraOrbit> Bodies,
    ImmutableArray<AuroraSatellite> Satellites, AuroraSite Base, AuroraSite Wrecks)
{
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
            bodies.Add(new(id, AuroraBodyKind.GasGiant, Orbit(24000 + i * 8400, 1100 + i * 750)));
            int count = random.NextInt(0, 13);
            for (int j = 1; j <= count; j++)
                moons.Add(new($"{id}-M{j}", id, Orbit(450 + j * 160, 3 + j * 2)));
        }
        for (int i = 0; i < 8; i++)
            bodies.Add(new($"AR-P{i + 1}", AuroraBodyKind.MinorPlanet, Orbit(13100 + 1350 * i, 520 + 55 * i)));
        return new(seed, new("AR-BELT", 12500, 23500, random.Next()), bodies.ToImmutable(), moons.ToImmutable(),
            new("AR-BASE", 11120, 9840), new("AR-WRECKS", 10012, 20008));
    }

    internal static AuroraSystem Restore(AuroraSystem? saved, ulong seed)
    {
        if (saved is null || saved.Seed != seed || saved.Bodies.IsDefault || saved.Satellites.IsDefault ||
            saved.Belt is not { Id: "AR-BELT", InnerRadius: 12500, OuterRadius: 23500 } ||
            saved.Base is not { Id: "AR-BASE", X: 11120, Y: 9840 } || saved.Wrecks is not { Id: "AR-WRECKS", X: 10012, Y: 20008 } ||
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
