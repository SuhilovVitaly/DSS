using DeepSpaceSaga.Contracts;
using DeepSpaceSaga.Engine.Content;
using DeepSpaceSaga.Engine.Scenario;
using DeepSpaceSaga.Engine.Tests.Demo;
using DeepSpaceSaga.Engine.TacticalBattle;
using DeepSpaceSaga.Engine.LocalClient;

namespace DeepSpaceSaga.Engine.Tests;

public sealed class Ep0049Us0007Tk0001Tests
{
    [Fact]
    public async Task CampaignPath()
    {
        await AuroraCampaignPath.Run(true); await AuroraCampaignPath.Run(false);
    }
}
