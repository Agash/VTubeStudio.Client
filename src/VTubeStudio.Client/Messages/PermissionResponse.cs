namespace VTubeStudio.Client.Messages;

/// <summary>The permissions of this plugin.</summary>
public sealed record PermissionResponse
{
    /// <summary>Gets a value indicating whether the user granted the permission asked for.</summary>
    public bool GrantSuccess { get; init; }

    /// <summary>Gets the permission that was asked for.</summary>
    public PermissionKind RequestedPermission { get; init; }

    /// <summary>Gets every permission VTube Studio has.</summary>
    public IReadOnlyList<PermissionInfo> Permissions { get; init; } = [];
}
