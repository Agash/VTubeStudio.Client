namespace VTubeStudio.Client;

/// <summary>VTube Studio refused a request.</summary>
public sealed class VTubeStudioApiException : VTubeStudioException
{
    /// <summary>Initializes a new instance of the <see cref="VTubeStudioApiException"/> class.</summary>
    public VTubeStudioApiException() { }

    /// <summary>Initializes a new instance of the <see cref="VTubeStudioApiException"/> class.</summary>
    /// <param name="message">What went wrong.</param>
    public VTubeStudioApiException(string message)
        : base(message) { }

    /// <summary>Initializes a new instance of the <see cref="VTubeStudioApiException"/> class.</summary>
    /// <param name="message">What went wrong.</param>
    /// <param name="innerException">The cause.</param>
    public VTubeStudioApiException(string message, Exception innerException)
        : base(message, innerException) { }

    /// <summary>Gets why it was refused.</summary>
    public VTubeStudioErrorId ErrorId { get; init; }
}
