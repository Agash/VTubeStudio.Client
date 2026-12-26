namespace VTubeStudio.Client.Messages;

/// <summary>What a plugin needs the user's permission for, on top of being allowed at all.</summary>
public enum PermissionKind
{
    /// <summary>A value this version of the library does not know.</summary>
    Unknown,

    /// <summary>
    /// Loading images that are not among the user's item files, with <see cref="ItemLoadRequest.CustomData"/>.
    /// </summary>
    LoadCustomImagesAsItems,

    /// <summary>Reading and changing the NDI settings.</summary>
    ControlNDISettings,
}
