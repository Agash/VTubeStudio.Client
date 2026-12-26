namespace VTubeStudio.Client;

/// <summary>Where VTube Studio listens, and the plugin to sign in as.</summary>
public sealed class VTubeStudioClientOptions
{
    /// <summary>
    /// Gets or sets the address of the API. The port is in VTube Studio's settings. <see cref="VTubeStudioDiscovery"/>
    /// finds it.
    /// </summary>
    public Uri Endpoint { get; set; } = new("ws://localhost:8001");

    /// <summary>Gets or sets the plugin's name, which the user sees: 3 to 32 characters.</summary>
    public string PluginName { get; set; } = string.Empty;

    /// <summary>Gets or sets the name of the plugin's developer, which the user sees: 3 to 32 characters.</summary>
    public string PluginDeveloper { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the plugin's icon, which the user sees: a PNG or JPG image of 128 x 128 pixels, or null for none.
    /// </summary>
    public ReadOnlyMemory<byte>? PluginIcon { get; set; }

    /// <summary>
    /// Gets or sets how long a request waits for its answer. Requests VTube Studio asks the user about wait as long as the
    /// user takes.
    /// </summary>
    public TimeSpan RequestTimeout { get; set; } = TimeSpan.FromSeconds(10);

    /// <summary>Gets or sets the clock the timeouts run on.</summary>
    public TimeProvider TimeProvider { get; set; } = TimeProvider.System;
}
