using DeepSpaceSaga.Contracts;
using DeepSpaceSaga.Engine.Content;
using DeepSpaceSaga.Engine.Scenario;

namespace DeepSpaceSaga.Engine.Tests;

internal sealed class ClusterVoyageFixture : IDisposable
{
    internal const string Ship = "SPC-0001", Bridge = "MOD-PLAYER-BRIDGE-01", EngineModule = "MOD-PLAYER-ENGINE-01", Cargo = "MOD-PLAYER-CARGO-01";
    internal SimulationEngine Engine { get; }
    internal AuthoritativeSnapshot Snapshot { get; private set; } = null!;
    internal long Time { get; private set; }
    private long _id;
    private long _flightStartTime;
    private double _straightDays;
    internal string Origin { get; }
    internal string Destination { get; }
    internal string OutboundItem => "item.iron-ore";
    internal string ReturnItem => "item.energy-cells";
    internal List<(double StraightDays, double ActualDays)> Flights { get; } = [];
    internal List<TradeExecutionReceipt> Receipts { get; } = [];

    internal ClusterVoyageFixture(ulong seed, bool intercluster, long? initialCredits = null, SolarSystemGenerationConfig? generation = null)
    {
        Engine = new SimulationEngine(SeededWorldBootstrapTests.Registry());
        var config = generation ?? EngineContentLoader.LoadSolarSystemGenerationConfig(Path.Combine(SeededWorldBootstrapTests.ClientRoot, "Settings.json"))!;
        var source = SeededWorldBootstrapTests.Scenario("Docked");
        Engine.LoadScenario(source with { GameState = source.GameState with { MasterSeed = seed, CurrentSpeed = "Speed0", PlayerTokens = initialCredits ?? source.GameState.PlayerTokens } }, generation: config);
        Capture();
        Origin = Player.DockedStationObjectId!;
        var map = Snapshot.ClusterMap!;
        string home = map.Stations.Single(s => s.ObjectId == Origin).ClusterId;
        Destination = map.Stations.Where(s => s.MarketProfileId == "market.industrial" && (s.ClusterId != home) == intercluster &&
            Snapshot.Voyage!.RouteOptions.Any(r => r.DestinationStationObjectId == s.ObjectId))
            .OrderBy(s => s.ObjectId, StringComparer.Ordinal).First().ObjectId;
        Assert.Equal(initialCredits ?? source.GameState.PlayerTokens, Snapshot.PlayerCredits);
    }

    private ClusterVoyageFixture(ScenarioFile saved, ClusterVoyageFixture source, SimulationEngine? restoredEngine)
    {
        Engine = restoredEngine ?? new SimulationEngine(SeededWorldBootstrapTests.Registry());
        if (restoredEngine is null) Engine.LoadScenario(saved, true);
        Time = saved.GameState.MotionTimeMs; _id = source._id;
        Origin = source.Origin; Destination = source.Destination;
        _flightStartTime = source._flightStartTime; _straightDays = source._straightDays;
        Receipts.AddRange(source.Receipts); Capture();
    }
    internal ClusterVoyageFixture Reload(ScenarioFile? saved = null, SimulationEngine? restoredEngine = null) =>
        new(saved ?? ScenarioLoader.LoadFromJson(ScenarioLoader.Serialize(Save()), true), this, restoredEngine);

    internal ObjectMotionSnapshot Player => Snapshot.Objects.Single(o => o.ObjectId == Ship);
    internal AuthoritativeSnapshot Capture() => Snapshot = Engine.CaptureSnapshotForTests(Time * 300, SimulationSpeed.Speed0, Time);
    internal AuthoritativeSnapshot Advance(long delta) { Assert.True(delta >= 0); Time += delta; return Capture(); }
    internal ScenarioFile Save() => Engine.CaptureSaveStateForTests(Time * 300, SimulationSpeed.Speed0, Time);

    internal CommandResult? Send(string module, string type, string? target = null, string? item = null, TradeQuoteSnapshot? quote = null)
    {
        string id = $"cluster-voyage-{++_id}";
        Engine.ReceiveCommand(new(id, (ulong)_id, Ship, module, type, TargetObjectId: target, ItemTypeId: item,
            Quantity: quote?.RequestedQuantity, QuoteId: quote?.QuoteId, MarketRevision: quote?.MarketRevision));
        Capture();
        var result = Snapshot.CommandResults.SingleOrDefault(r => r.CommandId == id);
        Assert.True(result?.Status != CommandResultStatus.Rejected, $"{type}: {result?.ReasonCode}; time={Time}, credits={Snapshot.PlayerCredits}");
        return result;
    }

    internal TradeExecutionReceipt Trade(string type, string item)
    {
        var quote = Engine.GetTradeQuote(new($"cluster-quote-{++_id}", Ship, Cargo, type, item, 1));
        Assert.Null(quote.DisabledReason); Assert.Equal(1, quote.ExecutableQuantity);
        long before = Snapshot.PlayerCredits;
        var result = Send(Cargo, type, item: item, quote: quote);
        var receipt = Assert.IsType<TradeExecutionReceipt>(result?.TradeReceipt);
        Assert.Equal(Player.DockedStationObjectId, receipt.StationObjectId);
        Assert.Equal(type == TradeCommandTypes.Buy ? before - receipt.TotalCredits : before + receipt.TotalCredits, Snapshot.PlayerCredits);
        Receipts.Add(receipt); return receipt;
    }

    internal void FlyTo(string destination, Action<ClusterVoyageFixture>? midpoint = null)
    {
        for (int hour = 0; !Snapshot.Voyage!.RouteOptions.Single(r => r.DestinationStationObjectId == destination).IsAvailable && hour < 168; hour++)
            Advance(12000);
        _flightStartTime = Time;
        var target = Snapshot.Objects.Single(o => o.ObjectId == destination);
        _straightDays = double.Hypot(target.X - Player.X, target.Y - Player.Y) / 10 / Player.MaxSpeedKmS!.Value * 300 / 86400;
        var position = Player;
        Send(Bridge, NavigationComputerCommandTypes.Undock, destination);
        Assert.False(Player.IsDocked); Assert.Null(Snapshot.DockedStationTrade);
        Assert.Equal(position.X, Player.X); Assert.Equal(position.Y, Player.Y);
        Send(EngineModule, ShipEngineCommandTypes.Accelerate);
        for (int step = 0; Player.SpeedKmS < Player.MaxSpeedKmS && step < 5000; step++) Advance(1000);
        Assert.Equal(Player.MaxSpeedKmS, Player.SpeedKmS);
        Engine.ReceiveCommand(TestFlightRoute.To(Snapshot, destination, $"leg-{++_id}"));
        Assert.Equal(FlightStatus.Running, Capture().Flight?.Status);
        Advance((long)(_straightDays * 144000)); midpoint?.Invoke(this); FinishFlightTo(destination);
    }

    internal void FinishFlightTo(string destination)
    {
        for (int step = 0; step < 30000; step++)
        {
            var target = Snapshot.Objects.Single(o => o.ObjectId == destination);
            if (double.Hypot(Player.X - target.X, Player.Y - target.Y) < 100) break;
            if (Snapshot.Flight?.Status == FlightStatus.Completed)
            {
                Engine.ReceiveCommand(TestFlightRoute.To(Snapshot, destination, $"leg-{++_id}"));
                Capture();
            }
            Assert.Equal(FlightStatus.Running, Snapshot.Flight?.Status);
            Advance(10000);
        }
        foreach (string command in new[] { ShipEngineCommandTypes.SpeedSynchronization, ShipEngineCommandTypes.DirectionSynchronization })
        {
            Send(EngineModule, command, destination);
            var cycle = Engine.RuntimeObjects.Single(o => o.InitialMotion.ObjectId == Ship).Modules.Single(m => m.ModuleId == EngineModule).ActiveCycle;
            if (cycle is not null) Advance(Math.Max(1, cycle.DurationMs));
        }
        Send(Bridge, NavigationComputerCommandTypes.Dock, destination);
        foreach (string choice in new[] { "truthful_id", "accept_fee", "continue" })
        {
            var dialogue = Assert.IsType<DialogueState>(Snapshot.ActiveDialogue);
            var selected = dialogue.Choices.Single(c => c.ChoiceId == choice);
            Assert.True(selected.Enabled, $"{choice}: {selected.DisabledReasonKey}; time={Time}, credits={Snapshot.PlayerCredits}");
            string id = $"cluster-dialogue-{++_id}";
            var command = new DialogueCommand(id, DialogueAction.Choose, dialogue.InstanceId, dialogue.Revision, choice);
            Engine.ReceiveDialogueCommand(command); Capture();
            long credits = Snapshot.PlayerCredits;
            Engine.ReceiveDialogueCommand(command); Capture(); Assert.Equal(credits, Snapshot.PlayerCredits);
        }
        Assert.True(Player.IsDocked); Assert.Equal(destination, Player.DockedStationObjectId);
        Assert.Null(Snapshot.ActiveVoyage);
        Flights.Add((_straightDays, (Time - _flightStartTime) / 288000d));
    }
    public void Dispose() => Engine.Dispose();
}

public sealed class ClusterVoyageIntegrationTests
{
    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void V2LocalAndInterclusterReturnUseCurrentGeometry(bool intercluster)
    {
        using var voyage = new ClusterVoyageFixture(42, intercluster, 1000000, GenerationInputSchemaTests.V2Config());
        voyage.Trade(TradeCommandTypes.Buy, voyage.OutboundItem);
        voyage.FlyTo(voyage.Destination);
        voyage.Trade(TradeCommandTypes.Sell, voyage.OutboundItem);
        voyage.Trade(TradeCommandTypes.Buy, voyage.ReturnItem);
        voyage.FlyTo(voyage.Origin);
        voyage.Trade(TradeCommandTypes.Sell, voyage.ReturnItem);
        Assert.Equal(voyage.Origin, voyage.Player.DockedStationObjectId);
        Assert.Equal(2, voyage.Snapshot.VoyageFinances.Length);
        Assert.All(voyage.Snapshot.VoyageFinances, f => Assert.NotNull(f.CompletedGameTimeMs));
        Assert.All(voyage.Flights, f => Assert.True(f.StraightDays >= 1));
        var map = voyage.Engine.CaptureClusterVoyageMapForTools()!;
        var clusters = voyage.Snapshot.ClusterMap!;
        Assert.All(map.Edges, e => Assert.Contains(clusters.Links, l =>
            (l.FromStationId == e.FromStationObjectId && l.ToStationId == e.ToStationObjectId) ||
            (l.ToStationId == e.FromStationObjectId && l.FromStationId == e.ToStationObjectId)));
    }

    [Fact]
    public void V2EngineUpgradeChangesEtaNotWorld()
    {
        using var original = new ClusterVoyageFixture(42, true, generation: GenerationInputSchemaTests.V2Config());
        var registry = SeededWorldBootstrapTests.Registry();
        registry = registry.WithModuleTypes([.. Enumerable.Range(0, registry.ModuleTypes.Count).Select(i =>
        {
            var m = registry.ModuleTypes.GetDefinition(i);
            return m.MaxSpeedMps is > 0 ? m with { MaxSpeedMps = m.MaxSpeedMps * 2 } : m;
        })]);
        using var upgraded = new SimulationEngine(registry);
        upgraded.LoadScenario(ScenarioLoader.LoadFromJson(ScenarioLoader.Serialize(original.Save()), true), true);
        var before = original.Engine.CaptureClusterVoyageMapForTools()!;
        var after = upgraded.CaptureClusterVoyageMapForTools()!;
        Assert.Equal(System.Text.Json.JsonSerializer.Serialize(original.Save().GameState.ClusterMap),
            System.Text.Json.JsonSerializer.Serialize(upgraded.CaptureSaveState().GameState.ClusterMap));
        Assert.Equal(before.Edges.Count, after.Edges.Count);
        foreach (var edge in before.Edges)
        {
            var changed = after.Edges.Single(e => e.FromStationObjectId == edge.FromStationObjectId && e.ToStationObjectId == edge.ToStationObjectId);
            Assert.Equal(edge.DistanceKm, changed.DistanceKm, 6);
            Assert.InRange(changed.TravelEstimateGameTimeMs, edge.TravelEstimateGameTimeMs / 2, edge.TravelEstimateGameTimeMs / 2 + 1);
            Assert.Equal(edge.FuelMultiplierPermille, changed.FuelMultiplierPermille);
        }
    }

    private static void RoundTrip(ulong seed, bool intercluster)
    {
        using var original = new ClusterVoyageFixture(seed, intercluster);
        original.Trade(TradeCommandTypes.Buy, original.OutboundItem);
        var offer = original.Snapshot.Voyage!.RouteOptions.Single(x => x.DestinationStationObjectId == original.Destination);
        if (offer.BlockReasonCode == CommandReasonCodes.InsufficientVoyageFuel)
        {
            var before = original.Save().GameState.SpaceObjects.Single(o => o.ObjectId == ClusterVoyageFixture.Ship).Modules!.Sum(m => m.FuelAmountKg ?? 0);
            original.Engine.ReceiveCommand(VoyageLifecycleTests.Undock("no-credit", original.Destination));
            var denied = original.Capture();
            Assert.Contains(denied.CommandResults, x => x.CommandId == "no-credit" && x.ReasonCode == CommandReasonCodes.InsufficientVoyageFuel);
            Assert.Null(denied.ActiveVoyage); Assert.True(original.Player.IsDocked);
            Assert.Equal(before, original.Save().GameState.SpaceObjects.Single(o => o.ObjectId == ClusterVoyageFixture.Ship).Modules!.Sum(m => m.FuelAmountKg ?? 0));
        }
        using var voyage = new ClusterVoyageFixture(seed, intercluster, 1_000_000, GenerationInputSchemaTests.V2Config());
        voyage.Trade(TradeCommandTypes.Buy, voyage.OutboundItem);
        voyage.FlyTo(voyage.Destination);
        voyage.Trade(TradeCommandTypes.Sell, voyage.OutboundItem);
        voyage.Trade(TradeCommandTypes.Buy, voyage.ReturnItem);
        voyage.FlyTo(voyage.Origin);
        voyage.Trade(TradeCommandTypes.Sell, voyage.ReturnItem);
        Assert.Equal(voyage.Origin, voyage.Player.DockedStationObjectId);
        Assert.Equal(4, voyage.Receipts.Count);
        Assert.Equal(2, voyage.Snapshot.VoyageFinances.Length);
        Assert.All(voyage.Snapshot.VoyageFinances, f => { Assert.NotNull(f.CompletedGameTimeMs); Assert.True(f.RouteFuelCostCredits >= 0); });
        Assert.All(voyage.Save().GameState.SpaceObjects.Where(o => o.MarketProfileId is not null), o => Assert.True(o.MarketBudgetCredits >= 0));
    }

    [Theory]
    [InlineData(1UL)]
    [InlineData(2UL)]
    [InlineData(42UL)]
    public void LocalTradeRoundTripThroughCommands(ulong seed) => RoundTrip(seed, false);

    [Theory]
    [InlineData(1UL)]
    [InlineData(2UL)]
    [InlineData(42UL)]
    public void InterclusterReturnVoyageThroughCommands(ulong seed) => RoundTrip(seed, true);

    [Fact]
    public void OrbitVoyagePreservesApproachAndLedger()
    {
        using var voyage = new ClusterVoyageFixture(42, true, 1000000, GenerationInputSchemaTests.V2Config());
        voyage.Trade(TradeCommandTypes.Buy, voyage.OutboundItem);
        voyage.FlyTo(voyage.Destination, v =>
        {
            Assert.Equal(6, v.Player.SpeedKmS);
            Assert.Equal(FlightStatus.Running, v.Snapshot.Flight?.Status); Assert.False(v.Player.IsDocked);
            Assert.Equal(v.Destination, v.Snapshot.ActiveVoyage!.DestinationStationObjectId);
        });
        var flight = Assert.Single(voyage.Flights);
        Assert.True(flight.ActualDays >= flight.StraightDays);
        Assert.NotEqual(flight.StraightDays, flight.ActualDays);
        var receipt = voyage.Trade(TradeCommandTypes.Sell, voyage.OutboundItem);
        var finance = Assert.Single(voyage.Snapshot.VoyageFinances);
        Assert.Equal(receipt.TotalCredits, finance.GrossSalesCredits);
        Assert.Equal(voyage.Receipts[0].TotalCredits, finance.CostOfGoodsSoldCredits);
        Assert.Equal(finance.GrossSalesCredits - finance.CostOfGoodsSoldCredits - finance.RouteFuelCostCredits - finance.PortFeesAssessedCredits - finance.EventCostsCredits + finance.PassengerPayoutCredits - finance.PassengerPenaltyCredits, finance.NetProfitCredits);
    }
}
