using DeepSpaceSaga.Engine.Content;
using DeepSpaceSaga.Contracts;
using System.Text.Json.Nodes;

namespace DeepSpaceSaga.Client.Tests;

public sealed class Ep0049Us0007Tk0002Tests
{
    [Fact]
    public async Task ProfileViews()
    {
        await AuroraPresentationPath.Start(false); await AuroraPresentationPath.Start(true);
    }
}
