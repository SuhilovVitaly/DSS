using System.Collections.Immutable;
using DeepSpaceSaga.Contracts;
using DeepSpaceSaga.Engine.Scenario;
using DeepSpaceSaga.Engine.Content;
using DeepSpaceSaga.Engine.TacticalBattle.Content;

namespace DeepSpaceSaga.Engine;

public sealed partial class SimulationEngine
{
    private bool ChapterWingReady() => ChapterServices && OnLightCarrier && !ChapterShip.IsDestroyed &&
        GetOwnedWing(PlayerShipObjectId!).Any(d => CanDeployDrone(ChapterShip, d));

    private string? BaseBlocker(JobObligation job)
    {
        if (!ChapterWingReady()) return "wing";
        if (job.Status != "active" || job.Type != "base" || job.DeadlineGameTimeMs < _processedWorldTimeMs ||
            job.ObjectiveId != _auroraSystem?.Base.Id) return "expired";
        if (ChapterShip.IsDocked || !InRange(ChapterShip, job.Target!, _processedSimulationTimeMs)) return "distance";
        return null;
    }

    private JobObligation? BaseOrder() => Ledger.Contracts.SingleOrDefault(j => j.Type == "base" && j.Status == "active");

    private bool ReadyForBase(StartTacticalBattleRequest request) =>
        ChapterServices && _demoDefinitions.ChapterJobs?.Base is { } profile && request.ScenarioId == profile.Id &&
        request.Seed == profile.Seed && request.RequireBattleResults && request.SourceShipId == PlayerShipObjectId &&
        request.OwnTacticId == null && request.EnemyTacticId == null && _dialogue.Active == null &&
        BaseOrder() is { } order && BaseBlocker(order) == null;

    private static BattleScenario BaseDefense(BattleScenario source, AuroraBaseProfile profile)
    {
        var enemy = source.Sides.Single(s => s.Id != (source.Goal?.PlayerSide ?? "A"));
        var baseUnit = enemy.Carrier with { Id = profile.TargetId };
        var defense = enemy with
        {
            Carrier = baseUnit,
            Carriers = [baseUnit],
            Drones = [.. enemy.Drones.Take(profile.Defenders).Select(d => d with { OriginCarrierId = baseUnit.Id })]
        };
        return source with { Name = profile.TargetId, Sides = source.Sides.Replace(enemy, defense) };
    }

    private static string BaseBattleId(JobObligation order) => "base/" + order.ContractId;

    private (DemoCampaignData Data, long Balance) ResolveBaseOrder(DemoCampaignData data,
        TacticalBattle.TacticalBattleSession session, bool shipDestroyed)
    {
        if (BaseOrder() is not { } order || BaseBattleId(order) != session.Id || order.ObjectiveId != _auroraSystem?.Base.Id ||
            session.Battle.Carriers.SingleOrDefault(c => c.Side != session.PlayerSide && c.Id == order.ObjectiveId) is not { } target)
            throw new ScenarioException("Unbound base result.");
        if (shipDestroyed || target.Hull > 0 || session.Battle.Result?.Kind.ToString() != session.PlayerSide)
        {
            var (failed, _, balance) = FailOrder(order, "failed", _processedWorldTimeMs);
            return (data with { Ledger = failed with { LastBaseBattle = session.Id } }, balance);
        }

        var (ledger, amount) = SettleOrder(Ledger, order.ContractId, _processedWorldTimeMs);
        if (amount <= 0) throw new ScenarioException("Invalid base payment.");
        long paid = Math.Min(amount, ledger.Debt);
        var outcome = ledger with { LastBaseBattle = session.Id, BaseDestroyed = true, Debt = ledger.Debt - paid };
        return (data with { Ledger = outcome }, checked(PlayerCredits + amount - paid));
    }
}
