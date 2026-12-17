
using DeepSpaceSaga.Contracts;
using DeepSpaceSaga.Engine.Dialogue;
using DeepSpaceSaga.Engine.Scenario;
using DeepSpaceSaga.Motion;

namespace DeepSpaceSaga.Engine.Tests;

// Regression coverage for the September 12 code review.
public class ReviewRegressionTests
{
    [Fact]
    public void Duplicate_trade_command_must_not_charge_twice()
    {
        using var engine = TradeCommandTests.CreateEngine();
        var command = new PlayerCommand("same-id", 1, "SPC-0001", "MOD-CARGO-01", TradeCommandTypes.Buy,
            ItemTypeId: "item.energy-cells", Quantity: 1);
        engine.ReceiveCommand(command);
        engine.ReceiveCommand(command);
        var first = engine.CaptureSnapshotForTests();
        var save = engine.CaptureSaveState();
        engine.LoadScenario(ScenarioLoader.LoadFromJson(ScenarioLoader.Serialize(save), true));
        engine.ReceiveCommand(command);
        var second = engine.CaptureSnapshotForTests();
        Assert.Equal(first.PlayerCredits, second.PlayerCredits);
        Assert.Equal(CommandResultStatus.Executed, Assert.Single(second.CommandResults).Status);
    }

    [Theory]
    [InlineData(TradeCommandTypes.Buy)]
    [InlineData(TradeCommandTypes.Sell)]
    [InlineData(TradeCommandTypes.Refuel)]
    public void Trade_overflow_must_leave_all_balances_and_cargo_unchanged(string commandType)
    {
        using var engine = TradeCommandTests.CreateEngine(stationCredits: long.MaxValue,
            playerCredits: commandType == TradeCommandTypes.Sell ? long.MaxValue : 100_000,
            shipCargo: [("item.energy-cells", 10)]);
        var before = engine.CaptureSaveState();
        bool refuel = commandType == TradeCommandTypes.Refuel;
        engine.ReceiveCommand(new("trade", 1, "SPC-0001", refuel ? "MOD-ENG-01" : "MOD-CARGO-01", commandType,
            ItemTypeId: refuel ? "item.fuel" : "item.energy-cells", Quantity: 1));
        var result = engine.CaptureSnapshotForTests();
        Assert.Equal("value_overflow", Assert.Single(result.CommandResults).ReasonCode);
        Assert.Equal(before.GameState.PlayerTokens, result.PlayerCredits);
        Assert.Equal(System.Text.Json.JsonSerializer.Serialize(before.GameState.SpaceObjects),
            System.Text.Json.JsonSerializer.Serialize(engine.CaptureSaveState().GameState.SpaceObjects));
        Assert.InRange(engine.RuntimeObjects.Single(o => o.InitialMotion.ObjectId == "STATION-01").Credits, 0, long.MaxValue);
    }

    [Fact]
    public void Accepted_player_id_case_must_resolve_to_an_actual_object()
    {
        using var engine = TradeCommandTests.CreateEngine();
        var original = engine.CaptureSaveState();
        var save = original with { GameState = original.GameState with { PlayerShipObjectId = "spc-0001" } };
        engine.LoadScenario(ScenarioLoader.LoadFromJson(ScenarioLoader.Serialize(save)));
        var snapshot = engine.CaptureSnapshotForTests();
        Assert.Contains(snapshot.Objects, o => o.ObjectId == snapshot.PlayerShipObjectId);
    }
}
