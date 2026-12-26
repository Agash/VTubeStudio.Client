using System.Text.Json.Serialization;
using VTubeStudio.Client.Messages;
using VTubeStudio.Client.Serialization;

namespace VTubeStudio.Client.Events;

/// <summary>Configures which hotkeys are told of.</summary>
public sealed record HotkeyTriggeredEventConfig()
    : VTubeStudioEventConfig<HotkeyTriggeredEventConfig, HotkeyTriggeredEvent>(
        VTubeStudioJsonContext.Default.HotkeyTriggeredEventConfig
    )
{
    /// <summary>Gets the only action to tell of, or null for all.</summary>
    public HotkeyAction? OnlyForAction { get; init; }

    /// <summary>Gets a value indicating whether those that plugins trigger are left out.</summary>
    [JsonPropertyName("ignoreHotkeysTriggeredByAPI")]
    public bool IgnoreHotkeysTriggeredByApi { get; init; }
}
