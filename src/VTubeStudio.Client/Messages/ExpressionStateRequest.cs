using VTubeStudio.Client.Serialization;

namespace VTubeStudio.Client.Messages;

/// <summary>Asks which expressions are on.</summary>
public sealed record ExpressionStateRequest()
    : VTubeStudioRequest<ExpressionStateRequest, ExpressionStateResponse>(
        "ExpressionStateRequest",
        VTubeStudioJsonContext.Default.ExpressionStateRequest,
        VTubeStudioJsonContext.Default.ExpressionStateResponse
    )
{
    /// <summary>
    /// Gets a value indicating whether the answer has the hotkeys and parameters of the expressions.
    /// </summary>
    public bool Details { get; init; }

    /// <summary>Gets the file of the expression to ask about, or null for all.</summary>
    public string? ExpressionFile { get; init; }
}
