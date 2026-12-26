using System.Text.Json.Serialization;
using VTubeStudio.Client.Messages;

namespace VTubeStudio.Client.Events;

/// <summary>A point of a model to follow.</summary>
public sealed record TrackingPoint
{
    /// <summary>Gets an id for it, up to 128 characters, which no other point has.</summary>
    [JsonPropertyName("trackingPointID")]
    public required string TrackingPointId { get; init; }

    /// <summary>
    /// Gets the point, such as one from a <see cref="ModelClickedEvent"/>. Its size has to be above 0.
    /// </summary>
    public required ArtMeshPoint ArtMeshCoords { get; init; }

    /// <summary>Gets a value indicating whether VTube Studio shows a circle there, to try things out.</summary>
    public bool Visualize { get; init; }
}
