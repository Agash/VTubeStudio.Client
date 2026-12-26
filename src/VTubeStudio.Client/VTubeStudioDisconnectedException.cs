namespace VTubeStudio.Client;

/// <summary>There is no connection to VTube Studio, or it ended before the answer came.</summary>
public sealed class VTubeStudioDisconnectedException : VTubeStudioException
{
    /// <summary>Initializes a new instance of the <see cref="VTubeStudioDisconnectedException"/> class.</summary>
    public VTubeStudioDisconnectedException() { }

    /// <summary>Initializes a new instance of the <see cref="VTubeStudioDisconnectedException"/> class.</summary>
    /// <param name="message">What went wrong.</param>
    public VTubeStudioDisconnectedException(string message)
        : base(message) { }

    /// <summary>Initializes a new instance of the <see cref="VTubeStudioDisconnectedException"/> class.</summary>
    /// <param name="message">What went wrong.</param>
    /// <param name="innerException">The cause.</param>
    public VTubeStudioDisconnectedException(string message, Exception innerException)
        : base(message, innerException) { }
}
