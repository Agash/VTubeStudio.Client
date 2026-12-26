using System.Text.Json.Serialization.Metadata;
using VTubeStudio.Client.Serialization;

namespace VTubeStudio.Client.Events;

/// <summary>The tracker found or lost the face or a hand.</summary>
public sealed record TrackingStatusChangedEvent : IVTubeStudioEvent<TrackingStatusChangedEvent>
{
    /// <inheritdoc/>
    static string IVTubeStudioEvent<TrackingStatusChangedEvent>.EventName =>
        "TrackingStatusChangedEvent";

    /// <inheritdoc/>
    static JsonTypeInfo<TrackingStatusChangedEvent> IVTubeStudioEvent<TrackingStatusChangedEvent>.JsonTypeInfo =>
        VTubeStudioJsonContext.Default.TrackingStatusChangedEvent;

    /// <summary>Gets a value indicating whether it sees the face.</summary>
    public bool FaceFound { get; init; }

    /// <summary>Gets a value indicating whether it sees the left hand.</summary>
    public bool LeftHandFound { get; init; }

    /// <summary>Gets a value indicating whether it sees the right hand.</summary>
    public bool RightHandFound { get; init; }
}
