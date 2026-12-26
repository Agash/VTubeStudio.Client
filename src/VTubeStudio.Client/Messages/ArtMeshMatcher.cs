using System.Text.Json.Serialization;

namespace VTubeStudio.Client.Messages;

/// <summary>Which ArtMeshes to tint: those that match any of the lists. Upper and lower case are the same.</summary>
public sealed record ArtMeshMatcher
{
    /// <summary>Gets a matcher for the whole model.</summary>
    public static ArtMeshMatcher All { get; } = new() { TintAll = true };

    /// <summary>Gets a value indicating whether to tint all of them, whatever the lists say.</summary>
    public bool TintAll { get; init; }

    /// <summary>Gets their places in the model.</summary>
    [JsonPropertyName("artMeshNumber")]
    public IReadOnlyList<int> ArtMeshNumbers { get; init; } = [];

    /// <summary>Gets their ids.</summary>
    public IReadOnlyList<string> NameExact { get; init; } = [];

    /// <summary>Gets parts of their ids.</summary>
    public IReadOnlyList<string> NameContains { get; init; } = [];

    /// <summary>Gets their tags.</summary>
    public IReadOnlyList<string> TagExact { get; init; } = [];

    /// <summary>Gets parts of their tags.</summary>
    public IReadOnlyList<string> TagContains { get; init; } = [];

    /// <summary>Gets the ids of their groups.</summary>
    [JsonPropertyName("artMeshGroupIDExact")]
    public IReadOnlyList<string> ArtMeshGroupIdExact { get; init; } = [];
}
