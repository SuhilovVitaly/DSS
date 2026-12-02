using System.Text.Json;

internal static class DemoPlaytestProtocol
{
    internal sealed record Observation(string Build, ulong Seed, string Machine, string Profile, string Locale,
        DateTimeOffset Started, DateTimeOffset Ended, long GameStartMs, long GameEndMs, string Route,
        long StartingCredits, long EndingCredits, long AccruedCost, long Debt, string Outcome, string Evidence,
        string? BlockerOwner = null);

    internal sealed record Case(string Id, string Scenario, string Owner, Observation? Observation = null)
    {
        public string Status => Observation is null ? "OPEN" : Observation.Outcome;
        public double? WallMinutes => Observation is null ? null : (Observation.Ended - Observation.Started).TotalMinutes;
        public long? GameElapsedMs => Observation is null ? null : Observation.GameEndMs - Observation.GameStartMs;
        public long? CashDelta => Observation is null ? null : Observation.EndingCredits - Observation.StartingCredits;
    }

    internal static Case[] New() =>
    [
        new("passenger-trade", "Accept passengers and carry owned goods; record settlement and net margin.", "EP-0034 / EP-0037"),
        new("direct-fight", "Fly the direct corridor and resolve the encounter.", "EP-0035"),
        new("evade", "Evade a known pursuit and finish the delivery.", "EP-0035"),
        new("pilot-loss", "Lose a pilot, verify the memorial and recruit a replacement.", "EP-0033 / EP-0038"),
        new("empty-wing", "Lose the ready wing, buy and rearm a replacement and fly again.", "EP-0033"),
        new("deadline", "Miss a deadline and inspect the penalty, journal and remaining cash.", "EP-0034"),
        new("upgrade", "Pay for an upgrade from voyage income and compare the next sortie.", "EP-0037")
    ];

    internal static void Validate(Case item)
    {
        if (item.Observation is not { } o) return;
        if (o.Build.Length != 40 || !o.Build.All(Uri.IsHexDigit) || o.Ended <= o.Started || o.GameEndMs < o.GameStartMs ||
            new[] { o.Machine, o.Profile, o.Locale, o.Route, o.Evidence }.Any(string.IsNullOrWhiteSpace) ||
            o.Outcome is not ("PASS" or "BLOCKED") || o.Outcome == "BLOCKED" && string.IsNullOrWhiteSpace(o.BlockerOwner))
            throw new InvalidDataException("Incomplete playtest evidence for " + item.Id);
    }

    internal static async Task Write(string output, IEnumerable<Case> cases)
    {
        if (!Path.IsPathFullyQualified(output)) throw new ArgumentException("Absolute playtest path required.");
        Directory.CreateDirectory(output);
        var observed = cases.ToArray();
        if (!observed.Select(c => c.Id).Order().SequenceEqual(New().Select(c => c.Id).Order()))
            throw new InvalidDataException("The playtest must include each required case exactly once.");
        foreach (var item in observed) Validate(item);
        var json = new { schemaVersion = 1, humanVerdict = "OPEN", observations = observed };
        await File.WriteAllTextAsync(Path.Combine(output, "first-playtest.json"), JsonSerializer.Serialize(json, new JsonSerializerOptions { WriteIndented = true }));
    }
}
