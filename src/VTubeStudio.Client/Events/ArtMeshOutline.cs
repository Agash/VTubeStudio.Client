using System.Text.Json.Serialization;

namespace VTubeStudio.Client.Events;

/// <summary>The outline of an ArtMesh.</summary>
public sealed record ArtMeshOutline
{
    /// <summary>Gets the ArtMesh's id.</summary>
    [JsonPropertyName("artMeshID")]
    public string ArtMeshId { get; init; } = string.Empty;

    /// <summary>Gets a value indicating whether it is visible. The rest counts even when it is not.</summary>
    public bool ArtMeshVisible { get; init; }

    /// <summary>Gets how large it is; the whole window is 4.</summary>
    public double OutlineArea { get; init; }

    /// <summary>Gets a ring for each separate part of it, mostly one.</summary>
    public IReadOnlyList<ArtMeshOutlineRing> OutlinePoints { get; init; } = [];
}
