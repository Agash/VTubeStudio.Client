using VTubeStudio.Client.Serialization;

namespace VTubeStudio.Client.Messages;

/// <summary>
/// Overrides the physics settings of the loaded model for a while. Only one plugin can do that at a time, and only
/// while the user has physics on.
/// </summary>
public sealed record SetModelPhysicsRequest()
    : VTubeStudioRequest<SetModelPhysicsRequest, EmptyResponse>(
        "SetCurrentModelPhysicsRequest",
        VTubeStudioJsonContext.Default.SetModelPhysicsRequest,
        VTubeStudioJsonContext.Default.EmptyResponse
    )
{
    /// <summary>Gets the changes of the strength.</summary>
    public IReadOnlyList<PhysicsOverride> StrengthOverrides { get; init; } = [];

    /// <summary>Gets the changes of the wind.</summary>
    public IReadOnlyList<PhysicsOverride> WindOverrides { get; init; } = [];
}
