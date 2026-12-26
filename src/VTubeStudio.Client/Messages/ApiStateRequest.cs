using VTubeStudio.Client.Serialization;

namespace VTubeStudio.Client.Messages;

/// <summary>Asks whether the API is on and this connection signed in. Needs no sign-in.</summary>
public sealed record ApiStateRequest()
    : VTubeStudioRequest<ApiStateRequest, ApiStateResponse>(
        "APIStateRequest",
        VTubeStudioJsonContext.Default.ApiStateRequest,
        VTubeStudioJsonContext.Default.ApiStateResponse
    );
