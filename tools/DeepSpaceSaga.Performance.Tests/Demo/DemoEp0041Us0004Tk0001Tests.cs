public sealed class DemoEp0041Us0004Tk0001Tests
{
    private static string Sha => new('a', 40);
    private static DemoReleaseAcceptance.Gate[] Gates() => DemoReleaseAcceptance.GateIds.Select(id => new DemoReleaseAcceptance.Gate(id, "OPEN", Sha, null)).ToArray();

    [Fact]
    public void ReleaseMatrix_RejectsMissingGate() => Assert.Throws<InvalidDataException>(() =>
        DemoReleaseAcceptance.Evaluate(Sha, Gates().Skip(1).ToArray()));

    [Fact]
    public void Evidence_BindsExactBuild()
    {
        var gates = Gates();
        Assert.Equal("OPEN", DemoReleaseAcceptance.Evaluate(Sha, gates));
        gates[0] = gates[0] with { Commit = new string('b', 40) };
        Assert.Throws<InvalidDataException>(() => DemoReleaseAcceptance.Evaluate(Sha, gates));
    }

    [Fact]
    public void OpenCriticalDefect_BlocksRelease()
    {
        var gates = Gates();
        gates[0] = gates[0] with { CriticalDefect = "P1 loss after load" };
        Assert.Equal("BLOCKED", DemoReleaseAcceptance.Evaluate(Sha, gates));
    }
}
