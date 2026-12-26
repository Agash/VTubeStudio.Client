using System.Text.Json.Serialization;
using VTubeStudio.Client.Serialization;

namespace VTubeStudio.Client.Messages;

/// <summary>Asks for the hotkeys of a model or a Live2D item.</summary>
public sealed record HotkeysRequest()
    : VTubeStudioRequest<HotkeysRequest, HotkeysResponse>(
        "HotkeysInCurrentModelRequest",
        VTubeStudioJsonContext.Default.HotkeysRequest,
        VTubeStudioJsonContext.Default.HotkeysResponse
    )
{
    /// <summary>Gets the id of the model, or null for the loaded one.</summary>
    [JsonPropertyName("modelID")]
    public string? ModelId { get; init; }

    /// <summary>Gets the file name of a Live2D item to ask about instead of a model.</summary>
    public string? Live2DItemFileName { get; init; }
}
