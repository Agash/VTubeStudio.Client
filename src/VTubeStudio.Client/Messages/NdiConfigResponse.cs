using System.Text.Json.Serialization;

namespace VTubeStudio.Client.Messages;

/// <summary>The NDI settings.</summary>
public sealed record NdiConfigResponse
{
    /// <summary>Gets a value indicating whether VTube Studio sends NDI.</summary>
    public bool NdiActive { get; init; }

    /// <summary>Gets a value indicating whether it uses NDI 5; otherwise NDI 4.</summary>
    [JsonPropertyName("useNDI5")]
    public bool UseNdi5 { get; init; }

    /// <summary>Gets a value indicating whether the picture has its own size; otherwise that of the window.</summary>
    public bool UseCustomResolution { get; init; }

    /// <summary>Gets that width.</summary>
    [JsonPropertyName("customWidthNDI")]
    public int CustomWidth { get; init; }

    /// <summary>Gets that height.</summary>
    [JsonPropertyName("customHeightNDI")]
    public int CustomHeight { get; init; }
}
