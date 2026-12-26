namespace VTubeStudio.Client.Messages;

/// <summary>A hotkey that uses an expression.</summary>
public sealed record ExpressionHotkey
{
    /// <summary>Gets its name.</summary>
    public string Name { get; init; } = string.Empty;

    /// <summary>Gets its id.</summary>
    public string Id { get; init; } = string.Empty;
}
