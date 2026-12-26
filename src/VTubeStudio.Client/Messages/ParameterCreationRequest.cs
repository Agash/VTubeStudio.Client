using VTubeStudio.Client.Serialization;

namespace VTubeStudio.Client.Messages;

/// <summary>Creates a tracking parameter, or changes one this plugin has created. A plugin can have 100.</summary>
public sealed record ParameterCreationRequest()
    : VTubeStudioRequest<ParameterCreationRequest, ParameterCreationResponse>(
        "ParameterCreationRequest",
        VTubeStudioJsonContext.Default.ParameterCreationRequest,
        VTubeStudioJsonContext.Default.ParameterCreationResponse
    )
{
    /// <summary>Gets the parameter's name: 4 to 32 letters and digits.</summary>
    public required string ParameterName { get; init; }

    /// <summary>Gets what it is for, shown to the user. Less than 256 characters.</summary>
    public string? Explanation { get; init; }

    /// <summary>Gets the lowest value a new mapping starts with.</summary>
    public double Min { get; init; }

    /// <summary>Gets the highest value a new mapping starts with.</summary>
    public double Max { get; init; }

    /// <summary>Gets the value it has while nothing is sent.</summary>
    public double DefaultValue { get; init; }
}
