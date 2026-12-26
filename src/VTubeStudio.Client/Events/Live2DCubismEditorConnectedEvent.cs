using System.Text.Json.Serialization.Metadata;
using VTubeStudio.Client.Serialization;

namespace VTubeStudio.Client.Events;

/// <summary>The connection to the Live2D Cubism Editor changed. Comes once after subscribing too.</summary>
public sealed record Live2DCubismEditorConnectedEvent
    : IVTubeStudioEvent<Live2DCubismEditorConnectedEvent>
{
    /// <inheritdoc/>
    static string IVTubeStudioEvent<Live2DCubismEditorConnectedEvent>.EventName =>
        "Live2DCubismEditorConnectedEvent";

    /// <inheritdoc/>
    static JsonTypeInfo<Live2DCubismEditorConnectedEvent> IVTubeStudioEvent<Live2DCubismEditorConnectedEvent>.JsonTypeInfo =>
        VTubeStudioJsonContext.Default.Live2DCubismEditorConnectedEvent;

    /// <summary>Gets a value indicating whether the user has the connection on.</summary>
    public bool TryingToConnect { get; init; }

    /// <summary>Gets a value indicating whether it is connected.</summary>
    public bool Connected { get; init; }

    /// <summary>Gets a value indicating whether the user has VTube Studio send its parameters to it.</summary>
    public bool ShouldSendParameters { get; init; }
}
