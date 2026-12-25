namespace VTubeStudio.Client.Errors;

/// <summary>Raised by a request whose connection closed before VTube Studio answered.</summary>
public sealed class VTubeStudioDisconnectedException : InvalidOperationException
{
    /// <summary>Initialises a new instance with the default message.</summary>
    public VTubeStudioDisconnectedException()
        : base("The connection to VTube Studio closed before it answered.") { }

    /// <summary>Initialises a new instance with the supplied message.</summary>
    /// <param name="message">What happened.</param>
    public VTubeStudioDisconnectedException(string message)
        : base(message) { }

    /// <summary>Initialises a new instance with a message and inner exception.</summary>
    /// <param name="message">What happened.</param>
    /// <param name="innerException">The cause.</param>
    public VTubeStudioDisconnectedException(string message, Exception innerException)
        : base(message, innerException) { }
}
