namespace VTubeStudio.Client.Messages;

/// <summary>The user allowed the plugin.</summary>
public sealed record AuthenticationTokenResponse
{
    /// <summary>Gets the token to sign in with, now and in the future.</summary>
    public required string AuthenticationToken { get; init; }
}
