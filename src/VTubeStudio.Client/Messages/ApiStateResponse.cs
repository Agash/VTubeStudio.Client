namespace VTubeStudio.Client.Messages;

/// <summary>Whether the API is on and this connection signed in.</summary>
public sealed record ApiStateResponse
{
    /// <summary>Gets a value indicating whether the API is on.</summary>
    public bool Active { get; init; }

    /// <summary>Gets the version of VTube Studio.</summary>
    public string VTubeStudioVersion { get; init; } = string.Empty;

    /// <summary>Gets a value indicating whether this connection has signed in.</summary>
    public bool CurrentSessionAuthenticated { get; init; }
}
