using System.Text.Json.Serialization;
using VTubeStudio.Client.Serialization;

namespace VTubeStudio.Client.Messages;

/// <summary>Loads an item into the scene.</summary>
public sealed record ItemLoadRequest()
    : VTubeStudioRequest<ItemLoadRequest, ItemLoadResponse>(
        "ItemLoadRequest",
        VTubeStudioJsonContext.Default.ItemLoadRequest,
        VTubeStudioJsonContext.Default.ItemLoadResponse
    )
{
    /// <summary>
    /// Gets the item file's name. With <see cref="CustomData"/> any name of 8 to 32 letters, digits and hyphens with
    /// the ending of the image.
    /// </summary>
    public required string FileName { get; init; }

    /// <summary>Gets the horizontal position, -1000 to 1000, or null for the middle.</summary>
    public double? PositionX { get; init; }

    /// <summary>Gets the vertical position, -1000 to 1000, or null for the middle.</summary>
    public double? PositionY { get; init; }

    /// <summary>Gets the size, 0 to 1, or null for the usual one of about 0.33.</summary>
    public double? Size { get; init; }

    /// <summary>Gets the rotation in degrees, or null for none.</summary>
    public double? Rotation { get; init; }

    /// <summary>Gets how long it fades in and out, up to 2 seconds, or null for half a second.</summary>
    [JsonConverter(typeof(SecondsConverter))]
    public TimeSpan? FadeTime { get; init; }

    /// <summary>Gets its place in the order, or null for the first free one.</summary>
    public int? Order { get; init; }

    /// <summary>
    /// Gets a value indicating whether a taken place is an error. Otherwise it takes the next free one.
    /// </summary>
    public bool FailIfOrderTaken { get; init; }

    /// <summary>Gets how much its movement is smoothed, 0 to 1.</summary>
    public double Smoothing { get; init; }

    /// <summary>Gets a value indicating whether it is censored.</summary>
    public bool Censored { get; init; }

    /// <summary>Gets a value indicating whether it is mirrored.</summary>
    public bool Flipped { get; init; }

    /// <summary>Gets a value indicating whether the user cannot move it.</summary>
    public bool Locked { get; init; }

    /// <summary>Gets a value indicating whether it leaves with the connection.</summary>
    public bool UnloadWhenPluginDisconnects { get; init; }

    /// <summary>
    /// Gets a PNG, JPG or GIF image to load instead of an item file: 64 to 2048 pixels wide and high, below 5 MB.
    /// Needs <see cref="PermissionKind.LoadCustomImagesAsItems"/>.
    /// </summary>
    [JsonPropertyName("customDataBase64")]
    public ReadOnlyMemory<byte>? CustomData { get; init; }

    /// <summary>Gets a value indicating whether the user is asked about the image. Null is true.</summary>
    public bool? CustomDataAskUserFirst { get; init; }

    /// <summary>
    /// Gets a value indicating whether the user is not asked again about an image they allowed. Null is true.
    /// </summary>
    public bool? CustomDataSkipAskingUserIfWhitelisted { get; init; }

    /// <summary>Gets how long the user is asked, or null to wait for them.</summary>
    [JsonConverter(typeof(SecondsConverter))]
    public TimeSpan? CustomDataAskTimer { get; init; }

    /// <inheritdoc/>
    protected internal override bool WaitsForUser =>
        CustomData is not null && CustomDataAskUserFirst is not false;
}
