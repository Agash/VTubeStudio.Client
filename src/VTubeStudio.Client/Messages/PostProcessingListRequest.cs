using System.Text.Json.Serialization;
using VTubeStudio.Client.Effects;
using VTubeStudio.Client.Serialization;

namespace VTubeStudio.Client.Messages;

/// <summary>Asks for the visual effects, their settings and the presets.</summary>
public sealed record PostProcessingListRequest()
    : VTubeStudioRequest<PostProcessingListRequest, PostProcessingListResponse>(
        "PostProcessingListRequest",
        VTubeStudioJsonContext.Default.PostProcessingListRequest,
        VTubeStudioJsonContext.Default.PostProcessingListResponse
    )
{
    /// <summary>
    /// Gets a value indicating whether the answer has the presets. VTube Studio reads them from disk.
    /// </summary>
    public bool FillPostProcessingPresetsArray { get; init; }

    /// <summary>Gets a value indicating whether the answer has the effects, which makes it large.</summary>
    public bool FillPostProcessingEffectsArray { get; init; }

    /// <summary>Gets the effects to list only. None lists them all.</summary>
    [JsonPropertyName("effectIDFilter")]
    public IReadOnlyList<VisualEffect> EffectIdFilter { get; init; } = [];
}
