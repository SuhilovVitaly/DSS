using System.Text.RegularExpressions;

namespace DeepSpaceSaga.Client.Tests;

public sealed class Ep0050Us0003Tk0001LocaleTests
{
    [Fact]
    public void VerifyLocale()
    {
        var root = AppContext.BaseDirectory;
        var demo = Path.Combine(root, "Scenarios/Demo");
        Dictionary<string, string> Read(string language)
        {
            var common = DemoContentProbe.Read(Path.Combine(root, $"Data/Locale/{language}.json"));
            var local = DemoContentProbe.Read(Path.Combine(demo, $"Locale/{language}.json"));
            var map = local.EnumerateObject().ToDictionary(p => p.Name, p => p.Value.GetString()!);
            foreach (var (key, value) in map)
            {
                Assert.False(common.TryGetProperty(key, out _));
                Assert.False(string.IsNullOrWhiteSpace(value));
            }
            foreach (var path in Directory.EnumerateFiles(Path.Combine(demo, "Dialogues"), "*.json"))
                foreach (Match m in Regex.Matches(File.ReadAllText(path), """ "textKey":\s*"(Demo\.[^"]+)" """.Trim()))
                    Assert.Contains(m.Groups[1].Value, map.Keys);
            Assert.Contains("Demo.Opening.RefuelAt", map.Keys);
            Assert.True(common.TryGetProperty("Dialogue.Duty.Captain", out _));
            return map;
        }
        var ru = Read("Russian");
        var en = Read("English");
        Assert.Equal(ru.Keys.Order(), en.Keys.Order());
        static string[] Args(string value) => Regex.Matches(value, @"\{[^}]+\}").Select(m => m.Value).Order().ToArray();
        foreach (var key in ru.Keys) Assert.Equal(Args(ru[key]), Args(en[key]));
    }
}
