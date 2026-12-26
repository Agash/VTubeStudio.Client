namespace VTubeStudio.Client.Messages;

/// <summary>Whether the sign-in worked.</summary>
public sealed record AuthenticationResponse
{
    /// <summary>
    /// Gets a value indicating whether the connection is signed in. False when the user took the permission back.
    /// </summary>
    public bool Authenticated { get; init; }

    /// <summary>Gets VTube Studio's explanation.</summary>
    public string Reason { get; init; } = string.Empty;
}
