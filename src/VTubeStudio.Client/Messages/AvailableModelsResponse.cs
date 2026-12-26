namespace VTubeStudio.Client.Messages;

/// <summary>The models that can be loaded.</summary>
public sealed record AvailableModelsResponse
{
    /// <summary>Gets the models.</summary>
    public IReadOnlyList<AvailableModel> AvailableModels { get; init; } = [];
}
