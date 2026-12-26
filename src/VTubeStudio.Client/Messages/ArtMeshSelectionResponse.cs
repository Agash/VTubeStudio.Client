namespace VTubeStudio.Client.Messages;

/// <summary>What the user chose.</summary>
public sealed record ArtMeshSelectionResponse
{
    /// <summary>Gets a value indicating whether the user confirmed the choice.</summary>
    public bool Success { get; init; }

    /// <summary>Gets the ids of the ArtMeshes that are chosen.</summary>
    public IReadOnlyList<string> ActiveArtMeshes { get; init; } = [];

    /// <summary>Gets the ids of the others.</summary>
    public IReadOnlyList<string> InactiveArtMeshes { get; init; } = [];
}
