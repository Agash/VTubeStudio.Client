using VTubeStudio.Client.Serialization;

namespace VTubeStudio.Client.Messages;

/// <summary>Asks for the scene lighting, which tints the model with the colours of a screen or window.</summary>
public sealed record SceneLightingRequest()
    : VTubeStudioRequest<SceneLightingRequest, SceneLightingResponse>(
        "SceneColorOverlayInfoRequest",
        VTubeStudioJsonContext.Default.SceneLightingRequest,
        VTubeStudioJsonContext.Default.SceneLightingResponse
    );
