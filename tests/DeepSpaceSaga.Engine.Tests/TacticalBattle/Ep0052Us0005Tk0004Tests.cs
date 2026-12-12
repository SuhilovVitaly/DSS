using System.Text.Json;
using DeepSpaceSaga.Engine.TacticalBattle;
using DeepSpaceSaga.Engine.TacticalBattle.Content;

namespace DeepSpaceSaga.Engine.Tests.TacticalBattle;

public sealed class Ep0052Us0005Tk0004Tests
{
    private static string Data([System.Runtime.CompilerServices.CallerFilePath] string path = "") =>
        Path.GetFullPath(Path.Combine(Path.GetDirectoryName(path)!, "../../../src/DeepSpaceSaga.Client/Data"));

    [Fact]
    public void RejectBadTuning()
    {
        string json = File.ReadAllText(Path.Combine(Data(), "TacticalForecast.json"));
        foreach (var invalid in new[] { "{}", "null", json.Replace("0.75", "75"), json.Replace("1.25", "0"), json.Replace("1.25","0.99"),
            json.Replace("trackStep", "TrackStep"), json.Replace("1.25", "1e400"),
            json.Replace("{", "{\"other\":0,"), json.Replace("{", "{\"trackCap\":15,") })
        {
            var error = Assert.Throws<TacticalBattleContentException>(() =>
                TacticalBattleContentLoader.ParseModifiers(JsonSerializer.Deserialize<JsonElement>(invalid)));
            Assert.Equal("TacticalForecast.json", error.Issue.File);
            Assert.NotEmpty(error.Issue.Field);
        }
    }

    [Fact]
    public void PublishModifiers()
    {
        var rules = TacticalBattleContentLoader.Load(Path.Combine(Data(), "TacticalBattle")).Rules;
        var snapshot = TacticalBattleSnapshotBuilder.Rules(rules);
        Assert.Equal(1.6, snapshot.Modifiers!.RearDisableWeight);
        Assert.Equal(30, snapshot.Modifiers.RecoveryRadius);
        Assert.True(snapshot.RearWeighted);
        Assert.False(TacticalBattleSnapshotBuilder.Rules(rules with { Modifiers = null }).RearWeighted);
        Assert.Null(TacticalBattleSnapshotBuilder.Rules(rules with { Modifiers = null }).Modifiers);
    }
}
