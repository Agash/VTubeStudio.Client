using VTubeStudio.Client.Serialization;

namespace VTubeStudio.Client.Messages;

/// <summary>Asks how VTube Studio runs.</summary>
public sealed record StatisticsRequest()
    : VTubeStudioRequest<StatisticsRequest, StatisticsResponse>(
        "StatisticsRequest",
        VTubeStudioJsonContext.Default.StatisticsRequest,
        VTubeStudioJsonContext.Default.StatisticsResponse
    );
