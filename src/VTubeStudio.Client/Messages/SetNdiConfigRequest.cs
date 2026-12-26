using System.Diagnostics.CodeAnalysis;
using System.Text.Json.Serialization;
using VTubeStudio.Client.Serialization;

namespace VTubeStudio.Client.Messages;

/// <summary>
/// Changes the NDI settings, at most every three seconds. Needs <see cref="PermissionKind.ControlNDISettings"/> in
/// newer versions of VTube Studio.
/// </summary>
public sealed record SetNdiConfigRequest()
    : VTubeStudioRequest<SetNdiConfigRequest, NdiConfigResponse>(
        "NDIConfigRequest",
        VTubeStudioJsonContext.Default.SetNdiConfigRequest,
        VTubeStudioJsonContext.Default.NdiConfigResponse
    )
{
    /// <summary>Gets a value indicating whether VTube Studio sends NDI.</summary>
    public required bool NdiActive { get; init; }

    /// <summary>Gets a value indicating whether it uses NDI 5; otherwise NDI 4.</summary>
    [JsonPropertyName("useNDI5")]
    public required bool UseNdi5 { get; init; }

    /// <summary>Gets a value indicating whether the picture has its own size; otherwise that of the window.</summary>
    public required bool UseCustomResolution { get; init; }

    /// <summary>Gets that width: 256 to 8192, a multiple of 16. -1 for both keeps the size.</summary>
    [JsonPropertyName("customWidthNDI")]
    public int CustomWidth { get; init; } = -1;

    /// <summary>Gets that height: 256 to 8192, a multiple of 8. -1 for both keeps the size.</summary>
    [JsonPropertyName("customHeightNDI")]
    public int CustomHeight { get; init; } = -1;

    [JsonInclude]
    [SuppressMessage("Performance", "CA1822", Justification = "Is a field of the message.")]
    internal bool SetNewConfig => true;
}
