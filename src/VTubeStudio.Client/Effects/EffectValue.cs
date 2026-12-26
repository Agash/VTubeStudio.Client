using System.Text.Json.Serialization;

namespace VTubeStudio.Client.Effects;

/// <summary>A value for a setting of a visual effect. The settings make it: <c>BloomEffect.Strength.To(0.5)</c>.</summary>
public sealed record EffectValue
{
    /// <summary>Gets the id of the setting.</summary>
    [JsonPropertyName("configID")]
    public required string ConfigId { get; init; }

    /// <summary>Gets the value as VTube Studio reads it.</summary>
    public required string ConfigValue { get; init; }
}
