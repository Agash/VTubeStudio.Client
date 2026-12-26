namespace VTubeStudio.Client.Messages;

/// <summary>A value for a tracking parameter.</summary>
public sealed record ParameterValue
{
    /// <summary>Gets the parameter's name.</summary>
    public required string Id { get; init; }

    /// <summary>Gets the value, -1000000 to 1000000.</summary>
    public required double Value { get; init; }

    /// <summary>
    /// Gets how much of the value is mixed with the one from tracking, 0 to 1. Null is 1: only this value.
    /// </summary>
    public double? Weight { get; init; }
}
