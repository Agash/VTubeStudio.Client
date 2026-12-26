using System.Text.Json.Serialization;

namespace VTubeStudio.Client.Messages;

/// <summary>An ArtMesh at a position.</summary>
public sealed record ArtMeshHit
{
    /// <summary>Gets its place in the stack; 0 is the topmost.</summary>
    [JsonPropertyName("artMeshOrder")]
    public int Order { get; init; }

    /// <summary>Gets a value indicating whether it is masked.</summary>
    public bool IsMasked { get; init; }

    /// <summary>Gets the point on it, which an item can be pinned to.</summary>
    [JsonPropertyName("hitInfo")]
    public ArtMeshPoint Point { get; init; } = new();
}
