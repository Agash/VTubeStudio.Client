namespace VTubeStudio.Client.Effects;

/// <summary>A setting of a visual effect. <c>To</c> gives the value to send for it.</summary>
public closed record EffectSetting
{
    private protected EffectSetting(VisualEffect effect, string id)
    {
        Effect = effect;
        Id = id;
    }

    /// <summary>Gets the effect.</summary>
    public VisualEffect Effect { get; }

    /// <summary>Gets the id VTube Studio knows the setting by.</summary>
    public string Id { get; }

    private protected EffectValue Value(string value) =>
        new() { ConfigId = Id, ConfigValue = value };
}
