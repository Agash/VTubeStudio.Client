using VTubeStudio.Client.Serialization;

namespace VTubeStudio.Client.Messages;

/// <summary>
/// Asks for the NDI settings. Needs <see cref="PermissionKind.ControlNDISettings"/> in newer versions of VTube
/// Studio.
/// </summary>
public sealed record NdiConfigRequest()
    : VTubeStudioRequest<NdiConfigRequest, NdiConfigResponse>(
        "NDIConfigRequest",
        VTubeStudioJsonContext.Default.NdiConfigRequest,
        VTubeStudioJsonContext.Default.NdiConfigResponse
    );
