using System.Text.Json.Serialization;
using System.Text.Json.Serialization.Metadata;
using VTubeStudio.Client.Serialization;

namespace VTubeStudio.Client.Events;

/// <summary>An animation started or ended, or came to an event its maker put in it.</summary>
public sealed record ModelAnimationEvent : IVTubeStudioEvent<ModelAnimationEvent>
{
    /// <inheritdoc/>
    static string IVTubeStudioEvent<ModelAnimationEvent>.EventName => "ModelAnimationEvent";

    /// <inheritdoc/>
    static JsonTypeInfo<ModelAnimationEvent> IVTubeStudioEvent<ModelAnimationEvent>.JsonTypeInfo =>
        VTubeStudioJsonContext.Default.ModelAnimationEvent;

    /// <summary>Gets what happened.</summary>
    public AnimationEventType AnimationEventType { get; init; }

    /// <summary>Gets where in the animation it happened.</summary>
    [JsonConverter(typeof(SecondsConverter))]
    public TimeSpan AnimationEventTime { get; init; }

    /// <summary>Gets the text of the event its maker put in it.</summary>
    public string AnimationEventData { get; init; } = string.Empty;

    /// <summary>Gets the animation's file.</summary>
    public string AnimationName { get; init; } = string.Empty;

    /// <summary>Gets how long the animation is.</summary>
    [JsonConverter(typeof(SecondsConverter))]
    public TimeSpan AnimationLength { get; init; }

    /// <summary>Gets a value indicating whether it is an idle animation, which starts over and over.</summary>
    public bool IsIdleAnimation { get; init; }

    /// <summary>Gets the id of its model.</summary>
    [JsonPropertyName("modelID")]
    public string ModelId { get; init; } = string.Empty;

    /// <summary>Gets the name of its model.</summary>
    public string ModelName { get; init; } = string.Empty;

    /// <summary>Gets a value indicating whether the model is a Live2D item.</summary>
    public bool IsLive2DItem { get; init; }
}
