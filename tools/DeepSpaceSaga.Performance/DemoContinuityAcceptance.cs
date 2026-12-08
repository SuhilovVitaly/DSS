using System.Text.Json;
using DeepSpaceSaga.Contracts;
using DeepSpaceSaga.Engine;
using DeepSpaceSaga.Engine.Content;
using DeepSpaceSaga.Engine.LocalClient;

internal static class DemoContinuityAcceptance
{
    internal sealed record Boundary(string Ship, long Credits, string Crew, string Wing, string Memorial, string Receipts, long Stock);
    internal static Boundary Inspect(SimulationEngine engine)
    {
        var world = engine.CaptureSnapshot();
        var carrier = world.CarrierOperations!;
        var company = world.DemoCampaign!.Company!;
        var durable = engine.CaptureSaveState().GameState.DemoCampaign!;
        return new(carrier.ShipId, world.PlayerCredits,
            string.Join(",", carrier.Crew.Select(c => c.Id).Order(StringComparer.Ordinal)),
            string.Join(";", carrier.OwnedDrones.OrderBy(d => d.Id).Select(d => $"{d.Id}:{d.CrewId}:{d.CurrentHull}:{d.AmmoCurrent}")),
            string.Join(",", company.PilotLoss!.Memorial.Select(m => m.Pilot.Id).Order(StringComparer.Ordinal)),
            JsonSerializer.Serialize(durable.Receipts), company.Supply!.Stock);
    }

    internal static void Verify(Boundary expected, Boundary actual, string step)
    {
        if (expected != actual) throw new InvalidDataException($"EP-0032/EP-0033: continuity mismatch after {step}. Expected {expected}; observed {actual}");
    }

    internal static async Task<int> Run(string output, string content)
    {
        if (!Path.IsPathFullyQualified(output)) throw new ArgumentException("An absolute evidence directory is required.");
        Directory.CreateDirectory(output);
        string saves = Directory.CreateDirectory(Path.Combine(output, "session-" + Guid.NewGuid().ToString("N"))).FullName;
        string settings = Path.Combine(content, "Settings.json");
        var records = new List<object>();
        string phase = "campaign fixture";
        string report = Path.Combine(output, "continuity.json");
        try
        {
            using var engine = EngineContentLoader.CreateEngineFromScenarioFile(settings, Path.Combine(content, "Scenarios", "Demo", "scenario.json"));
            engine.SetSpeed(SimulationSpeed.Speed0);
            var save = engine.CaptureSaveState();
            var world = save.GameState;
            var ship = world.SpaceObjects.Single(o => o.ObjectId == world.PlayerShipObjectId);
            var port = world.SpaceObjects.Single(o => o.ObjectId == "SPC-0002");
            var drones = ship.CarrierState!.OwnedDrones!.ToArray();
            string survivor = drones[1].DroneId;
            drones[1] = drones[1] with { CurrentHull = drones[1].MaxHull - 2 };
            var docked = ship with { PositionX = port.PositionX, PositionY = port.PositionY, IsDocked = true,
                DockedStationObjectId = port.ObjectId, SpeedMps = 0, FirstPortFeeGameTimeMs = 0, NextPortFeeDueGameTimeMs = GameCalendar.DayMs,
                CarrierState = ship.CarrierState with { OwnedDrones = drones } };
            engine.LoadScenario(save with { GameState = world with { DialogueState = null, DemoCampaign = world.DemoCampaign! with { Opening = null },
                SpaceObjects = world.SpaceObjects.Select(o => o.ObjectId == ship.ObjectId ? docked : o).ToArray() } }, true);
            await using var connection = new LocalGameSessionConnection(engine, saves);
            DemoCampaignSnapshot Campaign() => engine.CaptureSnapshot().DemoCampaign!;
            async Task<DemoCampaignResponse> Apply(DemoCampaignCommand cmd)
            {
                var result = await connection.ExecuteDemoCampaignAsync(cmd);
                if (!result.Applied) throw new InvalidDataException($"{cmd.GetType().Name}: {result.Reason}");
                return result;
            }
            void Record(string name) => records.Add(new { step = name, state = Inspect(engine) });
            Record("docked demo fixture");
            phase = "first owned sortie and permanent pilot loss";
            var carrier = engine.CaptureSnapshot().CarrierOperations!;
            var victim = carrier.OwnedDrones.First(d => d.Id == drones[0].DroneId);
            var start = await connection.StartTacticalBattleAsync(new("sortie-one", 1, "initial")
                { SourceShipId = carrier.ShipId, ExpectedCarrierRevision = carrier.Revision });
            if (!start.Accepted) throw new InvalidDataException(start.Code.ToString());
            var battle = start.State!;
            var targets = new[] { victim.Id }.Concat(battle.Units.Where(u => u.Kind == TacticalUnitKind.Drone && u.Side != battle.PlayerSide).Select(u => u.Id)).ToArray();
            foreach (string target in targets)
            {
                var current = await connection.GetTacticalBattleStateAsync() ?? throw new InvalidDataException("Missing battle before " + target);
                var hit = await connection.DebugDestroyTacticalUnitAsync(new("hit-" + target, current.BattleId, current.Revision, target));
                if (!hit.Accepted) throw new InvalidDataException(hit.Code + " " + target);
            }
            if (engine.IsTacticalBattleActive)
            {
                var exit = await connection.ExitTacticalBattleAsync(new("exit-one", battle.BattleId));
                if (!exit.Accepted) throw new InvalidDataException(exit.Code.ToString());
            }
            if (Campaign().BattleResults is { Stage: BattleResultsStage.AwaitingOpen } pending)
                await Apply(new OpenBattleResultsCommand("open-one", Campaign().Revision, pending.BattleId));
            if (Campaign().Rewards?.Loot is { Phase: LootPhases.Open } loot)
                await Apply(new FinishBattleLootCommand("finish-one", Campaign().Revision, loot.BattleId, true));
            if (Campaign().Company!.PilotLoss!.Memorial.Count(m => m.Pilot.Id == victim.CrewId) != 1 ||
                engine.CaptureSnapshot().CarrierOperations!.Crew.Any(c => c.Id == victim.CrewId)) throw new InvalidDataException("Pilot loss did not persist");
            Record("first settlement");
            phase = "repair, replacement, recruitment and ammunition";
            var quote = (await Apply(new RepairQuoteRequest("quote", Campaign().Revision, survivor))).StationRepair!.Quote!;
            var repair = new RepairCommand("repair", quote.Revision, quote.Id, survivor);
            await Apply(repair);
            var paid = Inspect(engine);
            await Apply(repair);
            Verify(paid, Inspect(engine), "duplicate repair");
            var bought = await Apply(new PurchaseDroneCommand("buy", Campaign().Revision, "replacement.light", victim.HangarModuleId, victim.SlotIndex));
            string replacement = bought.Replacement!.LastDroneId!;
            var candidate = Campaign().Company!.Recruitment!.Offers.First();
            await Apply(new HirePilotCommand("hire", Campaign().Revision, candidate.Id));
            await Apply(new AssignPilotCommand("assign", Campaign().Revision, candidate.CrewId, replacement));
            carrier = engine.CaptureSnapshot().CarrierOperations!;
            var ammo = await connection.RearmDroneAsync(new("rearm", carrier.ShipId, replacement, 1, carrier.Revision));
            if (!ammo.Accepted) throw new InvalidDataException(ammo.Reason);
            Record("recovered wing");
            phase = "faulted save and clean reload";
            var expected = Inspect(engine);
            string blocked = Path.Combine(saves, "fault.json");
            Directory.CreateDirectory(blocked);
            bool failed = false;
            try { await connection.SaveAsync("fault"); }
            catch (Exception e) when (e is IOException or UnauthorizedAccessException) { failed = true; }
            Directory.Delete(blocked);
            if (!failed) throw new InvalidDataException("Injected save error was not observed");
            Verify(expected, Inspect(engine), "failed save");
            await connection.SaveAsync("continuity");
            using var restored = SimulationEngine.CreateFromSaveFile(settings, Path.Combine(saves, "continuity.json"));
            await using var resumed = new LocalGameSessionConnection(restored, saves);
            Verify(expected, Inspect(restored), "reload");
            var replay = await resumed.ExecuteDemoCampaignAsync(repair);
            if (!replay.Applied) throw new InvalidDataException(replay.Reason);
            Verify(expected, Inspect(restored), "duplicate repair after reload");
            phase = "second owned sortie";
            carrier = restored.CaptureSnapshot().CarrierOperations!;
            var second = await resumed.StartTacticalBattleAsync(new("sortie-two", 2, "initial")
                { SourceShipId = carrier.ShipId, ExpectedCarrierRevision = carrier.Revision });
            if (!second.Accepted || !second.State!.Units.Any(u => u.Id == replacement && u.Side == second.State.PlayerSide) ||
                second.State.Units.Any(u => u.Id == victim.Id)) throw new InvalidDataException("Second sortie lost the replacement or resurrected a lost drone: " + second.Code);
            var finalBattle = second.State!;
            foreach (var enemy in finalBattle.Units.Where(u => u.Kind == TacticalUnitKind.Drone && u.Side != finalBattle.PlayerSide))
            {
                var state = await resumed.GetTacticalBattleStateAsync() ?? throw new InvalidDataException("Second battle disappeared");
                var hit = await resumed.DebugDestroyTacticalUnitAsync(new("second-hit-" + enemy.Id, state.BattleId, state.Revision, enemy.Id));
                if (!hit.Accepted) throw new InvalidDataException(hit.Code.ToString());
            }
            if (restored.IsTacticalBattleActive && !(await resumed.ExitTacticalBattleAsync(new("exit-two", finalBattle.BattleId))).Accepted)
                throw new InvalidDataException("Second exit rejected");
            var resultCampaign = restored.CaptureSnapshot().DemoCampaign!;
            if (resultCampaign.BattleResults is { Stage: BattleResultsStage.AwaitingOpen } result)
            {
                var opened = await resumed.ExecuteDemoCampaignAsync(new OpenBattleResultsCommand("second-open", resultCampaign.Revision, result.BattleId));
                if (!opened.Applied) throw new InvalidDataException(opened.Reason);
                resultCampaign = restored.CaptureSnapshot().DemoCampaign!;
            }
            if (resultCampaign.Rewards?.Loot is { Phase: LootPhases.Open } finalLoot)
            {
                var finish = new FinishBattleLootCommand("second-finish", resultCampaign.Revision, finalLoot.BattleId, true);
                var receipt = await resumed.ExecuteDemoCampaignAsync(finish);
                if (!receipt.Applied) throw new InvalidDataException(receipt.Reason);
                var settled = Inspect(restored);
                await resumed.ExecuteDemoCampaignAsync(finish);
                Verify(settled, Inspect(restored), "duplicate second settlement");
            }
            phase = "second settlement save and reload";
            var beforeFinalSave = Inspect(restored);
            await resumed.SaveAsync("second-result");
            using var finalWorld = SimulationEngine.CreateFromSaveFile(settings, Path.Combine(saves, "second-result.json"));
            Verify(beforeFinalSave, Inspect(finalWorld), phase);
            if (!finalWorld.CaptureSnapshot().CarrierOperations!.Crew.Any(c => c.Id == candidate.CrewId) ||
                finalWorld.CaptureSnapshot().CarrierOperations!.Crew.Any(c => c.Id == victim.CrewId)) throw new InvalidDataException("Second settlement crew mismatch");
            records.Add(new { step = phase, battle = finalBattle.BattleId, replacement, pilot = candidate.CrewId, state = Inspect(finalWorld) });
            await File.WriteAllTextAsync(report, JsonSerializer.Serialize(new { result = "PASS", fixture = "post-opening service port; deterministic tactical destruction", records }));
            return 0;
        }
        catch (Exception e)
        {
            await File.WriteAllTextAsync(report, JsonSerializer.Serialize(new { result = "FAIL", phase, owner = phase.Contains("repair", StringComparison.Ordinal) ? "EP-0033-US-0001 / US-0003 / US-0004" : "EP-0032-US-0001 / US-0003", error = e.Message, records }));
            Console.Error.WriteLine($"{phase}: {e.Message}");
            return 1;
        }
    }
}
