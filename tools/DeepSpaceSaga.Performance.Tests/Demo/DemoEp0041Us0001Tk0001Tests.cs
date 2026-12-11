public sealed class DemoEp0041Us0001Tk0001Tests
{
    private static readonly DemoContinuityAcceptance.Boundary State = new("carrier", 1900, "one", "drone", "lost", "receipt", 3);

    [Fact]
    public void ContinuityHarness_DetectsDoubleSettlement() =>
        Assert.Throws<InvalidDataException>(() => DemoContinuityAcceptance.Verify(State, State with { Credits = 1800 }, "duplicate"));

    [Fact]
    public void ContinuityHarness_DetectsCrewResurrection() =>
        Assert.Throws<InvalidDataException>(() => DemoContinuityAcceptance.Verify(State, State with { Crew = "one,lost" }, "load"));

    [Fact]
    public void FailureReport_ContainsOwningStory()
    {
        var failure = Assert.Throws<InvalidDataException>(() => DemoContinuityAcceptance.Verify(State, State with { Stock = 4 }, "rearm"));
        Assert.Contains("EP-0033", failure.Message);
        Assert.Contains("rearm", failure.Message);
    }
}
