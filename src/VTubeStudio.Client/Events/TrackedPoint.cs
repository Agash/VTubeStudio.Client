using System.Text.Json.Serialization;
using VTubeStudio.Client.Messages;

namespace VTubeStudio.Client.Events;

/// <summary>Where a followed point is.</summary>
public sealed record TrackedPoint
{
    /// <summary>Gets the id the configuration gave it.</summary>
    [JsonPropertyName("trackingPointID")]
    public string TrackingPointId { get; init; } = string.Empty;

    /// <summary>
    /// Gets a value indicating whether its ArtMesh is visible. The rest counts even when it is not.
    /// </summary>
    public bool ArtMeshVisible { get; init; }

    /// <summary>Gets where it is.</summary>
    public ScenePoint Position { get; init; }

    /// <summary>Gets its rotation in degrees, 0 to 360.</summary>
    public double Rotation { get; init; }

    /// <summary>Gets its size; 2 is the height of the window.</summary>
    public double Size { get; init; }
}
