using System.Text.Json.Serialization;
using VTubeStudio.Client.Serialization;

namespace VTubeStudio.Client.Messages;

/// <summary>Triggers a hotkey.</summary>
public sealed record HotkeyTriggerRequest()
    : VTubeStudioRequest<HotkeyTriggerRequest, HotkeyTriggerResponse>(
        "HotkeyTriggerRequest",
        VTubeStudioJsonContext.Default.HotkeyTriggerRequest,
        VTubeStudioJsonContext.Default.HotkeyTriggerResponse
    )
{
    /// <summary>Gets the hotkey's id or name. The first of several with the same name is triggered.</summary>
    [JsonPropertyName("hotkeyID")]
    public required string HotkeyId { get; init; }

    /// <summary>Gets the id of a loaded Live2D item to trigger it in, or null for the model.</summary>
    [JsonPropertyName("itemInstanceID")]
    public string? ItemInstanceId { get; init; }
}
