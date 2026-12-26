using System.Text.Json.Serialization;
using VTubeStudio.Client.Serialization;

namespace VTubeStudio.Client.Events;

/// <summary>Configures which items are told of: those on either list, or all when both are empty.</summary>
public sealed record ItemEventConfig()
    : VTubeStudioEventConfig<ItemEventConfig, ItemEvent>(
        VTubeStudioJsonContext.Default.ItemEventConfig
    )
{
    /// <summary>Gets the items' ids.</summary>
    [JsonPropertyName("itemInstanceIDs")]
    public IReadOnlyList<string> ItemInstanceIds { get; init; } = [];

    /// <summary>Gets parts of the items' file names.</summary>
    public IReadOnlyList<string> ItemFileNames { get; init; } = [];
}
