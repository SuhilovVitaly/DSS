using DeepSpaceSaga.Client.UI.Screens.TacticalBattle;
using DeepSpaceSaga.Contracts;
using DeepSpaceSaga.Engine;
using DeepSpaceSaga.Engine.LocalClient;
using DeepSpaceSaga.Engine.Scenario;
using DeepSpaceSaga.Engine.TacticalBattle;
using DeepSpaceSaga.Engine.TacticalBattle.Content;
using System.Text.Json;
using System.Collections.Immutable;
namespace DeepSpaceSaga.Client.Tests.TacticalBattle;

[Collection("InterfaceLog")]
public class Ep0052Us0012Tk0004Tests
{
    static string Root => Path.Combine(TestPaths.Repository, "src", "DeepSpaceSaga.Client");
    static string Signature(TacticalBattleSnapshot s) => JsonSerializer.Serialize(s with { BattleId = "" });
    static MoveTacticalBattleRequest Move(ApproachController? ctl, TacticalBattleSnapshot state)
    {
        if (ctl is not null)
        {
            var orders = new TacticalBattleOrders();
            orders.Observe(state);
            var frame = orders.Capture();
            if (state.Revision == 1) Assert.True(ctl.Start(state, frame));
            if (ctl.Active)
            {
                Assert.True(ctl.Reserve(state, frame));
                Assert.False(ctl.Reserve(state, frame));
                return ctl.Pending!;
            }
        }
        return new("move" + state.Revision, state.BattleId, state.Revision, state.Suggestions);
    }
    static FireTacticalBattleRequest Fire(TacticalBattleSnapshot state) => new("fire" + state.Revision, state.BattleId, state.Revision,
        [.. state.Targets.Select(t => new TacticalFireTarget(t.DroneId, t.DefaultTargetId))]);

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void ManualParity(bool squad)
    {
        var catalog = TacticalBattleContentLoader.Load(Path.Combine(Root, "Data/TacticalBattle"));
        if (squad)
        {
            var s = catalog.Scenarios["initial"];
            var enemy = s.Sides[1];
            var other = enemy.CarrierGroup[0] with { Id = "second", Y = 300 };
            enemy = enemy with { Carriers = [enemy.CarrierGroup[0], other], Drones = enemy.Drones.Select((d, i) => i % 2 == 0 ? d : d with { OriginCarrierId = other.Id }).ToImmutableArray() };
            catalog = catalog with { Scenarios = new([("initial", s with { Sides = [s.Sides[0], enemy] })]) };
        }
        TacticalBattleSession Session() => TacticalBattleSession.TryCreate(catalog, new("start", 1, "initial"), out _)!;
        var plain = Session(); var fast = Session();
        Assert.Equal(squad ? 2 : 1, plain.Battle.Carriers.Count(c => c.Side == "B"));
        var ctl = new ApproachController();
        for (int i = 0; i < 500; i++)
        {
            var state = plain.Capture(); var accelerated = fast.Capture();
            Assert.Equal(Signature(state), Signature(accelerated));
            Assert.Equal(plain.Battle.Random.Calls, fast.Battle.Random.Calls);
            if (state.Phase == TacticalBattlePhase.Over) break;
            if (state.Phase == TacticalBattlePhase.Move)
            {
                Assert.True(plain.Move(Move(null, state)).Accepted);
                var response = fast.Move(Move(ctl, accelerated));
                Assert.True(response.Accepted);
                ctl.Observe(response with { State = fast.Capture() });
            }
            else
            {
                Assert.False(ctl.Active);
                Assert.True(plain.Fire(Fire(state)).Accepted);
                Assert.True(fast.Fire(Fire(accelerated)).Accepted);
            }
        }
        Assert.NotNull(plain.Battle.Result);
        Assert.Equal(plain.Battle.SelfDestructedCarrierIds.Order(), fast.Battle.SelfDestructedCarrierIds.Order());
        Assert.False(ctl.Active);
    }

    [Fact]
    public async Task CampaignParity()
    {
        string scenario = Environment.GetEnvironmentVariable("DSS_EP0052_SCENARIO") ?? "Demo";
        async Task<string> Play(ApproachController? controller)
        {
            using var engine = SimulationEngine.CreateFromScenarioFile(Path.Combine(Root, "Settings.json"), Path.Combine(Root, "Scenarios", scenario, "scenario.json"));
            await using var connection = new LocalGameSessionConnection(engine, Path.GetTempPath());
            foreach (string choice in new[] { "continue", "sound-alarm", "enter-battle" })
            {
                var node = engine.CaptureSnapshot().ActiveDialogue!;
                await connection.SendDialogueCommandAsync(new(choice, DialogueAction.Choose, node.InstanceId, node.Revision, choice));
            }
            var ship = engine.CaptureSnapshot().CarrierOperations!;
            var state = (await connection.StartTacticalBattleAsync(new("battle", 1, "initial") { SourceShipId = ship.ShipId, ExpectedCarrierRevision = ship.Revision, RequireBattleResults = true })).State!;
            var trace = new List<string>();
            for (int i = 0; i < 500 && state.Phase != TacticalBattlePhase.Over; i++)
            {
                var reply = state.Phase == TacticalBattlePhase.Move ?
                    await connection.MoveTacticalBattleAsync(Move(controller, state)) :
                    await connection.FireTacticalBattleAsync(Fire(state));
                Assert.True(reply.Accepted, reply.Code.ToString());
                controller?.Observe(reply);
                state = reply.State!;
                trace.Add(Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(System.Text.Encoding.UTF8.GetBytes(Signature(state)))));
            }
            Assert.NotNull(state.Outcome);
            DemoCampaignSnapshot Campaign() => engine.CaptureSnapshot().DemoCampaign!;
            var open = new OpenBattleResultsCommand("open", Campaign().Revision, state.BattleId);
            var opened = await connection.ExecuteDemoCampaignAsync(open);
            Assert.True(opened.Applied, opened.Reason);
            Assert.Equal(opened, await connection.ExecuteDemoCampaignAsync(open));
            Assert.True(Campaign().BattleResults!.CanLoot);
            Assert.True(Campaign().Rewards!.Loot!.RequiresPrisonerBeforeExit);
            var pilot = Campaign().Rewards!.Loot!.Objects.First(o => o.Pilot is { Alive: true, Captured: false });
            var arrest = new ArrestPilotCommand("arrest", Campaign().Revision, state.BattleId, pilot.ObjectId);
            Assert.True((await connection.ExecuteDemoCampaignAsync(arrest)).Applied);
            Assert.True((await connection.ExecuteDemoCampaignAsync(arrest)).Applied);
            Assert.Single(Campaign().Company!.Prisoners!.Prisoners);
            return string.Join(",", trace) + JsonSerializer.Serialize(new { pilot.ObjectId, Campaign().BattleResults, Campaign().Rewards });
        }
        Assert.Equal(await Play(null), await Play(new()));
    }
}
