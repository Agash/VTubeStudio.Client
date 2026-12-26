using VTubeStudio.Client.Serialization;

namespace VTubeStudio.Client.Messages;

/// <summary>Asks for the models that can be loaded.</summary>
public sealed record AvailableModelsRequest()
    : VTubeStudioRequest<AvailableModelsRequest, AvailableModelsResponse>(
        "AvailableModelsRequest",
        VTubeStudioJsonContext.Default.AvailableModelsRequest,
        VTubeStudioJsonContext.Default.AvailableModelsResponse
    );
