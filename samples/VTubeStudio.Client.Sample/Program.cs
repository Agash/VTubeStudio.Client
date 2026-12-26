using VTubeStudio.Client;
using VTubeStudio.Client.Events;
using VTubeStudio.Client.Messages;

// VTubeStudio.Client.Sample               lists what the running VTube Studio has, then prints its events
// VTubeStudio.Client.Sample <hotkey>      triggers a hotkey first, by its name or id
// The token is kept in the environment variable VTS_TOKEN; without it VTube Studio asks the user.
using CancellationTokenSource stop = new();
Console.CancelKeyPress += (_, e) =>
{
    e.Cancel = true;
    stop.Cancel();
};

IReadOnlyList<VTubeStudioInstance> running = await new VTubeStudioDiscovery().GetRunningAsync(
    ct: stop.Token
);
VTubeStudioClientOptions options = new()
{
    PluginName = "VTubeStudio.Client Sample",
    PluginDeveloper = "Agash",
};
if (running.FirstOrDefault(instance => instance.IsApiActive) is { } found)
{
    Console.WriteLine($"Found {found.WindowTitle} at {found.Endpoint}.");
    options.Endpoint = found.Endpoint;
}

await using VTubeStudioClient vts = new(options);
try
{
    await vts.ConnectAsync(stop.Token);
    string? kept = Environment.GetEnvironmentVariable("VTS_TOKEN");
    if (string.IsNullOrEmpty(kept))
    {
        Console.WriteLine("Allow the plugin in VTube Studio.");
    }

    string token = await vts.SignInAsync(kept, stop.Token);
    if (!token.Equals(kept, StringComparison.Ordinal))
    {
        Console.WriteLine($"Set VTS_TOKEN to {token} to not be asked again.");
    }

    CurrentModelResponse model = await vts.GetCurrentModelAsync(stop.Token);
    Console.WriteLine(
        model.ModelLoaded ? $"The model is {model.ModelName}." : "No model is loaded."
    );
    Print("Models", (await vts.GetAvailableModelsAsync(stop.Token)).Select(m => m.ModelName));
    Print(
        "Hotkeys",
        (await vts.GetHotkeysAsync(ct: stop.Token)).Select(h => $"{h.Name} ({h.Type})")
    );
    Print("Expressions", (await vts.GetExpressionsAsync(stop.Token)).Select(e => e.Name));
    Print("Items", (await vts.GetItemFilesAsync(stop.Token)).Select(i => i.FileName));
    if (args is [string hotkey])
    {
        await vts.TriggerHotkeyAsync(hotkey, ct: stop.Token);
    }

    _ = await vts.SubscribeAsync<HotkeyTriggeredEvent>(
        e => Console.WriteLine($"Hotkey {e.HotkeyName}: {e.HotkeyAction}"),
        ct: stop.Token
    );
    _ = await vts.SubscribeAsync<ItemEvent>(
        e => Console.WriteLine($"Item {e.ItemFileName}: {e.ItemEventType}"),
        ct: stop.Token
    );
    Console.WriteLine("Ctrl+C stops.");
    await foreach (ModelLoadedEvent e in vts.WatchAsync<ModelLoadedEvent>(ct: stop.Token))
    {
        Console.WriteLine($"{e.ModelName} was {(e.ModelLoaded ? "loaded" : "unloaded")}.");
    }
}
catch (VTubeStudioException ex)
{
    await Console.Error.WriteLineAsync(ex.Message);
    return 1;
}
catch (OperationCanceledException)
{
    // Ctrl+C ends the sample.
}

return 0;

static void Print(string title, IEnumerable<string> names) =>
    Console.WriteLine($"{title}: {string.Join(", ", names)}");
