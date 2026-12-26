using VTubeStudio.Client.Serialization;

namespace VTubeStudio.Client.Messages;

/// <summary>Asks about the loaded model.</summary>
public sealed record CurrentModelRequest()
    : VTubeStudioRequest<CurrentModelRequest, CurrentModelResponse>(
        "CurrentModelRequest",
        VTubeStudioJsonContext.Default.CurrentModelRequest,
        VTubeStudioJsonContext.Default.CurrentModelResponse
    );
