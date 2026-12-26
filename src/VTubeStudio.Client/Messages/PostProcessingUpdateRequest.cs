using System.Text.Json.Serialization;
using VTubeStudio.Client.Effects;
using VTubeStudio.Client.Serialization;

namespace VTubeStudio.Client.Messages;

/// <summary>
/// Turns the visual effects on or off, and sets a preset, single values or random ones. Not meant for every frame:
/// use <see cref="FadeTime"/>.
/// </summary>
public sealed record PostProcessingUpdateRequest()
    : VTubeStudioRequest<PostProcessingUpdateRequest, PostProcessingUpdateResponse>(
        "PostProcessingUpdateRequest",
        VTubeStudioJsonContext.Default.PostProcessingUpdateRequest,
        VTubeStudioJsonContext.Default.PostProcessingUpdateResponse
    )
{
    /// <summary>Gets a value indicating whether the visual effects are on.</summary>
    public required bool PostProcessingOn { get; init; }

    /// <summary>Gets the name of the preset to set, or null. It cannot be combined with values.</summary>
    public string? PresetToSet { get; init; }

    /// <summary>Gets how long the change takes, up to 2 seconds. Zero, the default, changes at once.</summary>
    [JsonConverter(typeof(SecondsConverter))]
    [JsonPropertyName("postProcessingFadeTime")]
    public TimeSpan FadeTime { get; init; }

    /// <summary>
    /// Gets a value indicating whether the values that are not in the request go back to their defaults, which turns
    /// their effects off.
    /// </summary>
    public bool SetAllOtherValuesToDefault { get; init; }

    /// <summary>
    /// Gets a value indicating whether the request may use the experimental effects, which the user has to allow too.
    /// </summary>
    public bool UsingRestrictedEffects { get; init; }

    /// <summary>
    /// Gets how wild random values are, 0 to 1, or null for no random values. They replace the preset and the values.
    /// </summary>
    public double? RandomizeAllChaosLevel { get; init; }

    /// <summary>Gets the values to set, such as <c>BloomEffect.Strength.To(0.5)</c>.</summary>
    public IReadOnlyList<EffectValue> PostProcessingValues { get; init; } = [];

    [JsonInclude]
    internal bool SetPostProcessingPreset => PresetToSet is not null;

    [JsonInclude]
    internal bool SetPostProcessingValues => PostProcessingValues.Count > 0;

    [JsonInclude]
    internal bool RandomizeAll => RandomizeAllChaosLevel is not null;
}
