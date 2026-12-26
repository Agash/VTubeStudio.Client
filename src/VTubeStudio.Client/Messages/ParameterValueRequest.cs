using VTubeStudio.Client.Serialization;

namespace VTubeStudio.Client.Messages;

/// <summary>Asks for one tracking parameter.</summary>
public sealed record ParameterValueRequest()
    : VTubeStudioRequest<ParameterValueRequest, ParameterInfo>(
        "ParameterValueRequest",
        VTubeStudioJsonContext.Default.ParameterValueRequest,
        VTubeStudioJsonContext.Default.ParameterInfo
    )
{
    /// <summary>Gets the parameter's name.</summary>
    public required string Name { get; init; }
}
