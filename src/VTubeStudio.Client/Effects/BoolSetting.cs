namespace VTubeStudio.Client.Effects;

/// <summary>A setting that is on or off.</summary>
public sealed record BoolSetting : EffectSetting
{
    internal BoolSetting(VisualEffect effect, string id, bool initial)
        : base(effect, id) => Default = initial;

    /// <summary>Gets a value indicating whether it is on by default.</summary>
    public bool Default { get; }

    /// <summary>Turns the setting on or off.</summary>
    /// <param name="isOn">Whether it is on.</param>
    /// <returns>What to send.</returns>
    public EffectValue To(bool isOn) => Value(isOn ? "true" : "false");
}
