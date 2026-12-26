namespace VTubeStudio.Client.Messages;

/// <summary>The item was changed.</summary>
public sealed record ItemAnimationControlResponse
{
    /// <summary>Gets the frame that shows.</summary>
    public int Frame { get; init; }

    /// <summary>Gets a value indicating whether the animation plays.</summary>
    public bool AnimationPlaying { get; init; }
}
