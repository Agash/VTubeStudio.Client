namespace VTubeStudio.Client.Messages;

/// <summary>The parameter was deleted.</summary>
public sealed record ParameterDeletionResponse
{
    /// <summary>Gets the parameter's name.</summary>
    public string ParameterName { get; init; } = string.Empty;
}
