using System.Text.Json;

internal static class DemoPlaytestProtocol
{
    internal sealed record CompanyState(int ActivePilots, int ReadyDrones, long FuelKg, long Ammo, long Debt);
    internal sealed record Observation(string Build, ulong Seed, string Machine, string Profile, string Locale,
        DateTimeOffset Started, DateTimeOffset Ended, long GameStartMs, long GameEndMs, string Route,
        long StartingCredits, long EndingCredits, long AccruedCost, long Debt, string Outcome, string Evidence,
        string? BlockerOwner = null, long? LedgerNet = null, CompanyState? Before = null, CompanyState? After = null);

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
        if (o.LedgerNet is null || o.Before is null || o.After is null || new[] { o.Before, o.After }.Any(s =>
            s.ActivePilots < 0 || s.ReadyDrones < 0 || s.FuelKg < 0 || s.Ammo < 0 || s.Debt < 0) || o.After.Debt != o.Debt ||
            o.Build.Length != 40 || !o.Build.All(Uri.IsHexDigit) || o.Ended <= o.Started || o.GameEndMs < o.GameStartMs ||
            new[] { o.Machine, o.Profile, o.Locale, o.Route, o.Evidence }.Any(string.IsNullOrWhiteSpace) ||
            o.Outcome is not ("PASS" or "BLOCKED") || o.Outcome == "BLOCKED" && string.IsNullOrWhiteSpace(o.BlockerOwner))
            throw new InvalidDataException("Incomplete playtest evidence for " + item.Id);
    }

    internal static async Task Write(string output, IEnumerable<Case> cases, bool update = false)
    {
        if (!Path.IsPathFullyQualified(output)) throw new ArgumentException("Absolute playtest path required.");
        Directory.CreateDirectory(output);
        var observed = cases.ToArray();
        if (!observed.Select(c => c.Id).Order().SequenceEqual(New().Select(c => c.Id).Order()))
            throw new InvalidDataException("The playtest must include each required case exactly once.");
        var definitions = New().ToDictionary(c => c.Id);
        foreach (var item in observed)
        {
            if (definitions[item.Id].Owner != item.Owner || definitions[item.Id].Scenario != item.Scenario)
                throw new InvalidDataException("Unexpected case definition " + item.Id);
            Validate(item);
        }
        var json = new { schemaVersion = 1, humanVerdict = "OPEN", observations = observed };
        string path = Path.Combine(output, "first-playtest.json");
        if (!update && File.Exists(path)) return;
        string temp = path + "." + Guid.NewGuid().ToString("N") + ".tmp";
        try
        {
            await File.WriteAllTextAsync(temp, JsonSerializer.Serialize(json, new JsonSerializerOptions { WriteIndented = true }));
            try { File.Move(temp, path, update); }
            catch (IOException) when (!update && File.Exists(path)) { }
        }
        finally { if (File.Exists(temp)) File.Delete(temp); }
    }
}
