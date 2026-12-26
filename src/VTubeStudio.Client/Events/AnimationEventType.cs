namespace VTubeStudio.Client.Events;

/// <summary>What happened in an animation.</summary>
public enum AnimationEventType
{
    /// <summary>A value this version of the library does not know.</summary>
    Unknown,

    /// <summary>It started.</summary>
    Start,

    /// <summary>It ended.</summary>
    End,

    /// <summary>It came to an event its maker put in it.</summary>
    Custom,
}
