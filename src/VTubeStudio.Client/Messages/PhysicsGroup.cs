using System.Text.Json.Serialization;

namespace VTubeStudio.Client.Messages;

/// <summary>A physics group of a model.</summary>
public sealed record PhysicsGroup
{
    /// <summary>Gets its id.</summary>
    [JsonPropertyName("groupID")]
    public string GroupId { get; init; } = string.Empty;

    /// <summary>Gets its name, empty when it has none.</summary>
    public string GroupName { get; init; } = string.Empty;

    /// <summary>Gets what the model's strength is multiplied with, 0 to 2.</summary>
    public double StrengthMultiplier { get; init; }

    /// <summary>Gets what the model's wind is multiplied with, 0 to 2.</summary>
    public double WindMultiplier { get; init; }
}
