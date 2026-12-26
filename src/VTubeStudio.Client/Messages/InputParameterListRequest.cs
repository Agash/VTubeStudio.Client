using VTubeStudio.Client.Serialization;

namespace VTubeStudio.Client.Messages;

/// <summary>Asks for the tracking parameters. The answer is large: do not ask for it with every frame.</summary>
public sealed record InputParameterListRequest()
    : VTubeStudioRequest<InputParameterListRequest, InputParameterListResponse>(
        "InputParameterListRequest",
        VTubeStudioJsonContext.Default.InputParameterListRequest,
        VTubeStudioJsonContext.Default.InputParameterListResponse
    );
