namespace VTubeStudio.Client.Messages;

/// <summary>A place between the layers of the model.</summary>
public sealed record ItemLayer
{
    internal const string ArtMesh = "UseArtMeshID";

    private ItemLayer(string kind, string value)
    {
        Kind = kind;
        Value = value;
    }

    /// <summary>Gets the place in front of the whole model.</summary>
    public static ItemLayer FullyInFront { get; } = new("UseSpecialID", nameof(FullyInFront));

    /// <summary>Gets the place behind the whole model.</summary>
    public static ItemLayer FullyInBack { get; } = new("UseSpecialID", nameof(FullyInBack));

    internal string Kind { get; }

    internal string Value { get; }

    /// <summary>Gets the place at an ArtMesh of the model.</summary>
    /// <param name="artMeshId">The ArtMesh's id. It can be one of a model that is not loaded.</param>
    /// <returns>The place.</returns>
    public static ItemLayer At(string artMeshId)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(artMeshId);
        return new(ArtMesh, artMeshId);
    }
}
