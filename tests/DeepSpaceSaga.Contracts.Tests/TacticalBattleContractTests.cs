using System.Collections.Immutable;
using System.Text.Json;
using DeepSpaceSaga.Contracts;

namespace DeepSpaceSaga.Contracts.Tests;

public sealed class TacticalBattleContractTests
{
    [Fact]
    public void Slots_round_trip()
    {
        var unit = RoundTrip(Frame().Units[0] with
        {
            Slots = [new(TacticalSlotKind.Weapon, 0, "gun", "Gun", TacticalSlotState.Jammed),
                new(TacticalSlotKind.Engine, 1, "engine", "Engine", TacticalSlotState.Damaged, .5),
                new(TacticalSlotKind.Shield, 1, null, null, TacticalSlotState.Ok)],
            Build = Frame().Units[0].Build! with { EngineSlots = 2, ModuleSlots = 1 }
        });
        Assert.Equal(3, unit.Slots.Length); Assert.Equal(TacticalSlotState.Jammed, unit.Slots[0].State);
        Assert.Equal(.5, unit.Slots[1].Factor); Assert.Equal(1, unit.Slots[2].Factor); Assert.Null(unit.Slots[2].ModuleId);
        Assert.Equal(2, unit.Build!.EngineSlots); Assert.Equal(1, unit.Build.ModuleSlots);
        Assert.Equal(Enumerable.Range(0, 5), Enum.GetValues<TacticalSlotKind>().Select(k => (int)k));
        Assert.Equal(Enumerable.Range(0, 3), Enum.GetValues<TacticalSlotState>().Select(k => (int)k));
    }

    [Fact]
    public void OldPayloadsWithoutSlotsRemainReadable()
    {
        var node = System.Text.Json.Nodes.JsonNode.Parse(JsonSerializer.Serialize(Frame().Units[0]))!;
        node.AsObject().Remove("Slots"); node["Build"]!.AsObject().Remove("EngineSlots"); node["Build"]!.AsObject().Remove("ModuleSlots");
        var unit = JsonSerializer.Deserialize<TacticalUnitSnapshot>(node.ToJsonString())!;
        Assert.Empty(unit.Slots); Assert.Equal(0, unit.Build!.EngineSlots); Assert.Equal(0, unit.Build.ModuleSlots);
    }

    [Fact]
    public void Anomaly_fields_round_trip()
    {
        Assert.True(RoundTrip(Frame().Units[0] with { InDust = true }).InDust);
        var target = new TacticalTargetCandidateSnapshot("e", 10, 0, false, 0, .3) { Absorption = .4 };
        Assert.Equal(.4, RoundTrip(target).Absorption);
        var incoming = new TacticalIncomingShotSnapshot("s", "d", .3, 10, 0, false, 0) { Absorption = .4 };
        Assert.Equal(.4, RoundTrip(incoming).Absorption);
        var shot = RoundTrip(Frame().Shots[0] with { Absorption = .4, Absorbed = true, Hit = false, Damage = 0 });
        Assert.Equal(.4, shot.Absorption); Assert.True(shot.Absorbed); Assert.False(shot.Hit); Assert.Equal(0, shot.Damage);
        Assert.Equal(9, (int)TacticalFireSkipReason.InDust);
        Assert.Equal(25, (int)TacticalBattleRejectionCode.InDust);
        Assert.Equal(16, (int)TacticalBattleLogKind.ShotAbsorbed);
        var log = RoundTrip(new TacticalBattleLogEvent(1, 1, TacticalBattlePhase.Fire, TacticalBattleLogKind.ShotAbsorbed));
        Assert.Equal(TacticalBattleLogKind.ShotAbsorbed, log.Kind);
    }

    [Fact]
    public void OldPayloadsWithoutAnomalyFieldsRemainReadable()
    {
        var unit = System.Text.Json.Nodes.JsonNode.Parse(JsonSerializer.Serialize(Frame().Units[0]))!;
        unit.AsObject().Remove("InDust");
        Assert.False(JsonSerializer.Deserialize<TacticalUnitSnapshot>(unit.ToJsonString())!.InDust);
        var shot = System.Text.Json.Nodes.JsonNode.Parse(JsonSerializer.Serialize(Frame().Shots[0]))!;
        shot.AsObject().Remove("Absorption"); shot.AsObject().Remove("Absorbed");
        var oldShot = JsonSerializer.Deserialize<TacticalShotSnapshot>(shot.ToJsonString())!;
        Assert.Equal(0, oldShot.Absorption); Assert.False(oldShot.Absorbed);
        Assert.Null(oldShot.HitRoll);
        Assert.Null(oldShot.AbsorptionRoll);
        Assert.Equal(.125, RoundTrip(oldShot with { HitRoll = .125 }).HitRoll);
        Assert.Equal(0, JsonSerializer.Deserialize<TacticalTargetCandidateSnapshot>("""{"TargetId":"e","Chance":0.3}""")!.Absorption);
        Assert.Equal(0, JsonSerializer.Deserialize<TacticalIncomingShotSnapshot>("""{"ShooterId":"s","TargetId":"d","Chance":0.3}""")!.Absorption);
        Assert.Equal(8, (int)TacticalFireSkipReason.Evading);
        Assert.Equal(24, (int)TacticalBattleRejectionCode.DecoyUnavailable);
        Assert.Equal(15, (int)TacticalBattleLogKind.DecoyLaunched);
    }

    [Fact]
    public void OldPayloadsWithoutAnomaliesRemainReadable()
    {
        var old = System.Text.Json.Nodes.JsonNode.Parse(JsonSerializer.Serialize(Frame()))!;
        old.AsObject().Remove("Anomalies"); old["Rules"]!.AsObject().Remove("Anomalies");
        var legacy = JsonSerializer.Deserialize<TacticalBattleSnapshot>(old.ToJsonString())!;
        Assert.Empty(legacy.Anomalies); Assert.Null(legacy.Rules.Anomalies);
        var frame = RoundTrip(Frame() with
        {
            Anomalies = [new("heat-1", TacticalAnomalyKindCode.Heat,
            [new(1, 2, 100, 3, 4, .7)])],
            Rules = Frame().Rules with { Anomalies = new(170, 100, 200) }
        });
        var field = Assert.Single(frame.Anomalies);
        Assert.Equal("heat-1", field.Id); Assert.Equal(TacticalAnomalyKindCode.Heat, field.Kind);
        Assert.Equal(new TacticalClumpSnapshot(1, 2, 100, 3, 4, .7), Assert.Single(field.Clumps));
        Assert.Equal(new TacticalAnomalyRulesSnapshot(170, 100, 200), frame.Rules.Anomalies);
        Assert.Equal(0, (int)TacticalAnomalyKindCode.Heat); Assert.Equal(1, (int)TacticalAnomalyKindCode.Dust);
    }

    [Fact]
    public void Decoy_order_and_shot_fields_round_trip()
    {
        Assert.True(RoundTrip(new TacticalFireTarget("d", "e", Decoy: true)).Decoy);
        var shot = RoundTrip(Frame().Shots[0] with { Decoyed = true, ChanceWithoutDecoy = .47, Chance = .205 });
        Assert.True(shot.Decoyed);
        Assert.Equal(.47, shot.ChanceWithoutDecoy);
        Assert.Equal(.205, shot.Chance);
        var incoming = new TacticalIncomingShotSnapshot("s", "d", .47, 10, 0, false, 0) { ChanceIfDecoy = .205 };
        Assert.Equal(.205, RoundTrip(incoming).ChanceIfDecoy);
        var frame = RoundTrip(Frame() with { DecoysLaunched = ["d"], Rules = Frame().Rules with { Decoy = new(.4) } });
        Assert.Equal(new[] { "d" }, frame.DecoysLaunched);
        Assert.Equal(.4, frame.Rules.Decoy!.AiThreatChance);
        Assert.Equal(24, (int)TacticalBattleRejectionCode.DecoyUnavailable);
        Assert.Equal(23, (int)TacticalBattleRejectionCode.EvasionUnavailable);
    }

    [Fact]
    public void OldPayloadsWithoutDecoyFieldsRemainReadable()
    {
        var unit = Frame().Units[0];
        var payload = System.Text.Json.Nodes.JsonNode.Parse(JsonSerializer.Serialize(unit))!;
        payload.AsObject().Remove("DecoyCharges");
        payload["Build"]!.AsObject().Remove("DecoyId");
        payload["Build"]!.AsObject().Remove("DecoyName");
        payload["Build"]!.AsObject().Remove("DecoyMaxCharges");
        var old = JsonSerializer.Deserialize<TacticalUnitSnapshot>(payload.ToJsonString())!;
        Assert.Null(old.DecoyCharges);
        Assert.Null(old.Build!.DecoyId);
        Assert.Null(old.Build.DecoyName);
        Assert.Equal(0, old.Build.DecoyMaxCharges);
        Assert.False(JsonSerializer.Deserialize<TacticalFireTarget>("""{"DroneId":"d","TargetId":null}""")!.Decoy);
        Assert.Null(JsonSerializer.Deserialize<TacticalIncomingShotSnapshot>("""{"ShooterId":"s","TargetId":"d","Chance":0.5}""")!.ChanceIfDecoy);
        var legacyFrame = System.Text.Json.Nodes.JsonNode.Parse(JsonSerializer.Serialize(Frame()))!;
        legacyFrame.AsObject().Remove("DecoysLaunched");
        legacyFrame["Rules"]!.AsObject().Remove("Decoy");
        foreach (var value in legacyFrame["Shots"]!.AsArray())
        {
            value!.AsObject().Remove("Decoyed");
            value.AsObject().Remove("ChanceWithoutDecoy");
        }
        var restored = JsonSerializer.Deserialize<TacticalBattleSnapshot>(legacyFrame.ToJsonString())!;
        Assert.Empty(restored.DecoysLaunched);
        Assert.Null(restored.Rules.Decoy);
        Assert.False(restored.Shots[0].Decoyed);
        Assert.Null(restored.Shots[0].ChanceWithoutDecoy);
        var changed = RoundTrip(unit with
        {
            DecoyCharges = 0,
            Build = unit.Build! with
            { DecoyId = "decoy.t1", DecoyName = "Ловушки I", DecoyMaxCharges = 2 }
        });
        Assert.Equal(0, changed.DecoyCharges);
        Assert.Equal("decoy.t1", changed.Build!.DecoyId);
        Assert.Equal("Ловушки I", changed.Build.DecoyName);
        Assert.Equal(2, changed.Build.DecoyMaxCharges);
    }

    [Fact]
    public void Evade_order_and_skip_reason_round_trip()
    {
        Assert.True(RoundTrip(new TacticalFireTarget("d", null, true)).Evade);
        var incoming = new TacticalIncomingShotSnapshot("s", "d", 0.95, 10, 0, false, 0) { ChanceIfEvading = 0.9 };
        Assert.Equal(0.9, RoundTrip(incoming).ChanceIfEvading);
        Assert.True(RoundTrip(Frame().Shots[0] with { TargetEvading = true }).TargetEvading);
        Assert.Equal(TacticalFireSkipReason.Evading, RoundTrip(TacticalFireSkipReason.Evading));
        Assert.Equal(8, (int)TacticalFireSkipReason.Evading);
        Assert.Equal(23, (int)TacticalBattleRejectionCode.EvasionUnavailable);
        var rules = Frame().Rules with { Evasion = new(20, 10, 10, 5, 100) };
        Assert.Equal(rules, RoundTrip(rules));
    }

    [Fact]
    public void OldPayloadsWithoutEvasionFieldsRemainReadable()
    {
        Assert.False(JsonSerializer.Deserialize<TacticalFireTarget>("{\"DroneId\":\"d\",\"TargetId\":null}")!.Evade);
        Assert.Null(RoundTrip(Frame().Rules).Evasion);
        Assert.False(RoundTrip(Frame().Shots[0]).TargetEvading);
        Assert.Null(RoundTrip(new TacticalIncomingShotSnapshot("s", "d", 0.5, 10, 0, false, 0)).ChanceIfEvading);
    }

    [Fact]
    public void FireSequenceRoundTripPreservesOrderAndIndependentStepStates()
    {
        var frame = Frame();
        var before = frame.Units[0] with { Id = "Цель", Armor = 10, Hull = 65 };
        var first = before with { Armor = 0, Hull = 60 };
        var second = first with { Hull = 45 };
        var shot = frame.Shots[0] with { TargetId = "Цель", Damage = 15, Killed = false, LethalImpact = false };
        frame = frame with
        {
            BeforeSalvoUnits = [before],
            Units = [second],
            FireQueue = [new(0, "A80", 80), new(1, "B0", 0)],
            FireSteps = [new(0, "A80", "Цель", TacticalFireSkipReason.None, shot, [first],
                [new TacticalBattleLogEvent(100, 1, TacticalBattlePhase.Fire, TacticalBattleLogKind.DamageApplied,
                    Damage: new(5, 10, 1, 60)) { FireStepIndex = 0 }], null),
                new(1, "B0", "Цель", TacticalFireSkipReason.None, shot, [second], [], frame.Outcome)]
        };
        var restored = RoundTrip(frame);
        Assert.Equal(new[] { "A80", "B0" }, restored.FireQueue.Select(e => e.ShooterId));
        Assert.Equal(0, restored.FireQueue[1].Initiative);
        Assert.Equal(10, restored.BeforeSalvoUnits[0].Armor);
        Assert.Equal(60, restored.FireSteps[0].UnitsAfter[0].Hull);
        Assert.Equal(45, restored.FireSteps[1].UnitsAfter[0].Hull);
        Assert.Equal(0, restored.FireSteps[0].Events[0].FireStepIndex);
        Assert.Equal(5, restored.FireSteps[0].Events[0].Damage!.Hull);
        Assert.NotNull(restored.FireSteps[1].Outcome);
    }

    [Theory]
    [InlineData(TacticalFireSkipReason.NoTarget)]
    [InlineData(TacticalFireSkipReason.Withheld)]
    [InlineData(TacticalFireSkipReason.ShooterDestroyed)]
    [InlineData(TacticalFireSkipReason.ShooterDisabled)]
    [InlineData(TacticalFireSkipReason.WeaponJammed)]
    [InlineData(TacticalFireSkipReason.TargetUnavailable)]
    [InlineData(TacticalFireSkipReason.BattleEnded)]
    public void SkippedShotHasReasonButNoShotOrRngClaim(TacticalFireSkipReason reason)
    {
        var entry = new TacticalBattleLogEvent(1, 1, TacticalBattlePhase.Fire, TacticalBattleLogKind.FireSkipped, "дрон")
        { SkipReason = reason, FireStepIndex = 2 };
        var step = RoundTrip(new TacticalFireStepSnapshot(2, "дрон", null, reason, null, Frame().Units, [entry], null));
        Assert.Null(step.Shot);
        Assert.Equal(reason, step.SkipReason);
        Assert.Equal(reason, step.Events[0].SkipReason);
        Assert.Equal(2, step.Events[0].FireStepIndex);
    }

    [Theory]
    [InlineData(0, TacticalBattleLogKind.Started)]
    [InlineData(1, TacticalBattleLogKind.RoleChanged)]
    [InlineData(2, TacticalBattleLogKind.FighterBreak)]
    [InlineData(3, TacticalBattleLogKind.NoTargets)]
    [InlineData(4, TacticalBattleLogKind.ShotMissed)]
    [InlineData(5, TacticalBattleLogKind.ShotHit)]
    [InlineData(6, TacticalBattleLogKind.RearKill)]
    [InlineData(7, TacticalBattleLogKind.Disabled)]
    [InlineData(8, TacticalBattleLogKind.Destroyed)]
    [InlineData(9, TacticalBattleLogKind.WeaponJammed)]
    [InlineData(10, TacticalBattleLogKind.EngineDamaged)]
    [InlineData(11, TacticalBattleLogKind.Outcome)]
    [InlineData(12, TacticalBattleLogKind.Exited)]
    [InlineData(13, TacticalBattleLogKind.DamageApplied)]
    [InlineData(14, TacticalBattleLogKind.FireSkipped)]
    [InlineData(15, TacticalBattleLogKind.DecoyLaunched)]
    [InlineData(16, TacticalBattleLogKind.ShotAbsorbed)]
    [InlineData(17, TacticalBattleLogKind.Moved)]
    [InlineData(18, TacticalBattleLogKind.SelfDestructed)]
    public void BattleLogEventWireIdsRemainCompatible(int id, TacticalBattleLogKind kind)
    {
        string json = $$"""{"Sequence":1,"Turn":2,"Phase":1,"Kind":{{id}}}""";
        var entry = JsonSerializer.Deserialize<TacticalBattleLogEvent>(json)!;
        Assert.Equal(kind, entry.Kind);
        Assert.Null(entry.SkipReason);
        Assert.Null(entry.FireStepIndex);
        var attributed = entry with { ActorId = "drone" };
        var written = JsonSerializer.SerializeToElement(attributed);
        Assert.Equal(id, written.GetProperty("Kind").GetInt32());
        Assert.Equal(attributed, written.Deserialize<TacticalBattleLogEvent>());
    }

    [Fact]
    public void LegacyBattleSnapshotWithoutFireStepsRemainsReadable()
    {
        var node = System.Text.Json.Nodes.JsonNode.Parse(JsonSerializer.Serialize(Frame()))!.AsObject();
        node.Remove("FireQueue"); node.Remove("FireSteps");
        var legacy = JsonSerializer.Deserialize<TacticalBattleSnapshot>(node.ToJsonString())!;
        Assert.Empty(legacy.FireQueue);
        Assert.Empty(legacy.FireSteps);
    }

    [Fact]
    public void InitiativeRoundTripDistinguishesZeroNullAndRange()
    {
        var unit = Frame().Units[0];
        Assert.Equal(0, RoundTrip(unit with { Initiative = 0 }).Initiative);
        Assert.Equal(100, RoundTrip(unit with { Initiative = 100 }).Initiative);
        Assert.Null(RoundTrip(unit).Initiative);
        var option = new TacticalDroneSetupOption("d", "A", "light", "Light", "p", "Pilot",
            new(55, 55, false), new(50, 50, false), 65, "gun", "armor", null, 0, 1);
        foreach (var skill in new TacticalSkillRange[] { new(0, 0, false), new(40, 55, true), new(50, 50, true) })
            Assert.Equal(skill, RoundTrip(option with { Initiative = skill }).Initiative);
        Assert.Null(RoundTrip(option).Initiative);
    }

    [Fact]
    public void OldBattlePayloadWithoutInitiativeRemainsReadable()
    {
        var node = System.Text.Json.Nodes.JsonNode.Parse(JsonSerializer.Serialize(Frame()))!;
        foreach (var unit in node["Units"]!.AsArray()) unit!.AsObject().Remove("Initiative");
        var restored = JsonSerializer.Deserialize<TacticalBattleSnapshot>(node.ToJsonString())!;
        Assert.All(restored.Units, unit => Assert.Null(unit.Initiative));
        Assert.Equal("battle", restored.BattleId);
        Assert.Equal(TacticalBattlePhase.Over, restored.Phase);
    }

    [Fact]
    public void OldUnitPayloadWithoutConsciousnessRemainsReadable()
    {
        var unit = Frame().Units[0];
        Assert.Equal(0, RoundTrip(unit with { Consciousness = 0 }).Consciousness);
        Assert.Equal(100, RoundTrip(unit with { Consciousness = 100 }).Consciousness);
        var node = System.Text.Json.Nodes.JsonNode.Parse(JsonSerializer.Serialize(unit))!.AsObject();
        node.Remove("Consciousness");
        Assert.Null(JsonSerializer.Deserialize<TacticalUnitSnapshot>(node.ToJsonString())!.Consciousness);
    }

    [Fact]
    public void JournalPreservesTypedFactsAndOldEventPayloadsRemainReadable()
    {
        const string oldEvent = """{"Sequence":7,"Turn":2,"Phase":1,"Kind":10,"TargetId":"d","EngineIndex":1}""";
        var legacy = JsonSerializer.Deserialize<TacticalBattleLogEvent>(oldEvent)!;
        Assert.Equal(TacticalBattleLogKind.EngineDamaged, legacy.Kind);
        Assert.Null(legacy.Shot);
        Assert.False(JsonSerializer.Deserialize<TacticalLogShot>("""{"Chance":0.47,"Rear":false}""")!.Decoyed);
        Assert.True(RoundTrip(new TacticalLogShot(.205, false) { Decoyed = true }).Decoyed);
        Assert.Null(legacy.Damage);
        Assert.Null(legacy.Unit);
        double chance = Math.BitIncrement(0.6123456789);
        var fire = new TacticalBattleLogEvent(8, 2, TacticalBattlePhase.Fire, TacticalBattleLogKind.ShotHit,
            ActorId: "e", TargetId: "d", Amount: 21, Shot: new(chance, true));
        var applied = new TacticalBattleLogEvent(9, 2, TacticalBattlePhase.Fire, TacticalBattleLogKind.DamageApplied,
            TargetId: "d", Damage: new(12, 9, 2, 24));
        var system = legacy with { Sequence = 10, Unit = new(TacticalUnitKind.Drone, 24, 60, "Маршевый", 0.5) };
        var frame = Frame() with { Log = [fire, applied, system] };
        var restored = RoundTrip(frame);
        Assert.Equal(frame.Log.AsEnumerable(), restored.Log);
        Assert.Equal(BitConverter.DoubleToInt64Bits(chance), BitConverter.DoubleToInt64Bits(restored.Log[0].Shot!.Chance));
        Assert.Equal(12, (int)TacticalBattleLogKind.Exited);
        Assert.Equal(13, (int)TacticalBattleLogKind.DamageApplied);
    }

    [Fact]
    public void FullSnapshotRoundTripRetainsNestedEquipmentOutcomePathsAndTypedJournal()
    {
        var frame = Frame();
        var restored = RoundTrip(frame);
        Assert.Equal("battle", restored.BattleId);
        Assert.Equal(TacticalBattlePhase.Over, restored.Phase);
        Assert.Equal("B", restored.PlayerSide);
        Assert.Equal(long.MinValue, restored.Seed);
        Assert.Equal("heavy", restored.Units[0].FrameId);
        Assert.Equal("vera", restored.Units[0].Build!.PilotId);
        Assert.Equal(2, restored.Units[0].Build!.ShieldSlots);
        Assert.Equal(0.5, restored.Units[0].Engines[0].Factor);
        Assert.Equal(12, restored.Units[0].Build!.RangeBonus);
        Assert.Equal(760, restored.Units[0].Limits!.Mass);
        Assert.Equal(3, restored.Paths[0].Points.Length);
        Assert.True(restored.Shots[0].Kill);
        Assert.True(restored.Shots[0].Killed);
        Assert.Single(restored.BeforeSalvoUnits);
        Assert.True(restored.FireSkipped);
        Assert.Equal(4, restored.Rules.Substeps);
        Assert.Equal(TacticalOutcomeReasonCode.NoDrones, restored.Outcome!.Reasons[0].Kind);
        Assert.Equal(308, restored.Outcome.RandomCalls);
        Assert.Equal(3, restored.Outcome.Statistics.RoleChanges);
        Assert.Equal("gun.spear.t1", restored.Outcome.Statistics.Weapons[0].WeaponId);
        Assert.Equal(TacticalBattleLogKind.RoleChanged, restored.Log[0].Kind);
        Assert.Equal(TacticalBattlePhase.Move, restored.Log[0].Phase);
        Assert.True(restored.Log[0].NoAttackers);
        Assert.Equal(TacticalBattleLogKind.Outcome, restored.Log[1].Kind);
        Assert.Equal(TacticalBattleOutcomeCode.A, restored.Log[1].Outcome!.Kind);
        Assert.Equal(BitConverter.DoubleToInt64Bits(frame.Units[0].Pose.X), BitConverter.DoubleToInt64Bits(restored.Units[0].Pose.X));
        Assert.Equal(long.MinValue, BitConverter.DoubleToInt64Bits(restored.Units[0].Pose.Y));
    }

    [Fact]
    public void MoveAndFireFramesRetainUnroundedSuggestionsAndExactCandidateInformation()
    {
        double speed = Math.BitIncrement(77.47126436781609);
        var frame = Frame() with { Phase = TacticalBattlePhase.Move, Outcome = null, Suggestions = [new("d", speed, -0.0)] };
        var move = RoundTrip(frame);
        Assert.Equal(BitConverter.DoubleToInt64Bits(speed), BitConverter.DoubleToInt64Bits(move.Suggestions[0].Speed));
        Assert.Equal(long.MinValue, BitConverter.DoubleToInt64Bits(move.Suggestions[0].Turn));
        var fire = RoundTrip(frame with
        {
            Phase = TacticalBattlePhase.Fire,
            Suggestions = [],
            Targets = [new("d", [new("e", 12.3456789012345, -2.3, true, 0.6, 0.812345678901234)], "e")],
            Incoming = [new("e", "d", 0.25, 90, 10, false, 0)]
        });
        Assert.Equal("e", fire.Targets[0].DefaultTargetId);
        Assert.Equal(0.812345678901234, fire.Targets[0].List[0].Chance);
        Assert.Equal("e", fire.Incoming[0].ShooterId);
        Assert.Empty(fire.Suggestions);
    }

    [Fact]
    public void ResponsesCarryOnlyDeltaWhileStateCarriesFullJournal()
    {
        var frame = Frame();
        var response = RoundTrip(new TacticalBattleResponse("cmd", true, TacticalBattleRejectionCode.None,
            TacticalBattlePhase.Over, frame, [frame.Log[^1]]));
        Assert.Equal(2, response.State!.Log.Length);
        Assert.Single(response.NewEvents);
        Assert.Equal(response.State.Log[^1].Sequence, response.NewEvents[0].Sequence);
        var refusal = RoundTrip(new TacticalBattleResponse("stale", false, TacticalBattleRejectionCode.StaleRevision,
            TacticalBattlePhase.Over, frame, []));
        Assert.False(refusal.Accepted);
        Assert.Equal(TacticalBattleRejectionCode.StaleRevision, refusal.Code);
        Assert.Empty(refusal.NewEvents);
    }

    [Fact]
    public void RequestsRetainIdentityPartialOrdersNullTargetsAndLongSeed()
    {
        var start = RoundTrip(new StartTacticalBattleRequest("start", long.MaxValue, "initial", "dogfight", "commander",
            [new("d", "gun", "plate", null, 0)]));
        Assert.Equal(long.MaxValue, start.Seed);
        Assert.Equal("dogfight", start.OwnTacticId);
        Assert.Null(start.Loadout[0].ShieldId);
        var move = RoundTrip(new MoveTacticalBattleRequest("move", "battle", 123, [new("d", 70.12345678901234, -10)]));
        Assert.Equal(123ul, move.ExpectedRevision);
        Assert.Single(move.Orders);
        Assert.Equal("move", move.CommandId);
        var fire = RoundTrip(new FireTacticalBattleRequest("fire", "battle", 124, [new("d", null)]));
        Assert.Null(fire.Targets[0].TargetId);
        Assert.Equal(new ExitTacticalBattleRequest("exit", "battle"), RoundTrip(new ExitTacticalBattleRequest("exit", "battle")));
        Assert.Empty(RoundTrip(new StartTacticalBattleRequest("empty", 1)).Loadout);
        Assert.Empty(RoundTrip(new MoveTacticalBattleRequest("empty", "battle", 1)).Orders);
        Assert.Empty(RoundTrip(new FireTacticalBattleRequest("empty", "battle", 1)).Targets);
    }

    [Fact]
    public void DebugDestroyRequestRoundTrips()
    {
        var request = new DebugDestroyTacticalUnitRequest("debug-kill-1", "battle", ulong.MaxValue, "Alpha 1");
        var restored = RoundTrip(request);
        Assert.Equal(request, restored);
        Assert.Equal("debug-kill-1", restored.CommandId);
        Assert.Equal("battle", restored.BattleId);
        Assert.Equal(ulong.MaxValue, restored.ExpectedRevision);
        Assert.Equal("Alpha 1", restored.UnitId);
        var node = System.Text.Json.Nodes.JsonNode.Parse(JsonSerializer.Serialize(request))!.AsObject();
        Assert.Equal(["CommandId", "BattleId", "ExpectedRevision", "UnitId"], node.Select(pair => pair.Key));
    }

    [Theory]
    [InlineData("null")]
    [InlineData("true")]
    [InlineData("123")]
    [InlineData("[null]")]
    public void MalformedExplicitCommandArraysFailInsteadOfBecomingEmptyCommands(string value) =>
        Assert.Throws<JsonException>(() => JsonSerializer.Deserialize<MoveTacticalBattleRequest>("{\"CommandId\":\"m\",\"BattleId\":\"b\",\"ExpectedRevision\":1,\"Orders\":" + value + "}"));

    [Fact]
    public void SetupOptionsPreserveOrderedIdsRangesPlayerSideAndSlotLimits()
    {
        var options = new TacticalBattleOptions(new(true),
            [new("initial", "Name", "Description", "B", "commander", "dogfight", new("B", 0.8, 0.6, 0.03, [1, 1000]),
                [new("d", "B", "heavy", "Heavy", "p", "Pilot", new(40, 55, true), new(50, 50, false), 65, "g", "a", "s", 2, 2)])],
            [new("g", "Gun", 1, 45, 135, 40, 60, 10, 5, 12, 0.6, 65)],
            [new("a", "Armor", 1, 80, 120)], [new("s", "Shield", 1, 10, 10)],
            [new("commander", "Commander", true), new("dogfight", "Dogfight", false)], "4.0");
        var restored = RoundTrip(options);
        Assert.True(restored.Availability.Available);
        Assert.Equal("B", restored.Scenarios[0].PlayerSide);
        Assert.True(restored.Scenarios[0].Drones[0].Accuracy.IsRandom);
        Assert.Equal(2, restored.Scenarios[0].Drones[0].ShieldSlots);
        Assert.Equal(new[] { "commander", "dogfight" }, restored.Tactics.Select(t => t.Id));
        Assert.Equal(new long[] { 1, 1000 }, restored.Scenarios[0].Goal!.Seeds);
        var unavailable = RoundTrip(new TacticalBattleOptions(new(false, new("rules.json", "version", "Invalid version")), [], [], [], [], []));
        Assert.False(unavailable.Availability.Available);
        Assert.Equal("version", unavailable.Availability.Issue!.Field);
    }

    [Fact]
    public void WorldFlagDefaultsFalseAndImmutableCollectionsDoNotAliasMutableInputs()
    {
        var legacy = JsonSerializer.Deserialize<AuthoritativeSnapshot>("{\"SnapshotSequence\":1,\"GameTimeMs\":0,\"CurrentSpeed\":0,\"Objects\":[]}")!;
        Assert.False(legacy.IsTacticalBattleActive);
        Assert.True(RoundTrip(legacy with { IsTacticalBattleActive = true }).IsTacticalBattleActive);
        var source = new[] { new TacticalDroneOrder("d", 70, 0) };
        var orders = ImmutableArray.CreateRange(source);
        var request = new MoveTacticalBattleRequest("m", "b", 1, orders);
        source[0] = new("changed", 0, 0);
        Assert.Equal("d", request.Orders[0].DroneId);
        var changed = request with { Orders = request.Orders.SetItem(0, new("other", 80, 10)) };
        Assert.Equal("d", request.Orders[0].DroneId);
        Assert.Equal("other", changed.Orders[0].DroneId);
    }

    private static T RoundTrip<T>(T value) => JsonSerializer.Deserialize<T>(JsonSerializer.Serialize(value))!;
    private static TacticalBattleSnapshot Frame()
    {
        var build = new TacticalBuildSnapshot("Heavy", "vera", "Вера", "gun.spear.t1", "Spear", 40, 60, 10, 10,
            135, 45, 12, 0.6, "plate.medium", "Plate", "shield.t1", "Shield", 10, 2, 2, 460, 760, 65, 120, 10);
        var unit = new TacticalUnitSnapshot("d", "B", TacticalUnitKind.Drone, "heavy", new(1.123456789012345, -0.0, 179.99),
            60, 64, 65, 70, 80, TacticalUnitState.Air, "fighter", true,
            [new("engine", "Engine", 0.5, 100, 25, 10, 32.5)], new(760, 1, 50, 100, 20, 60), 12, build, 55, 52);
        var losses = ImmutableArray.Create(new TacticalLossCount("A", 0), new TacticalLossCount("B", 6));
        var outcome = new TacticalOutcomeSnapshot(TacticalBattleOutcomeCode.A, [new(TacticalOutcomeReasonCode.NoDrones, "carrier")],
            19, losses, new(34, 17, 3, 3, 0, 1, 100, 200, 0, "B", 3, [new("gun.spear.t1", 10, 8, 2, 2, 60)]), 308);
        return new("battle", 9, TacticalBattlePhase.Over, 19, "B", long.MinValue, "initial", "Name", [new("A", "dogfight"), new("B", "commander")],
            [unit], [], [new(19, "d", [new(0, 0, 0), new(1, 2, 3), unit.Pose])], [], [],
            [new(19, "d", "e", unit.Pose, new(100, 100, 90), 0.812345678901234, true, 60, true, true, true)], [unit], true,
            new(new(50, 5, 95, 15, 12, 10, 30), 0.5, 45, 4), losses, outcome,
            [new(1, 3, TacticalBattlePhase.Move, TacticalBattleLogKind.RoleChanged, "d", RoleId: "fighter", NoAttackers: true),
                new(2, 19, TacticalBattlePhase.Over, TacticalBattleLogKind.Outcome, Outcome: outcome)]);
    }
}
