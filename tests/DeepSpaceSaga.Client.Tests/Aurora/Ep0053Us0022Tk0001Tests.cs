using DeepSpaceSaga.Engine.Content;

namespace DeepSpaceSaga.Client.Tests;

public sealed class Ep0053Us0022Tk0001Tests
{
    [Fact]
    public void TranslationsAcceptance()
    {
        var scope = ScenarioContent.Load(Path.Combine(TestPaths.ClientOutput, "Scenarios/AuroraV2/scenario.json"), "aurora")!;
        var story = new[] { "passage", "ambush", "interrogation", "shuttle", "security" };
        Assert.Equal(new[] { 1, 4, 3, 4, 4 }, story.Select(id => scope.Dialogues.Single(d => d.DialogueId == id).Nodes.Length));
        Assert.Equal(new[] { "arrival", "buyers", "collector", "freeport" },
            scope.Dialogues.Select(d => d.DialogueId).Except(story).Order(StringComparer.Ordinal));
        Assert.Equal(scope.Russian.Keys.Order(), scope.English.Keys.Order());
        var keys = scope.Dialogues.SelectMany(d => d.Nodes).SelectMany(n => n.Choices.Select(c => c.TextKey).Append(n.TextKey))
            .Concat(scope.Dialogues.SelectMany(d => d.Nodes).Select(n => n.ListenerTextKey).OfType<string>())
            .Concat(AuroraShopCatalog.Read(scope)!.Offers.Select(o => o.NameKey))
            .Concat(AuroraJobsCatalog.Read(scope)!.Targets.Select(t => t.NameKey))
            .Concat(["Aurora.buyer", "Aurora.orders", "Aurora.shop", "Aurora.Wreck.title"]);
        foreach (var language in new[] { "English", "Russian" })
        {
            var dictionary = language == "English" ? scope.English : scope.Russian;
            using var locale = Localization.UseLocaleForTests(language, dictionary);
            foreach (var key in keys)
            {
                var text = Localization.Get(key);
                Assert.Equal(dictionary[key], text);
                Assert.NotEqual(key, text);
                Assert.DoesNotMatch("Аврор[аы] [ХX]|Aurora X", text);
            }
        }
    }
}
