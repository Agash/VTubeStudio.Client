namespace VTubeStudio.Client;

/// <summary>VTube Studio could not be reached, did not answer in time, or answered in an unknown form.</summary>
public class VTubeStudioException : Exception
{
    /// <summary>Initializes a new instance of the <see cref="VTubeStudioException"/> class.</summary>
    public VTubeStudioException() { }

    /// <summary>Initializes a new instance of the <see cref="VTubeStudioException"/> class.</summary>
    /// <param name="message">What went wrong.</param>
    public VTubeStudioException(string message)
        : base(message) { }

    /// <summary>Initializes a new instance of the <see cref="VTubeStudioException"/> class.</summary>
    /// <param name="message">What went wrong.</param>
    /// <param name="innerException">The cause.</param>
    public VTubeStudioException(string message, Exception innerException)
        : base(message, innerException) { }

    /// <summary>Gets the name of the request that failed, or null when it was none.</summary>
    public string? Request { get; init; }
}
