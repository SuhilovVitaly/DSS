using DeepSpaceSaga.Contracts;
using static DeepSpaceSaga.Client.Tests.Ep0055Us0001Tk0002Tests;
using System.Text.RegularExpressions;

namespace DeepSpaceSaga.Client.Tests;

public sealed class Ep0055Us0016Tk0004Tests
{
    [Fact]
    public void AllPanelLabels()
    {
        foreach (var name in new[] { "Russian", "English" })
        {
            var d = Strings(name);
            foreach (var key in new[] { "Route", "Intercept", "Escort", "MatchVelocity", "Dock", "Left", "Right", "SlowDown", "SpeedUp", "SetSpeed", "Autopilot", "HandControl" })
                Assert.False(string.IsNullOrWhiteSpace(d["Flight." + key]));
        }
    }

    [Fact]
    public void NoMissingReasons()
    {
        foreach (var name in new[] { "Russian", "English" })
        {
            var d = Strings(name); foreach (var key in new[] { "TargetLost", "Stale", "SendFailed", "NoRoute", "BadLimit", "Unavailable", "NeedPort", "NeedObject", "Captured", "OutOfFuel", "Horizon", "FirstManual", "TimeZone", "TimeFailure", "TargetFast", "Unreachable", "EscapeLost", "NoHeading", "Cycle" })
                Assert.DoesNotContain("Flight.", d["Flight." + key]);
        }
    }

    [Fact]
    public void PlaceholderParity()
    {
        var ru = Strings("Russian"); var en = Strings("English");
        Assert.Equal(ru.Keys.Order(), en.Keys.Order());
        string[] Args(string val) => Regex.Matches(val, @"[{][^}]+[}]").Select(m => m.Value).Order().ToArray();
        foreach (string key in ru.Keys) Assert.Equal(Args(ru[key]), Args(en[key]));
    }

    [Fact]
    public void TwoBlocksLabels()
    {
        foreach (string name in new[] { "Russian", "English" })
        {
            var d = Strings(name);
            foreach (var key in new[] { "SyncBoth", "SyncHeading", "SyncSpeed", "SyncMenu", "AppendPoint", "ObjectInfo", "SetSpeed", "PickRoute", "Fast", "Rendezvous", "KeepDistance", "Follow", "OrbitObject", "Escape", "Resume", "Cancel", "EditRoute", "PortReady", "PortApproach", "PortRelease", "AlignTo" })
            {
                var text = d["Flight." + key]; Assert.NotEmpty(text); Assert.DoesNotContain("engine.", text);
            }
            Assert.NotEqual(d["Flight.SyncHeading"], d["Flight.SyncSpeed"]);
            Assert.DoesNotContain("Flight.Approach", d.Keys);
        }
    }
}
