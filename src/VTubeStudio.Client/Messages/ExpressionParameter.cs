namespace VTubeStudio.Client.Messages;

/// <summary>A Live2D parameter that an expression changes.</summary>
public sealed record ExpressionParameter
{
    /// <summary>Gets the parameter's id.</summary>
    public string Name { get; init; } = string.Empty;

    /// <summary>Gets the value the expression gives it.</summary>
    public double Value { get; init; }
}
