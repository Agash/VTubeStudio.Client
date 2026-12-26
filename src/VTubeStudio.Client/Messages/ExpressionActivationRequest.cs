using System.Text.Json.Serialization;
using VTubeStudio.Client.Serialization;

namespace VTubeStudio.Client.Messages;

/// <summary>Turns an expression on or off.</summary>
public sealed record ExpressionActivationRequest()
    : VTubeStudioRequest<ExpressionActivationRequest, EmptyResponse>(
        "ExpressionActivationRequest",
        VTubeStudioJsonContext.Default.ExpressionActivationRequest,
        VTubeStudioJsonContext.Default.EmptyResponse
    )
{
    /// <summary>Gets the expression's file.</summary>
    public required string ExpressionFile { get; init; }

    /// <summary>Gets a value indicating whether to turn it on or off.</summary>
    public required bool Active { get; init; }

    /// <summary>
    /// Gets how long it fades in, up to 2 seconds, or null for a quarter of a second. It fades out in the same time.
    /// </summary>
    [JsonConverter(typeof(SecondsConverter))]
    public TimeSpan? FadeTime { get; init; }
}
