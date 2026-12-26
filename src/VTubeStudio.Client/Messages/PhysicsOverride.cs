using System.Text.Json.Serialization;
using VTubeStudio.Client.Serialization;

namespace VTubeStudio.Client.Messages;

/// <summary>Overrides a strength or a wind for a while.</summary>
public sealed record PhysicsOverride
{
    /// <summary>Gets the id of the physics group, or null for the whole model.</summary>
    [JsonPropertyName("id")]
    public string? GroupId { get; init; }

    /// <summary>Gets the value: 0 to 100 for the whole model, and a multiplier from 0 to 2 for a group.</summary>
    public required double Value { get; init; }

    /// <summary>Gets how long it lasts: half a second to 5 seconds. Send it again to go on.</summary>
    [JsonConverter(typeof(SecondsConverter))]
    [JsonPropertyName("overrideSeconds")]
    public TimeSpan Duration { get; init; } = TimeSpan.FromSeconds(5);

    [JsonInclude]
    internal bool SetBaseValue => GroupId is null;
}
