using System.Text.Json.Serialization.Metadata;
using VTubeStudio.Client.Serialization;

namespace VTubeStudio.Client.Events;

/// <summary>The visual effects were turned on or off, or a preset was loaded or unloaded.</summary>
public sealed record PostProcessingEvent : IVTubeStudioEvent<PostProcessingEvent>
{
    /// <inheritdoc/>
    static string IVTubeStudioEvent<PostProcessingEvent>.EventName => "PostProcessingEvent";

    /// <inheritdoc/>
    static JsonTypeInfo<PostProcessingEvent> IVTubeStudioEvent<PostProcessingEvent>.JsonTypeInfo =>
        VTubeStudioJsonContext.Default.PostProcessingEvent;

    /// <summary>Gets a value indicating whether they are on.</summary>
    public bool CurrentOnState { get; init; }

    /// <summary>Gets the name of the preset, empty without one.</summary>
    public string CurrentPreset { get; init; } = string.Empty;
}
