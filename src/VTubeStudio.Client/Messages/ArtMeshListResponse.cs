namespace VTubeStudio.Client.Messages;

/// <summary>The ArtMeshes of the loaded model.</summary>
public sealed record ArtMeshListResponse
{
    /// <summary>Gets a value indicating whether a model is loaded. Everything else is empty without one.</summary>
    public bool ModelLoaded { get; init; }

    /// <summary>Gets the ids of the ArtMeshes.</summary>
    public IReadOnlyList<string> ArtMeshNames { get; init; } = [];

    /// <summary>Gets the tags the model's maker gave them.</summary>
    public IReadOnlyList<string> ArtMeshTags { get; init; } = [];

    /// <summary>Gets the groups the user made of them.</summary>
    public IReadOnlyList<ArtMeshGroup> ArtMeshGroups { get; init; } = [];
}
