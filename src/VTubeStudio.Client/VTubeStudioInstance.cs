namespace VTubeStudio.Client;

/// <summary>A running VTube Studio in the local network.</summary>
public sealed record VTubeStudioInstance
{
    /// <summary>Gets its id, which is another one every time it starts.</summary>
    public required string InstanceId { get; init; }

    /// <summary>Gets the title of its window.</summary>
    public required string WindowTitle { get; init; }

    /// <summary>Gets a value indicating whether its plugin API is on.</summary>
    public required bool IsApiActive { get; init; }

    /// <summary>Gets the address of its plugin API, for <see cref="VTubeStudioClientOptions.Endpoint"/>.</summary>
    public required Uri Endpoint { get; init; }
}
