using VTubeStudio.Client.Serialization;

namespace VTubeStudio.Client.Messages;

/// <summary>Asks the user to choose ArtMeshes of the loaded model.</summary>
public sealed record ArtMeshSelectionRequest()
    : VTubeStudioRequest<ArtMeshSelectionRequest, ArtMeshSelectionResponse>(
        "ArtMeshSelectionRequest",
        VTubeStudioJsonContext.Default.ArtMeshSelectionRequest,
        VTubeStudioJsonContext.Default.ArtMeshSelectionResponse
    )
{
    /// <summary>Gets the text over the list, 4 to 1024 characters, or null for VTube Studio's.</summary>
    public string? TextOverride { get; init; }

    /// <summary>Gets the text behind the ? button, 4 to 1024 characters, or null for VTube Studio's.</summary>
    public string? HelpOverride { get; init; }

    /// <summary>Gets how many the user has to choose. Zero, the default, is any number but none.</summary>
    public int RequestedArtMeshCount { get; init; }

    /// <summary>Gets the ids of those that are chosen to begin with.</summary>
    public IReadOnlyList<string> ActiveArtMeshes { get; init; } = [];

    /// <inheritdoc/>
    protected internal override bool WaitsForUser => true;
}
