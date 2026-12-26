namespace VTubeStudio.Client.Messages;

/// <summary>The ArtMeshes were tinted.</summary>
public sealed record ColorTintResponse
{
    /// <summary>Gets how many were tinted.</summary>
    public int MatchedArtMeshes { get; init; }
}
