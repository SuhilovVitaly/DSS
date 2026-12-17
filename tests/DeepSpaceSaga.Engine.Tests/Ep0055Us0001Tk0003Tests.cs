using DeepSpaceSaga.Contracts;
using System.Collections.Immutable;
using DeepSpaceSaga.Engine.Content;
using DeepSpaceSaga.Engine.Scenario;

namespace DeepSpaceSaga.Engine.Tests;

public sealed class Ep0055Us0001Tk0003Tests
{
    internal static PlayerCommand Pass => new("a", 1, "PLAYER", "motor", ShipEngineCommandTypes.Orbit, TargetWorldX: 2000, TargetWorldY: 500);
    internal static PlayerCommand Order(string id, FlightRequest flight) =>
        new(id, 2, "PLAYER", "motor", ShipEngineCommandTypes.FlightOrder, Flight: flight);

    internal static AuthoritativeSnapshot Send(SimulationEngine engine, PlayerCommand command)
    {
        engine.ReceiveCommand(command);
        return engine.CaptureSnapshot();
    }

    internal static SimulationEngine CreateEngine(
        int speedMps = 0,
        int directionDegrees = 0,
        string powerState = "On",
        string operationalState = "Ready",
        int structurePoints = 100,
        string activeCycleJson = "null",
        int linearInertiaMps2 = 40000,
        int angularInertiaDegPerSec = 4,
        int targetSpeedMps = 0,
        int targetDirectionDegrees = 0, SimulationClock? clock = null)
    {
        var engine = new SimulationEngine(CreateRegistry(linearInertiaMps2, angularInertiaDegPerSec), clock: clock);
        engine.LoadScenario(ScenarioLoader.LoadFromJson($$"""
        {
          "scenarioMetadata": { "scenarioId": "test", "name": "Test" },
          "gameState": {
            "gameTimeMs": 0,
            "currentSpeed": "Speed0",
            "playerShipObjectId": "PLAYER",
            "spaceObjects": [
              {
                "objectId": "PLAYER",
                "objectType": "PlayerShip",
                "persistenceType": "Permanent",
                "positionX": 0,
                "positionY": 0,
                "speedMps": {{speedMps}},
                "directionDegrees": {{directionDegrees}},
                "movementType": "Linear",
                "hullLayout": { "width": 1, "height": 1, "cells": [ {"x":0,"y":0} ] },
                "modules": [
                  {
                    "moduleId": "motor",
                    "moduleTypeId": "module.engine.basic",
                    "occupiedCells": [ {"x":0,"y":0} ],
                    "structurePoints": {{structurePoints}},
                    "powerState": "{{powerState}}",
                    "operationalState": "{{operationalState}}",
                    "activeCycle": {{activeCycleJson}},
                    "cargo": []
                  }
                ]
              },
              {
                "objectId": "OTHER",
                "objectType": "PlayerShip",
                "persistenceType": "Permanent",
                "positionX": 0,
                "positionY": 0,
                "speedMps": {{targetSpeedMps}},
                "directionDegrees": {{targetDirectionDegrees}},
                "movementType": "Stationary",
                "hullLayout": { "width": 1, "height": 1, "cells": [ {"x":0,"y":0} ] },
                "modules": [
                  {
                    "moduleId": "motor",
                    "moduleTypeId": "module.engine.basic",
                    "occupiedCells": [ {"x":0,"y":0} ],
                    "structurePoints": 100,
                    "powerState": "On",
                    "operationalState": "Ready",
                    "activeCycle": null,
                    "cargo": []
                  }
                ]
              }
            ]
          }
        }
        """));

        return engine;
    }

    internal static GameDataRegistry CreateRegistry(int linearInertiaMps2 = 40000, int angularInertiaDegPerSec = 4)
    {
        string[] commandIds =
        [
            ShipEngineCommandTypes.MaintainCourse,
            ShipEngineCommandTypes.MaintainSpeed,
            ShipEngineCommandTypes.FlightOrder,
            ShipEngineCommandTypes.Accelerate,
            ShipEngineCommandTypes.Brake,
            ShipEngineCommandTypes.TurnLeftStep,
            ShipEngineCommandTypes.TurnRightStep,
            ShipEngineCommandTypes.TurnLeftUntilCancel,
            ShipEngineCommandTypes.TurnRightUntilCancel,
            ShipEngineCommandTypes.SpeedSynchronization,
            ShipEngineCommandTypes.DirectionSynchronization,
            ShipEngineCommandTypes.Orbit,
            ShipEngineCommandTypes.CancelAll
        ];

        return GameDataRegistry.Create(
            [
                new ModuleCategoryDefinition(
                    "module.engine.basic",
                    "Engine",
                    SlotSize: 1,
                    CommandTypeIds: commandIds.ToImmutableArray())
            ],
            [
                new ModuleTypeDefinition(
                    "module.engine.basic",
                    "Engine",
                    SlotSize: 1,
                    MassKg: 5000,
                    StructurePointsMax: 100,
                    PowerConsumptionW: 0,
                    CommandTypeIds: commandIds.ToImmutableArray(),
                    CargoCapacityKg: null,
                    MaxSpeedMps: 4000,
                    TurnStepDegrees: 1,
                    LinearInertiaMps2: linearInertiaMps2,
                    AngularInertiaDegPerSec: angularInertiaDegPerSec,
                    BaseCycleTimeMs: 1000)
            ],
            [],
            commandIds.Select(id => new CommandDefinition(
                id,
                id,
                TimeFactor: id is ShipEngineCommandTypes.TurnLeftUntilCancel
                    or ShipEngineCommandTypes.TurnRightUntilCancel
                    or ShipEngineCommandTypes.Orbit
                    ? 1000
                    : 0,
                Type: "module.engine.basic")));
    }

    [Fact]
    public void RejectBLeavesA()
    {
        using var engine = CreateEngine(1000);
        var first = Send(engine, Pass);
        var rejected = Send(engine, Order("b", new("Route", Points: [])));
        Assert.Equal("a", first.Flight!.Id);
        Assert.Equal(first.Flight, rejected.Flight);
        Assert.Equal(CommandResultStatus.Rejected, Assert.Single(rejected.CommandResults).Status);
    }

    [Fact]
    public void CancelMidTurn()
    {
        using var engine = CreateEngine(1000);
        Send(engine, Pass);
        var before = engine.CaptureSnapshotForTests(150000, SimulationSpeed.Speed1, 500).Objects[0];
        engine.ReceiveCommand(Order("cancel", new("Cancel", ExpectedId: "a")));
        var after = engine.CaptureSnapshotForTests(150000, SimulationSpeed.Speed1, 500);
        Assert.Equal(FlightStatus.Cancelled, after.Flight!.Status);
        Assert.Equal(before.X, after.Objects[0].X, 8);
        Assert.Equal(before.Direction, after.Objects[0].Direction, 8);
        Assert.Null(after.Objects[0].ActiveEngineCommandType);
    }

    [Fact]
    public void DuplicateHasOneEffect()
    {
        using var engine = CreateEngine(1000);
        Send(engine, Pass);
        var cancel = Order("cancel", new("Cancel", ExpectedId: "a"));
        var first = Send(engine, cancel);
        var replay = Send(engine, cancel);
        Assert.Equal(first.Flight, replay.Flight);
        Assert.Equal(Assert.Single(first.CommandResults, c => c.CommandId == "cancel"),
            Assert.Single(replay.CommandResults));
    }

    [Fact]
    public void SingleIntentEngine()
    {
        using var engine = CreateEngine(1000);
        Send(engine, Pass);
        var snap = Send(engine, Order("wrong", new("Cancel", ExpectedId: "other")));
        Assert.Equal("stale_flight", Assert.Single(snap.CommandResults).ReasonCode);
        Assert.Equal(FlightStatus.Running, snap.Flight!.Status);
    }
}
