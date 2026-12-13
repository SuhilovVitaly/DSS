using System.Collections.Immutable;

namespace DeepSpaceSaga.Contracts;

/// <summary>In-process package data for the presentation layer. Never serialized into a slot or a snapshot.</summary>
public sealed record ScenarioResourcesView(ScenarioView Owner, string ContentRoot, string PackageRoot,
    ImmutableDictionary<string, string> English, ImmutableDictionary<string, string> Russian,
    ImmutableDictionary<string, string> Assets, ImmutableDictionary<string, ImmutableDictionary<string, string>> Storyboards,
    string? Interrogation, string? SensorReport);

public interface IScenarioResourceSource
{
    ScenarioResourcesView? ScenarioResources { get; }
}
