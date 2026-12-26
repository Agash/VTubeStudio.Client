namespace VTubeStudio.Client.Messages;

/// <summary>A parameter and its value.</summary>
public sealed record ParameterInfo
{
    /// <summary>Gets its name.</summary>
    public string Name { get; init; } = string.Empty;

    /// <summary>Gets the name of the plugin that created it, or <c>VTube Studio</c>.</summary>
    public string AddedBy { get; init; } = string.Empty;

    /// <summary>Gets its value.</summary>
    public double Value { get; init; }

    /// <summary>Gets its lowest value.</summary>
    public double Min { get; init; }

    /// <summary>Gets its highest value.</summary>
    public double Max { get; init; }

    /// <summary>Gets its default.</summary>
    public double DefaultValue { get; init; }
}
