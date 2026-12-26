using VTubeStudio.Client.Serialization;

namespace VTubeStudio.Client.Messages;

/// <summary>Signs this connection in.</summary>
public sealed record AuthenticationRequest()
    : VTubeStudioRequest<AuthenticationRequest, AuthenticationResponse>(
        "AuthenticationRequest",
        VTubeStudioJsonContext.Default.AuthenticationRequest,
        VTubeStudioJsonContext.Default.AuthenticationResponse
    )
{
    /// <summary>Gets the plugin's name, as the token was requested with.</summary>
    public required string PluginName { get; init; }

    /// <summary>Gets the developer's name, as the token was requested with.</summary>
    public required string PluginDeveloper { get; init; }

    /// <summary>Gets the token the user allowed.</summary>
    public required string AuthenticationToken { get; init; }
}
