using VTubeStudio.Client.Serialization;

namespace VTubeStudio.Client.Messages;

/// <summary>Asks the user for a permission, or lists the permissions.</summary>
public sealed record PermissionRequest()
    : VTubeStudioRequest<PermissionRequest, PermissionResponse>(
        "PermissionRequest",
        VTubeStudioJsonContext.Default.PermissionRequest,
        VTubeStudioJsonContext.Default.PermissionResponse
    )
{
    /// <summary>Gets the permission to ask for, or null to only list them.</summary>
    public PermissionKind? RequestedPermission { get; init; }

    /// <inheritdoc/>
    protected internal override bool WaitsForUser => RequestedPermission is not null;
}
