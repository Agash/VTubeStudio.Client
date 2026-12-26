using VTubeStudio.Client.Serialization;

namespace VTubeStudio.Client.Messages;

/// <summary>Tints ArtMeshes of the loaded model. The tint ends with the connection.</summary>
public sealed record ColorTintRequest()
    : VTubeStudioRequest<ColorTintRequest, ColorTintResponse>(
        "ColorTintRequest",
        VTubeStudioJsonContext.Default.ColorTintRequest,
        VTubeStudioJsonContext.Default.ColorTintResponse
    )
{
    /// <summary>Gets the tint.</summary>
    public required ColorTint ColorTint { get; init; }

    /// <summary>Gets which ArtMeshes to tint.</summary>
    public required ArtMeshMatcher ArtMeshMatcher { get; init; }
}
