using System.Text.Json.Serialization;
using VTubeStudio.Client.Effects;

namespace VTubeStudio.Client.Messages;

/// <summary>A visual effect and its settings.</summary>
public sealed record PostProcessingEffect
{
    /// <summary>Gets the id preset files use.</summary>
    [JsonPropertyName("internalID")]
    public string InternalId { get; init; } = string.Empty;

    /// <summary>Gets the effect.</summary>
    [JsonPropertyName("enumID")]
    public VisualEffect Effect { get; init; }

    /// <summary>Gets VTube Studio's description of it.</summary>
    public string Explanation { get; init; } = string.Empty;

    /// <summary>Gets a value indicating whether it is on.</summary>
    public bool EffectIsActive { get; init; }

    /// <summary>Gets a value indicating whether it is experimental, which the user has to allow.</summary>
    public bool EffectIsRestricted { get; init; }

    /// <summary>Gets its settings.</summary>
    public IReadOnlyList<PostProcessingSetting> ConfigEntries { get; init; } = [];
}
