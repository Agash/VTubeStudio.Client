namespace VTubeStudio.Client.Messages;

/// <summary>How the move of an item starts and ends.</summary>
public enum ItemFadeMode
{
    /// <summary>At the same speed all the way.</summary>
    Linear,

    /// <summary>Starts slowly.</summary>
    EaseIn,

    /// <summary>Ends slowly.</summary>
    EaseOut,

    /// <summary>Starts and ends slowly.</summary>
    EaseBoth,

    /// <summary>Goes too far and comes back.</summary>
    Overshoot,

    /// <summary>Starts and ends fast.</summary>
    Zip,
}
