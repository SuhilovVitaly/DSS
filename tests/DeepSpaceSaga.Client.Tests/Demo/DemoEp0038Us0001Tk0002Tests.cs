using DeepSpaceSaga.Engine.Content;

namespace DeepSpaceSaga.Client.Tests.Demo;

public sealed class DemoEp0038Us0001Tk0002Tests
{
    private static DemoProgressionDefinition Rules => DemoCampaignDefinitions.Load(AppContext.BaseDirectory).Progression!;

    [Fact]
    public void Content_LoadsAndReferencesResolve()
    {
        Assert.Equal(10, Rules.Awards.Participation);
        Assert.Equal(10, Rules.Awards.VictoryBonus);
        Assert.Equal(["accuracy", "maneuver"], Rules.Specializations.Select(s => s.Skill));
        Assert.Equal(5, Rules.FirstRankAccuracyBonus);
    }

    [Fact]
    public void DemoLimits_AreSatisfied()
    {
        Assert.Equal(new[] { 20, 50 }, Rules.Thresholds.ToArray());
        int victory = Rules.Awards.Participation + Rules.Awards.VictoryBonus;
        Assert.True(victory >= Rules.Thresholds[0]);
        Assert.True(2 * victory + Rules.Awards.Participation >= Rules.Thresholds[1]);
    }

    [Fact]
    public void LegacyScenario_DoesNotReceiveDemoGrant()
    {
        Assert.Null(new DemoCampaignDefinitions(null, null).Progression);
    }
}
