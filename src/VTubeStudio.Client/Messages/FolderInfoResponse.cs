namespace VTubeStudio.Client.Messages;

/// <summary>The names of VTube Studio's folders, which are in its <c>StreamingAssets</c> folder.</summary>
public sealed record FolderInfoResponse
{
    /// <summary>Gets the folder of the models.</summary>
    public string Models { get; init; } = string.Empty;

    /// <summary>Gets the folder of the backgrounds.</summary>
    public string Backgrounds { get; init; } = string.Empty;

    /// <summary>Gets the folder of the items.</summary>
    public string Items { get; init; } = string.Empty;

    /// <summary>Gets the folder of the settings.</summary>
    public string Config { get; init; } = string.Empty;

    /// <summary>Gets the folder of the logs.</summary>
    public string Logs { get; init; } = string.Empty;

    /// <summary>Gets the folder of the backups.</summary>
    public string Backup { get; init; } = string.Empty;
}
