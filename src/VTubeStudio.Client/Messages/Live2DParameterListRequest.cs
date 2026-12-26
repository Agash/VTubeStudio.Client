using VTubeStudio.Client.Serialization;

namespace VTubeStudio.Client.Messages;

/// <summary>Asks for the Live2D parameters of the loaded model.</summary>
public sealed record Live2DParameterListRequest()
    : VTubeStudioRequest<Live2DParameterListRequest, Live2DParameterListResponse>(
        "Live2DParameterListRequest",
        VTubeStudioJsonContext.Default.Live2DParameterListRequest,
        VTubeStudioJsonContext.Default.Live2DParameterListResponse
    );
