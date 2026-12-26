using System.Text.Json.Serialization;
using VTubeStudio.Client.Serialization;

namespace VTubeStudio.Client.Messages;

/// <summary>
/// Loads a model. VTube Studio accepts one every two seconds, and none while the user has a settings window open.
/// </summary>
public sealed record ModelLoadRequest()
    : VTubeStudioRequest<ModelLoadRequest, ModelLoadResponse>(
        "ModelLoadRequest",
        VTubeStudioJsonContext.Default.ModelLoadRequest,
        VTubeStudioJsonContext.Default.ModelLoadResponse
    )
{
    /// <summary>Gets the model's id, or an empty text to unload the loaded one.</summary>
    [JsonPropertyName("modelID")]
    public required string ModelId { get; init; }
}
