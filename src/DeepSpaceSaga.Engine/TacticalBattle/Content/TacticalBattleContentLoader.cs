using System.Collections.Immutable;
using System.Reflection;
using System.Text.Json;
using System.Text.Json.Serialization;
using DeepSpaceSaga.Engine.Content;

namespace DeepSpaceSaga.Engine.TacticalBattle.Content;

internal sealed record TacticalBattleContentIssue(string File, string Field, string Message);
internal sealed class TacticalBattleContentException(TacticalBattleContentIssue issue)
    : ContentException($"{issue.File}: {issue.Field}: {issue.Message}")
{
    public TacticalBattleContentIssue Issue { get; } = issue;
}
internal sealed record TacticalBattleAvailability(TacticalBattleCatalog? Catalog, TacticalBattleContentIssue? Error)
{
    public bool IsAvailable => Catalog is not null;
    public static TacticalBattleAvailability Available(TacticalBattleCatalog catalog) => new(catalog, null);
    public static TacticalBattleAvailability Unavailable(string file, string field, string message) => new(null, new(file, field, message));
}

internal static class TacticalBattleContentLoader
{
    private static readonly JsonSerializerOptions Options = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        UnmappedMemberHandling = JsonUnmappedMemberHandling.Disallow
    };

    public static TacticalBattleCatalog Load(string folder)
    {
        var roots = new Dictionary<string, JsonElement>(StringComparer.Ordinal);
        var rules = Read<TacticalRules>(FileRoot("rules.json"), "rules.json", "$");
        const string forecast = "../TacticalForecast.json";
        if (File.Exists(Path.Combine(folder, forecast)))
            rules = rules with { Modifiers = ParseModifiers(FileRoot(forecast)) };
        var aiRoot = FileRoot("ai.json");
        Require(aiRoot.ValueKind == JsonValueKind.Object && aiRoot.EnumerateObject().All(p =>
            new[] { "tactics", "roles", "pursuit", "striker", "interceptor", "commander", "leash", "tail", "fighter" }.Contains(p.Name, StringComparer.Ordinal)),
            "ai.json", "$", "Unknown AI field or invalid object.");
        var ai = new BattleAi(
            Named<BattleTactic>(Property(aiRoot, "tactics", "ai.json", "$"), "ai.json", "$.tactics"),
            Named<BattleRole>(Property(aiRoot, "roles", "ai.json", "$"), "ai.json", "$.roles"),
            Ai<PursuitSettings>("pursuit"), Ai<StrikerSettings>("striker"), Ai<InterceptorSettings>("interceptor"),
            Ai<CommanderSettings>("commander"), Ai<LeashSettings>("leash"), Ai<TailSettings>("tail"), Ai<FighterSettings>("fighter"));
        var pilotsRoot = FileRoot("pilots.json");
        Require(pilotsRoot.ValueKind == JsonValueKind.Object, "pilots.json", "$", "Expected object.");
        var pilots = new OrderedBattleCatalog<BattlePilot>(pilotsRoot.EnumerateObject().Select(p =>
        {
            string field = "$." + p.Name;
            Require(!string.IsNullOrWhiteSpace(p.Name), "pilots.json", field, "Pilot ID must not be empty.");
            Require(p.Value.ValueKind == JsonValueKind.Object, "pilots.json", field, "Expected pilot object.");
            Require(p.Value.EnumerateObject().All(v => v.Name is "name" or "accuracy" or "maneuver" or "initiative" or "gender" or "portraitAssetId"), "pilots.json", field, "Unknown pilot field.");
            string name = Property(p.Value, "name", "pilots.json", field).ValueKind == JsonValueKind.String
                ? p.Value.GetProperty("name").GetString()! : throw Error("pilots.json", field + ".name", "Expected name.");
            var initiative = Skill(Property(p.Value, "initiative", "pilots.json", field), field + ".initiative");
            Require(initiative.Minimum >= 0 && initiative.Maximum <= 100, "pilots.json", field + ".initiative", "Initiative must be in [0,100].");
            DeepSpaceSaga.Contracts.CrewGender? gender = null;
            string? portrait = null;
            if (p.Value.TryGetProperty("portraitAssetId", out var asset) || p.Value.TryGetProperty("gender", out _))
            {
                var sex = Property(p.Value, "gender", "pilots.json", field);
                if (sex.ValueKind != JsonValueKind.String || !Enum.TryParse<DeepSpaceSaga.Contracts.CrewGender>(sex.GetString(), out var parsed) ||
                    !Enum.IsDefined(parsed)) throw Error("pilots.json", field + ".gender", "Expected a known pilot gender.");
                gender = parsed;
                portrait = asset.ValueKind == JsonValueKind.String ? asset.GetString() : null;
                Require(portrait is not null && portrait.StartsWith("Images/Persons/", StringComparison.Ordinal) &&
                    portrait.EndsWith(".png", StringComparison.OrdinalIgnoreCase) && !portrait.Contains('\\') && !portrait.Contains(':') &&
                    !portrait.Split('/').Any(part => part is "" or "." or ".."), "pilots.json", field + ".portraitAssetId", "Expected a relative person PNG.");
            }
            return (p.Name, new BattlePilot(name, Skill(Property(p.Value, "accuracy", "pilots.json", field), field + ".accuracy"),
                Skill(Property(p.Value, "maneuver", "pilots.json", field), field + ".maneuver"))
            { Initiative = initiative, PortraitAssetId = portrait, Gender = gender });
        }));
        var catalog = new TacticalBattleCatalog(rules, ai, DirectoryCatalog<BattleFrame>("Frames"),
            DirectoryCatalog<BattleWeapon>("Modules/Weapons"), DirectoryCatalog<BattleEngine>("Modules/Engines"),
            DirectoryCatalog<BattleShield>("Modules/Shields"), DirectoryCatalog<BattleDecoy>("Modules/Decoys"), DirectoryCatalog<BattleArmor>("Modules/Armor"), pilots,
            Named<BattleLayout>(FileRoot("layouts.json"), "layouts.json", "$"),
            new(Named<BattleScenario>(FileRoot("scenarios.json"), "scenarios.json", "$").Entries.Select(e => (e.Id, NormalizeScenario(e.Value)))));
        Validate(catalog, aiRoot, name => FileRoot(name));
        return catalog;

        JsonElement FileRoot(string relative)
        {
            if (roots.TryGetValue(relative, out var cached)) return cached;
            string path = Path.Combine(folder, relative);
            try
            {
                using var document = JsonDocument.Parse(File.ReadAllText(path));
                ValidateJson(document.RootElement, relative, "$");
                var copy = document.RootElement.Clone();
                roots.Add(relative, copy);
                return copy;
            }
            catch (JsonException ex) { throw Error(relative, ex.Path ?? "$", ex.Message); }
            catch (IOException ex) { throw Error(relative, "$", ex.Message); }
            catch (UnauthorizedAccessException ex) { throw Error(relative, "$", ex.Message); }
        }
        T Ai<T>(string key) => Read<T>(Property(aiRoot, key, "ai.json", "$"), "ai.json", "$." + key);
        OrderedBattleCatalog<T> DirectoryCatalog<T>(string relative)
        {
            string[] files;
            try { files = Directory.GetFiles(Path.Combine(folder, relative), "*.json"); }
            catch (IOException ex) { throw Error(relative, "$", ex.Message); }
            catch (UnauthorizedAccessException ex) { throw Error(relative, "$", ex.Message); }
            Require(files.Length > 0, relative, "$", "Catalog must not be empty.");
            return new(files.OrderBy(Path.GetFileName, StringComparer.Ordinal).Select(path =>
            {
                string id = Path.GetFileNameWithoutExtension(path);
                string file = relative + "/" + Path.GetFileName(path);
                Require(!string.IsNullOrWhiteSpace(id), file, "$.id", "Catalog ID must not be empty.");
                var element = FileRoot(file);
                Require(element.ValueKind == JsonValueKind.Object && element.TryGetProperty("id", out var found)
                    && found.ValueKind == JsonValueKind.String && found.GetString() == id, file, "$.id", "ID must equal filename.");
                return (id, Read<T>(element, file, "$"));
            }));
        }
    }

    public static TacticalBattleAvailability FromSettings(string settingsFile, string basePath, JsonElement path)
    {
        if (path.ValueKind != JsonValueKind.String || string.IsNullOrWhiteSpace(path.GetString()))
            return TacticalBattleAvailability.Unavailable(settingsFile, "typeData.tacticalBattle", "Battle content path is absent or invalid.");
        try
        {
            string folder = Path.GetFullPath(Path.Combine(basePath, path.GetString()!));
            if (!Directory.Exists(folder))
                return TacticalBattleAvailability.Unavailable(settingsFile, "typeData.tacticalBattle", "Battle content directory does not exist: " + folder);
            return TacticalBattleAvailability.Available(Load(folder));
        }
        catch (TacticalBattleContentException ex) { return new(null, ex.Issue); }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or ArgumentException or NotSupportedException)
        { return TacticalBattleAvailability.Unavailable(settingsFile, "typeData.tacticalBattle", ex.Message); }
    }

    private static OrderedBattleCatalog<T> Named<T>(JsonElement element, string file, string field)
    {
        Require(element.ValueKind == JsonValueKind.Object, file, field, "Expected ordered object catalog.");
        Require(element.EnumerateObject().All(p => !string.IsNullOrWhiteSpace(p.Name)), file, field, "Catalog ID must not be empty.");
        return new(element.EnumerateObject().Select(p => (p.Name, Read<T>(p.Value, file, field + "." + p.Name))));
    }

    internal static DeepSpaceSaga.Contracts.TacticalModifierRules ParseModifiers(JsonElement root)
    {
        const string file = "TacticalForecast.json";
        ValidateJson(root, file, "$");
        var modifiers = Read<DeepSpaceSaga.Contracts.TacticalModifierRules>(root, file, "$");
        foreach (var item in root.EnumerateObject())
        {
            double value = item.Value.GetDouble();
            bool valid = item.Name switch
            {
                "rearKillWeight" or "rearDisableWeight" => value is >= 1 and <= double.MaxValue * .5,
                "aimSpeedFraction" or "aimDamageFactor" => value is >= 0 and <= 1,
                "aimTurn" or "trackTurn" => value is >= 0 and <= 180,
                "aimBonus" => value is >= 0 and <= 100,
                "trackStep" => value is > 0 and <= 100,
                "trackCap" => value >= modifiers.TrackStep && value <= 100,
                _ => value > 0
            };
            Require(double.IsFinite(value) && valid, file, "$." + item.Name, "Invalid forecast parameter.");
        }
        return modifiers;
    }

    private static T Read<T>(JsonElement element, string file, string field)
    {
        ValidateShape(element, typeof(T), file, field);
        try { return JsonSerializer.Deserialize<T>(element, Options)!; }
        catch (JsonException ex) { throw Error(file, field + (ex.Path is { } p ? p.TrimStart('$') : ""), ex.Message); }
    }

    private static void ValidateShape(JsonElement element, Type type, string file, string field)
    {
        if (type == typeof(string))
        {
            Require(element.ValueKind == JsonValueKind.String, file, field, "Expected string.");
            return;
        }
        if (Nullable.GetUnderlyingType(type) is { } underlying)
        {
            if (element.ValueKind == JsonValueKind.Null) return;
            type = underlying;
        }
        if (type.IsGenericType && type.GetGenericTypeDefinition() == typeof(ImmutableArray<>))
        {
            Require(element.ValueKind == JsonValueKind.Array, file, field, "Expected array.");
            int index = 0;
            foreach (var child in element.EnumerateArray()) ValidateShape(child, type.GetGenericArguments()[0], file, $"{field}[{index++}]");
            return;
        }
        if (type != typeof(DeepSpaceSaga.Contracts.TacticalModifierRules) &&
            (type.Namespace != typeof(TacticalRules).Namespace || type.IsValueType)) return;
        Require(element.ValueKind == JsonValueKind.Object, file, field, "Expected object.");
        if (type == typeof(TacticalRules) && element.TryGetProperty("modifiers", out _))
            throw Error(file, "$.modifiers", "Use TacticalForecast.json.");
        var constructor = type.GetConstructors().OrderByDescending(c => c.GetParameters().Length).First();
        foreach (var parameter in constructor.GetParameters())
        {
            string key = JsonNamingPolicy.CamelCase.ConvertName(parameter.Name!);
            if (!element.TryGetProperty(key, out var value))
            {
                if (type == typeof(BattleSide) && key == "carrier" && element.TryGetProperty("carriers", out _)) continue;
                Require(parameter.HasDefaultValue, file, field + "." + key, "Required field is missing.");
                continue;
            }
            if (value.ValueKind == JsonValueKind.Null)
            {
                Require(new NullabilityInfoContext().Create(parameter).ReadState == NullabilityState.Nullable,
                    file, field + "." + key, "Field must not be null.");
                continue;
            }
            ValidateShape(value, parameter.ParameterType, file, field + "." + key);
        }
    }

    private static void ValidateJson(JsonElement element, string file, string field)
    {
        if (element.ValueKind == JsonValueKind.Number)
            Require(element.TryGetDouble(out double value) && double.IsFinite(value), file, field, "Number must be finite.");
        if (element.ValueKind == JsonValueKind.Object)
        {
            var names = new List<string>();
            foreach (var property in element.EnumerateObject())
            {
                Require(!names.Contains(property.Name, StringComparer.Ordinal), file, field + "." + property.Name, "Duplicate field.");
                names.Add(property.Name);
                ValidateJson(property.Value, file, field + "." + property.Name);
            }
        }
        else if (element.ValueKind == JsonValueKind.Array)
        {
            int index = 0;
            foreach (var child in element.EnumerateArray()) ValidateJson(child, file, $"{field}[{index++}]");
        }
    }

    private static PilotSkill Skill(JsonElement element, string field)
    {
        if (element.ValueKind == JsonValueKind.Number && element.TryGetInt32(out int fixedValue)) return PilotSkill.Fixed(fixedValue);
        Require(element.ValueKind == JsonValueKind.Array && element.GetArrayLength() == 2, "pilots.json", field, "Expected integer or [min,max].");
        Require(element[0].ValueKind == JsonValueKind.Number && element[0].TryGetInt32(out _)
            && element[1].ValueKind == JsonValueKind.Number && element[1].TryGetInt32(out _), "pilots.json", field, "Skill endpoints must be integers.");
        int lo = element[0].GetInt32(), hi = element[1].GetInt32();
        Require(lo <= hi, "pilots.json", field, "Skill minimum exceeds maximum.");
        return PilotSkill.Range(lo, hi);
    }

    private static void Validate(TacticalBattleCatalog c, JsonElement aiRoot, Func<string, JsonElement> root)
    {
        var r = c.Rules;
        Require(r.Consciousness.Start >= 0 && r.Consciousness.Max >= r.Consciousness.Start
            && r.Consciousness.RecoveryPerTurn >= 0, "rules.json", "$.consciousness", "Invalid consciousness limits.");
        Require(r.Evasion.HitPenalty >= 0 && r.Evasion.Cost >= 0 && r.Evasion.MinConsciousness >= 0
            && r.Evasion.MinConsciousness <= r.Consciousness.Max && Unit(r.Evasion.AiHullFraction),
            "rules.json", "$.evasion", "Invalid evasion rules.");
        Require(Unit(r.Decoy.AiThreatChance), "rules.json", "$.decoy.aiThreatChance", "Expected fraction in [0,1].");
        var anomaly = r.Anomalies;
        Require(anomaly.Background >= 0 && anomaly.ZoneEdge > anomaly.Background, "rules.json", "$.anomalies.zoneEdge/background", "Zone edge must exceed nonnegative background.");
        Require(anomaly.AbsorbSamples >= 1 && anomaly.MaxAttempts >= 0 && anomaly.AiDustSearch >= 1,
            "rules.json", "$.anomalies.absorbSamples/maxAttempts/aiDustSearch", "Invalid sample or search counts.");
        Require(anomaly.Clearance >= 0 && Unit(anomaly.BandFraction), "rules.json", "$.anomalies.clearance/bandFraction", "Invalid clearance or band fraction.");
        foreach (var (name, values) in new[] { ("heatCount", anomaly.HeatCount), ("dustCount", anomaly.DustCount), ("clumps", anomaly.Clumps) })
            Require(values.Length == 2 && values[0] >= 0 && values[1] >= values[0], "rules.json", "$.anomalies." + name, "Expected nonnegative ordered integer range.");
        foreach (var (name, values, positive) in new[] { ("spread", anomaly.Spread, true), ("clumpAmp", anomaly.ClumpAmp, false),
            ("clumpSigmaX", anomaly.ClumpSigmaX, true), ("clumpSigmaY", anomaly.ClumpSigmaY, true) })
            Require(values.Length == 2 && (positive ? values[0] > 0 : values[0] >= 0) && values[1] >= values[0],
                "rules.json", "$.anomalies." + name, "Expected ordered positive geometry or nonnegative amplitude range.");
        Require(anomaly.CenterSpread.Length == 2 && anomaly.CenterSpread.All(value => value >= 0),
            "rules.json", "$.anomalies.centerSpread", "Expected two nonnegative center-spread coordinates.");
        Require(r.Version == "4.0", "rules.json", "$.version", "Expected V4.0.");
        Require(r.Substeps > 0 && r.SeriesTurnCap > 0, "rules.json", "$.substeps/seriesTurnCap", "Counts must be positive.");
        Require(Unit(r.TurnAtMaxSpeedFraction) && Unit(r.Disabled.HullFraction) && Unit(r.Systems.EngineDamagedFactor), "rules.json", "$", "Fractions must be in [0,1].");
        Require(r.DeployScatter.Xy >= 0 && r.DeployScatter.CourseDeg >= 0, "rules.json", "$.deployScatter", "Scatter must not be negative.");
        Require(r.Hit.MinChance >= 0 && r.Hit.MaxChance <= 100 && r.Hit.MinChance <= r.Hit.MaxChance, "rules.json", "$.hit", "Invalid chance limits.");
        Require(r.Rear.ArcHalfDeg is >= 0 and <= 180 && r.Hit.RearBonusArcDeg is >= 0 and <= 180, "rules.json", "$.rear/hit", "Invalid arc.");
        Require(r.Systems.MinHullLoss >= 0 && !r.Systems.Table.IsEmpty && r.Systems.Table.All(e => e.Weight >= 0)
            && r.Systems.Table.Any(e => e.Weight > 0), "rules.json", "$.systems", "Invalid system damage table.");
        for (int i = 0; i < r.Systems.Table.Length; i++)
        {
            string effect = r.Systems.Table[i].Effect;
            Require(effect is "weaponJammed" or "engineDamaged", "rules.json", $"$.systems.table[{i}].effect",
                "Expected weaponJammed or engineDamaged.");
        }
        Require(c.Frames.Contains(TacticalBattleConstants.CarrierFrame), "Frames", "$.carrier", "Carrier frame is required.");
        foreach (var (id, frame) in c.Frames.Entries)
        {
            string file = $"Frames/{id}.json";
            Require(frame.ModuleSlots >= 0, file, "$.moduleSlots", "Slots must not be negative.");
            Require(frame.Hull > 0, file, "$.hull", "Hull must be positive.");
            if (id == TacticalBattleConstants.CarrierFrame)
            {
                Require(frame.Maneuver is not null, file, "$.maneuver", "Carrier maneuver integer is required.");
                continue;
            }
            var element = root(file);
            foreach (string key in new[] { "frameMassKg", "referenceMassKg", "minSpeed", "maxSpeedCap", "turnCapDeg", "engineSlots" }) Property(element, key, file, "$");
            Require(frame.FrameMassKg > 0 && frame.ReferenceMassKg > 0, file, "$.frameMassKg/referenceMassKg", "Masses must be positive.");
            Require(frame.MinSpeed >= 0 && frame.MaxSpeedCap >= frame.MinSpeed && frame.TurnCapDeg > 0, file, "$.minSpeed/maxSpeedCap/turnCapDeg", "Invalid movement limits.");
            Require(frame.EngineSlots > 0 && frame.ShieldSlots >= 0, file, "$.engineSlots/shieldSlots", "Invalid slots.");
            Require(frame.AmmoCapacity > 0, file, "$.ammoCapacity", "Armed frames must have a positive ammo capacity.");
        }
        foreach (var (id, w) in c.Weapons.Entries)
        {
            string file = $"Modules/Weapons/{id}.json";
            Require(w.DamageMin >= 0 && w.DamageMax >= w.DamageMin, file, "$.damageMin/damageMax", "Invalid damage range.");
            Require(w.Piercing >= 0 && w.MassKg >= 0 && w.Tier >= 0, file, "$.piercing/massKg/tier", "Negative equipment value.");
            Require(w.ArcDeg is > 0 and <= 180 && w.Range > 0 && Unit(w.RearKillChance), file, "$.arcDeg/range/rearKillChance", "Invalid weapon geometry or probability.");
        }
        foreach (var (id, e) in c.Engines.Entries)
            Require(e.SpeedBonus >= 0 && e.SpeedChange >= 0 && e.TurnDeg >= 0 && e.MassKg >= 0, $"Modules/Engines/{id}.json", "$", "Negative engine value.");
        foreach (var (id, s) in c.Shields.Entries)
            Require(s.Defense >= 0 && s.MassKg >= 0 && s.Tier >= 0, $"Modules/Shields/{id}.json", "$", "Negative shield value.");
        foreach (var (id, d) in c.Decoys.Entries)
            Require(d.Charges >= 1 && d.MissFactor >= 1 && d.MassKg >= 0 && d.Tier >= 0,
                $"Modules/Decoys/{id}.json", "$", "Invalid decoy charges, multiplier, mass or tier.");
        foreach (var (id, a) in c.Armor.Entries)
            Require(a.Armor >= 0 && a.MassKg >= 0 && a.Tier >= 0, $"Modules/Armor/{id}.json", "$", "Negative armor value.");
        Require(c.Layouts.Count > 0 && c.Pilots.Count > 0 && c.Scenarios.Count > 0 && c.Ai.Tactics.Count > 0, "layouts/pilots/scenarios/ai.json", "$", "Catalogs must not be empty.");
        foreach (var (id, layout) in c.Layouts.Entries)
        {
            string field = "$." + id;
            Require(c.Frames.Contains(layout.Class), "layouts.json", field + ".class", "Unknown frame.");
            Require(c.Armor.Contains(layout.Armor), "layouts.json", field + ".armor", "Unknown armor.");
            Require(layout.Hull is null or > 0, "layouts.json", field + ".hull", "Hull must be positive.");
            var frame = c.Frames[layout.Class];
            if (layout.Module is { } module)
                Require(c.Decoys.Contains(module) && frame.ModuleSlots > 0 && layout.Class != TacticalBattleConstants.CarrierFrame,
                    "layouts.json", field + ".module", "Unknown module or no available drone module slot.");
            if (layout.Class == TacticalBattleConstants.CarrierFrame)
                Require(layout.Weapon is null && layout.Engines.IsEmpty && layout.Shield is null && (layout.ShieldCount ?? 0) == 0, "layouts.json", field, "Carrier must not mount weapons, engines or shields.");
            else
            {
                Require(layout.Weapon is not null && c.Weapons.Contains(layout.Weapon), "layouts.json", field + ".weapon", "Drone weapon is required.");
                Require(layout.Engines.Length >= 1 && layout.Engines.Length <= frame.EngineSlots, "layouts.json", field + ".engines", "Engine slot count exceeded.");
            }
            foreach (string engine in layout.Engines) Require(c.Engines.Contains(engine), "layouts.json", field + ".engines", "Unknown engine.");
            if (layout.Shield is { } shield)
            {
                Require(c.Shields.Contains(shield), "layouts.json", field + ".shield", "Unknown shield.");
                int count = layout.ShieldCount ?? TacticalBattleConstants.DefaultShieldCount;
                Require(count >= 0 && count <= frame.ShieldSlots, "layouts.json", field + ".shieldCount", "Shield slot count exceeded.");
            }
            else Require((layout.ShieldCount ?? 0) == 0, "layouts.json", field + ".shieldCount", "No shield requires zero count.");
        }
        var ai = c.Ai;
        Require(ai.Pursuit.SlowForTurnSteps > 0 && ai.Tail.SpeedSteps > 0 && ai.Tail.TurnSteps > 0
            && ai.Fighter.BreakAfterTurns > 0 && ai.Fighter.ExtendTurns > 0, "ai.json", "$", "AI step counts must be positive integers.");
        Require(Unit(ai.Tail.Chance) && ai.Tail.RangeFactor > 0 && ai.Tail.ConeFactor > 0 && ai.Pursuit.SpeedFactor > 0
            && ai.Pursuit.AimErrorScale >= 0 && ai.Leash.Radius > 0, "ai.json", "$", "Invalid AI tuning.");
        Require(ai.Striker.AttackSpeed >= 0 && ai.Striker.BreakDistance >= 0 && ai.Striker.ExtendDistance > ai.Striker.BreakDistance,
            "ai.json", "$.striker", "Invalid striker distances or speed.");
        Require(ai.Interceptor.PatrolRadius >= 0 && ai.Interceptor.PatrolOrbitRadius >= 0 && ai.Interceptor.PatrolOrbitStepDeg > 0
            && ai.Interceptor.PatrolSpeed >= 0 && ai.Interceptor.ScreenDistance >= 0 && ai.Interceptor.ScreenHold >= 0
            && ai.Interceptor.EngageFactor >= 0 && Unit(ai.Interceptor.OrbitTurnFraction), "ai.json", "$.interceptor", "Invalid interceptor tuning.");
        Require(ai.Commander.MaxInterceptors >= 0 && ai.Commander.ExtraInterceptors >= 0 && ai.Commander.MinRoleTurns >= 0
            && ai.Commander.ThreatTurns > 0 && ai.Commander.ThreatRadius >= 0 && ai.Commander.ThreatHeadingDeg is >= 0 and <= 180
            && Unit(ai.Commander.StrikeWhenEnemyCarrierBelow), "ai.json", "$.commander", "Invalid commander tuning.");
        Require(ai.Tactics.Contains(ai.Commander.StartTactic) && !ai.Tactics[ai.Commander.StartTactic].Adaptive, "ai.json", "$.commander.startTactic", "Starting tactic must be fixed.");
        foreach (string role in TacticalBattleConstants.RoleOrder) Require(ai.Roles.Contains(role), "ai.json", "$.roles." + role, "Missing role.");
        foreach (var (id, tactic) in ai.Tactics.Entries)
        {
            Require(tactic.Striker >= 0 && tactic.Interceptor >= 0 && tactic.Fighter >= 0, "ai.json", "$.tactics." + id, "Role counts must not be negative.");
            if (!tactic.Adaptive)
                foreach (string role in TacticalBattleConstants.RoleOrder) Property(aiRoot.GetProperty("tactics").GetProperty(id), role, "ai.json", "$.tactics." + id);
        }
        foreach (var (id, scenario) in c.Scenarios.Entries)
        {
            string field = "$." + id;
            Require(scenario.Sides.Length == 2 && scenario.Sides[0].Id == "A" && scenario.Sides[1].Id == "B", "scenarios.json", field + ".sides", "Expected sides A, B in order.");
            var ids = new List<string>();
            foreach (var side in scenario.Sides)
            {
                Require(ai.Tactics.Contains(side.Tactic), "scenarios.json", field + ".sides.tactic", "Unknown tactic.");
                foreach (var carrier in side.CarrierGroup)
                {
                    Require(c.Layouts.Contains(carrier.Layout) && c.Layouts[carrier.Layout].Class == TacticalBattleConstants.CarrierFrame, "scenarios.json", field + ".carrier.layout", "Carrier layout required.");
                    AddId(carrier.Id);
                }
                Require(side.Drones.Length >= 1, "scenarios.json", field + ".drones", "Each side requires at least one drone.");
                foreach (var drone in side.Drones)
                {
                    AddId(drone.Id);
                    Require(c.Pilots.Contains(drone.Pilot), "scenarios.json", field + ".drones.pilot", "Unknown pilot.");
                    Require(c.Layouts.Contains(drone.Layout) && c.Layouts[drone.Layout].Class != TacticalBattleConstants.CarrierFrame, "scenarios.json", field + ".drones.layout", "Drone layout required.");
                    Require(drone.Speed >= 0, "scenarios.json", field + ".drones.speed", "Speed must not be negative.");
                }
            }
            if (scenario.Goal is { } goal)
            {
                Require(TacticalBattleConstants.SideOrder.Contains(goal.PlayerSide, StringComparer.Ordinal), "scenarios.json", field + ".goal.playerSide", "Unknown player side.");
                Require(Unit(goal.WinMaxOneLoss) && Unit(goal.WinNoLoss) && Unit(goal.Tolerance), "scenarios.json", field + ".goal", "Invalid goal fractions.");
                Require(goal.Seeds.Length == 2 && goal.Seeds[0] >= 1 && goal.Seeds[1] >= goal.Seeds[0], "scenarios.json", field + ".goal.seeds", "Expected positive inclusive seed interval.");
            }
            void AddId(string unitId)
            {
                Require(!string.IsNullOrWhiteSpace(unitId) && !ids.Contains(unitId, StringComparer.Ordinal), "scenarios.json", field + ".id", "Duplicate or empty unit ID.");
                ids.Add(unitId);
            }
        }
    }

    private static JsonElement Property(JsonElement element, string key, string file, string field)
    {
        Require(element.ValueKind == JsonValueKind.Object && element.TryGetProperty(key, out _), file, field + "." + key, "Required field is missing.");
        return element.GetProperty(key);
    }

    internal static BattleScenario NormalizeScenario(BattleScenario scenario)
    {
        if (scenario.Sides.IsDefaultOrEmpty) throw Error("scenarios.json", "sides", "Missing sides.");
        var identities = new SortedSet<string>(StringComparer.Ordinal);
        var sides = scenario.Sides.Select(side =>
        {
            var carriers = side.Carriers.IsDefault ? side.Carrier is null ? [] : ImmutableArray.Create(side.Carrier) : side.Carriers;
            Require(carriers.Length is >= 1 and <= 2, "scenarios.json", "carriers", "One or two carriers required.");
            Require(side.Carrier is null || side.Carrier == carriers[0], "scenarios.json", "carrier", "Conflicting legacy carrier and collection.");
            foreach (var carrier in carriers)
                Require(carrier is not null && !string.IsNullOrWhiteSpace(carrier.Id) && identities.Add(carrier.Id) &&
                    double.IsFinite(carrier.X) && double.IsFinite(carrier.Y) && double.IsFinite(carrier.Course), "scenarios.json", "carriers", "Invalid or duplicate carrier.");
            Require(!side.Drones.IsDefault, "scenarios.json", "drones", "Missing drones.");
            var drones = side.Drones.Select(drone =>
            {
                Require(drone is not null && !string.IsNullOrWhiteSpace(drone.Id) && identities.Add(drone.Id), "scenarios.json", "drones", "Invalid or duplicate drone.");
                string? origin = drone!.OriginCarrierId ?? (carriers.Length == 1 ? carriers[0].Id : null);
                Require(carriers.Any(c => c.Id == origin), "scenarios.json", "drones.originCarrierId", "Drone needs a carrier on its own side.");
                return drone with { OriginCarrierId = origin };
            }).ToImmutableArray();
            return side with { Carrier = carriers[0], Carriers = carriers, Drones = drones };
        }).ToImmutableArray();
        return scenario with { Sides = sides };
    }
    private static bool Unit(double value) => value is >= 0 and <= 1;
    private static TacticalBattleContentException Error(string file, string field, string message) => new(new(file, field, message));
    private static void Require(bool valid, string file, string field, string message)
    {
        if (!valid) throw Error(file, field, message);
    }
}
