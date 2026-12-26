using System.Text.Json.Serialization.Metadata;
using VTubeStudio.Client.Serialization;

namespace VTubeStudio.Client.Events;

/// <summary>The user changed the background.</summary>
public sealed record BackgroundChangedEvent : IVTubeStudioEvent<BackgroundChangedEvent>
{
    /// <inheritdoc/>
    static string IVTubeStudioEvent<BackgroundChangedEvent>.EventName => "BackgroundChangedEvent";

    /// <inheritdoc/>
    static JsonTypeInfo<BackgroundChangedEvent> IVTubeStudioEvent<BackgroundChangedEvent>.JsonTypeInfo =>
        VTubeStudioJsonContext.Default.BackgroundChangedEvent;

    /// <summary>Gets its name, usually the file's without its ending.</summary>
    public string BackgroundName { get; init; } = string.Empty;
}
