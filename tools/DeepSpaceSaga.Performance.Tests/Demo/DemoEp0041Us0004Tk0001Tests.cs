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
    public async Task PassingCategoriesCannotCloseUnverifiedBoardCriteria()
    {
        var root = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString("N"));
        var story = "EP-0041-US-0001-test";
        var dir = Directory.CreateDirectory(Path.Combine(root, "DB", "Board", "EP-0041-test", story)).FullName;
        try
        {
            var evidence = Path.Combine(dir, story + ".md");
            await File.WriteAllTextAsync(evidence, "- **AC-01.** Observed");
            var input = Path.Combine(root, "input.json");
            var gates = Gates().Select(g => g with { Status = "PASS", Evidence = evidence }).ToList();
            foreach (var expected in new[] { "OPEN", "PASS" })
            {
                await File.WriteAllTextAsync(input, System.Text.Json.JsonSerializer.Serialize(gates));
                await DemoReleaseAcceptance.WriteMatrix(root, root, Sha, input);
                using var report = System.Text.Json.JsonDocument.Parse(await File.ReadAllTextAsync(Path.Combine(root, "release-matrix.json")));
                Assert.Equal(expected, report.RootElement.GetProperty("result").GetString());
                gates.Add(new(story + "/AC-01", "PASS", Sha, evidence));
            }
        }
        finally { Directory.Delete(root, true); }
    }

    [Fact]
    public void OpenCriticalDefect_BlocksRelease()
    {
        var gates = Gates();
        gates[0] = gates[0] with { CriticalDefect = "P1 loss after load" };
        Assert.Equal("BLOCKED", DemoReleaseAcceptance.Evaluate(Sha, gates));
    }
}
