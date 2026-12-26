using System.Text.Json.Serialization;

namespace VTubeStudio.Client.Messages;

/// <summary>A group of ArtMeshes the user made.</summary>
public sealed record ArtMeshGroup
{
    /// <summary>Gets its id.</summary>
    [JsonPropertyName("groupID")]
    public string GroupId { get; init; } = string.Empty;

    /// <summary>Gets its name. Several groups can have the same.</summary>
    public string GroupName { get; init; } = string.Empty;

    /// <summary>Gets the ids of its ArtMeshes.</summary>
    public IReadOnlyList<string> ArtMeshNames { get; init; } = [];
}
