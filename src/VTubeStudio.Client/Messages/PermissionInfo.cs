namespace VTubeStudio.Client.Messages;

/// <summary>A permission and whether this plugin has it.</summary>
public sealed record PermissionInfo
{
    /// <summary>Gets the permission.</summary>
    public PermissionKind Name { get; init; }

    /// <summary>Gets a value indicating whether this plugin has it.</summary>
    public bool Granted { get; init; }
}
