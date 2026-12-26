using System.Text.Json.Serialization;

namespace VTubeStudio.Client.Messages;

/// <summary>The hotkey was triggered.</summary>
public sealed record HotkeyTriggerResponse
{
    /// <summary>Gets the hotkey's id.</summary>
    [JsonPropertyName("hotkeyID")]
    public string HotkeyId { get; init; } = string.Empty;
}
