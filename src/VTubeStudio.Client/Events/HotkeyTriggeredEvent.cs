using System.Text.Json.Serialization;
using System.Text.Json.Serialization.Metadata;
using VTubeStudio.Client.Messages;
using VTubeStudio.Client.Serialization;

namespace VTubeStudio.Client.Events;

/// <summary>A hotkey was triggered.</summary>
public sealed record HotkeyTriggeredEvent : IVTubeStudioEvent<HotkeyTriggeredEvent>
{
    /// <inheritdoc/>
    static string IVTubeStudioEvent<HotkeyTriggeredEvent>.EventName => "HotkeyTriggeredEvent";

    /// <inheritdoc/>
    static JsonTypeInfo<HotkeyTriggeredEvent> IVTubeStudioEvent<HotkeyTriggeredEvent>.JsonTypeInfo =>
        VTubeStudioJsonContext.Default.HotkeyTriggeredEvent;

    /// <summary>Gets its id.</summary>
    [JsonPropertyName("hotkeyID")]
    public string HotkeyId { get; init; } = string.Empty;

    /// <summary>Gets its name.</summary>
    public string HotkeyName { get; init; } = string.Empty;

    /// <summary>Gets what it does.</summary>
    public HotkeyAction HotkeyAction { get; init; }

    /// <summary>Gets the file it uses.</summary>
    public string HotkeyFile { get; init; } = string.Empty;

    /// <summary>Gets a value indicating whether a plugin triggered it; otherwise the user did.</summary>
    [JsonPropertyName("hotkeyTriggeredByAPI")]
    public bool HotkeyTriggeredByApi { get; init; }

    /// <summary>Gets the id of its model.</summary>
    [JsonPropertyName("modelID")]
    public string ModelId { get; init; } = string.Empty;

    /// <summary>Gets the name of its model.</summary>
    public string ModelName { get; init; } = string.Empty;

    /// <summary>Gets a value indicating whether the model is a Live2D item.</summary>
    public bool IsLive2DItem { get; init; }
}
