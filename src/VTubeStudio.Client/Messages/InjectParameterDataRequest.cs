using VTubeStudio.Client.Serialization;

namespace VTubeStudio.Client.Messages;

/// <summary>
/// Gives tracking parameters values. VTube Studio lets go of a value about a second after it was last sent.
/// </summary>
public sealed record InjectParameterDataRequest()
    : VTubeStudioRequest<InjectParameterDataRequest, EmptyResponse>(
        "InjectParameterDataRequest",
        VTubeStudioJsonContext.Default.InjectParameterDataRequest,
        VTubeStudioJsonContext.Default.EmptyResponse
    )
{
    /// <summary>Gets a value indicating whether VTube Studio takes the face as found.</summary>
    public bool FaceFound { get; init; }

    /// <summary>Gets how the values are applied.</summary>
    public ParameterMode Mode { get; init; }

    /// <summary>Gets the values.</summary>
    public required IReadOnlyList<ParameterValue> ParameterValues { get; init; }
}
