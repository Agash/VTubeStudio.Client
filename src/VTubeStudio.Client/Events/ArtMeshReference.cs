using System.Text.Json.Serialization;

namespace VTubeStudio.Client.Events;

/// <summary>An ArtMesh of a model.</summary>
public sealed record ArtMeshReference
{
    /// <summary>Gets the model's id.</summary>
    [JsonPropertyName("modelID")]
    public required string ModelId { get; init; }

    /// <summary>Gets the ArtMesh's id.</summary>
    [JsonPropertyName("artMeshID")]
    public required string ArtMeshId { get; init; }
}
