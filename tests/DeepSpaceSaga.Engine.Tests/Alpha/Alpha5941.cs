using Xunit.Abstractions;

namespace DeepSpaceSaga.Engine.Tests;

public class Alpha5941(ITestOutputHelper output)
{
    [Fact]
    public void PairedToScan()
    {
        using var route = new AlphaVoyageRoute(output);
        route.Run([2, 2, 2]);
    }

    [Fact]
    public void SurveyWithDeferral()
    {
        using var route = new AlphaVoyageRoute(output);
        route.Run([3, 2, 1], defer: true);
    }

    [Fact]
    public void CompareTwoSurveyTrips()
    {
        using var route = new AlphaVoyageRoute(output);
        route.Run([3, 3]);
    }

    [Fact]
    public void ReturnAfterScan()
    {
        using var route = new AlphaVoyageRoute(output);
        route.Run([2, 2, 2], returnHome: true);
    }
}
