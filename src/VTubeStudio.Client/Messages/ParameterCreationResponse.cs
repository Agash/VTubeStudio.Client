namespace VTubeStudio.Client.Messages;

/// <summary>The parameter was created.</summary>
public sealed record ParameterCreationResponse
{
    /// <summary>Gets the parameter's name.</summary>
    public string ParameterName { get; init; } = string.Empty;
}
