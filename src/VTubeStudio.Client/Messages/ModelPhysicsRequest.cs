using VTubeStudio.Client.Serialization;

namespace VTubeStudio.Client.Messages;

/// <summary>Asks for the physics settings of the loaded model.</summary>
public sealed record ModelPhysicsRequest()
    : VTubeStudioRequest<ModelPhysicsRequest, ModelPhysicsResponse>(
        "GetCurrentModelPhysicsRequest",
        VTubeStudioJsonContext.Default.ModelPhysicsRequest,
        VTubeStudioJsonContext.Default.ModelPhysicsResponse
    );
