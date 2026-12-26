using VTubeStudio.Client.Serialization;

namespace VTubeStudio.Client.Messages;

/// <summary>Asks for the ArtMeshes of the loaded model.</summary>
public sealed record ArtMeshListRequest()
    : VTubeStudioRequest<ArtMeshListRequest, ArtMeshListResponse>(
        "ArtMeshListRequest",
        VTubeStudioJsonContext.Default.ArtMeshListRequest,
        VTubeStudioJsonContext.Default.ArtMeshListResponse
    );
