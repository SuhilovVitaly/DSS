using System.Text.Json;

namespace DeepSpaceSaga.Client.Tests;

public sealed class Ep0053Us0015Tk0002Tests
{
    [Fact]
    public void BuyersAcceptance()
    {
        var root = Path.Combine(TestPaths.ClientOutput, "Scenarios/AuroraV2");
        using var book = JsonDocument.Parse(File.ReadAllText(Path.Combine(root, "Dialogues/buyers.json")));
        var entries = book.RootElement.GetProperty("dialogues").EnumerateArray().Select(d => d.GetProperty("nodes")[0]).ToArray();
        Assert.Equal(2, entries.Select(d => d.GetProperty("speakerId").GetString()).Distinct().Count());
        foreach (string language in new[] { "Russian", "English" })
        {
            using var text = JsonDocument.Parse(File.ReadAllText(Path.Combine(root, $"Locale/{language}.json")));
            foreach (var offer in entries)
            {
                Assert.DoesNotMatch("[0-9]", text.RootElement.GetProperty(offer.GetProperty("textKey").GetString()!).GetString()!);
                Assert.Equal(2, offer.GetProperty("choices").GetArrayLength());
            }
        }
    }
}
