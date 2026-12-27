using Xunit.Abstractions;

namespace DeepSpaceSaga.Engine.Tests;

public class Alpha5942(ITestOutputHelper output)
{
    [Fact]
    public void CancelThenEarn()
    {
        foreach (bool inFlight in new[] { true, false })
        {
            using var route = new AlphaVoyageRoute(output);
            route.CancelAndRecover(inFlight);
        }
    }

    [Fact]
    public void WrongScannerRecovery()
    {
        using var route = new AlphaVoyageRoute(output);
        route.ReplaceOptics();
    }
}
