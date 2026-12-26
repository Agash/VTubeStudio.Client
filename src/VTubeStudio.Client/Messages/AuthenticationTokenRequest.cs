using VTubeStudio.Client.Serialization;

namespace VTubeStudio.Client.Messages;

/// <summary>Asks the user to allow the plugin.</summary>
public sealed record AuthenticationTokenRequest()
    : VTubeStudioRequest<AuthenticationTokenRequest, AuthenticationTokenResponse>(
        "AuthenticationTokenRequest",
        VTubeStudioJsonContext.Default.AuthenticationTokenRequest,
        VTubeStudioJsonContext.Default.AuthenticationTokenResponse
    )
{
    /// <summary>Gets the plugin's name, 3 to 32 characters.</summary>
    public required string PluginName { get; init; }

    /// <summary>Gets the name of the plugin's developer, 3 to 32 characters.</summary>
    public required string PluginDeveloper { get; init; }

    /// <summary>Gets the icon the question shows: a PNG or JPG image of 128 x 128 pixels.</summary>
    public ReadOnlyMemory<byte>? PluginIcon { get; init; }

    /// <inheritdoc/>
    protected internal override bool WaitsForUser => true;
}
