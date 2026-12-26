using VTubeStudio.Client.Serialization;

namespace VTubeStudio.Client.Messages;

/// <summary>Asks whether the tracker sees a face.</summary>
public sealed record FaceFoundRequest()
    : VTubeStudioRequest<FaceFoundRequest, FaceFoundResponse>(
        "FaceFoundRequest",
        VTubeStudioJsonContext.Default.FaceFoundRequest,
        VTubeStudioJsonContext.Default.FaceFoundResponse
    );
