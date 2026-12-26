using VTubeStudio.Client.Serialization;

namespace VTubeStudio.Client.Messages;

/// <summary>Deletes a tracking parameter this plugin has created.</summary>
public sealed record ParameterDeletionRequest()
    : VTubeStudioRequest<ParameterDeletionRequest, ParameterDeletionResponse>(
        "ParameterDeletionRequest",
        VTubeStudioJsonContext.Default.ParameterDeletionRequest,
        VTubeStudioJsonContext.Default.ParameterDeletionResponse
    )
{
    /// <summary>Gets the parameter's name.</summary>
    public required string ParameterName { get; init; }
}
