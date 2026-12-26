using VTubeStudio.Client.Serialization;

namespace VTubeStudio.Client.Messages;

/// <summary>Asks for the names of VTube Studio's folders.</summary>
public sealed record FolderInfoRequest()
    : VTubeStudioRequest<FolderInfoRequest, FolderInfoResponse>(
        "VTSFolderInfoRequest",
        VTubeStudioJsonContext.Default.FolderInfoRequest,
        VTubeStudioJsonContext.Default.FolderInfoResponse
    );
