namespace VTubeStudio.Client.Messages;

/// <summary>Whether the tracker sees a face.</summary>
public sealed record FaceFoundResponse
{
    /// <summary>Gets a value indicating whether the tracker sees a face.</summary>
    public bool Found { get; init; }
}
