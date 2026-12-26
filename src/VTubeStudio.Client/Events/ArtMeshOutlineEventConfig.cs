using VTubeStudio.Client.Serialization;

namespace VTubeStudio.Client.Events;

/// <summary>Configures which ArtMeshes to follow.</summary>
public sealed record ArtMeshOutlineEventConfig()
    : VTubeStudioEventConfig<ArtMeshOutlineEventConfig, ArtMeshOutlineEvent>(
        VTubeStudioJsonContext.Default.ArtMeshOutlineEventConfig
    )
{
    /// <summary>Gets how often a second the event comes, 1 to 30.</summary>
    public required int Frequency { get; init; }

    /// <summary>Gets the ArtMeshes, up to 100. They can be of models that are not loaded.</summary>
    public required IReadOnlyList<ArtMeshReference> ArtMeshes { get; init; }
}
