using VTubeStudio.Client.Serialization;

namespace VTubeStudio.Client.Events;

/// <summary>Configures which points of models to follow.</summary>
public sealed record ArtMeshTrackingEventConfig()
    : VTubeStudioEventConfig<ArtMeshTrackingEventConfig, ArtMeshTrackingEvent>(
        VTubeStudioJsonContext.Default.ArtMeshTrackingEventConfig
    )
{
    /// <summary>Gets how often a second the event comes, 1 to 60.</summary>
    public required int Frequency { get; init; }

    /// <summary>Gets the points, up to 500. They can be of models that are not loaded.</summary>
    public required IReadOnlyList<TrackingPoint> TrackingPoints { get; init; }
}
