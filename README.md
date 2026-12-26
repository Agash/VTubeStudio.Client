# VTubeStudio.Client

[![NuGet](https://img.shields.io/nuget/v/VTubeStudio.Client.svg)](https://www.nuget.org/packages/VTubeStudio.Client/)
[![NuGet downloads](https://img.shields.io/nuget/dt/VTubeStudio.Client.svg)](https://www.nuget.org/packages/VTubeStudio.Client/)
[![Build](https://github.com/Agash/VTubeStudio.Client/actions/workflows/build.yml/badge.svg)](https://github.com/Agash/VTubeStudio.Client/actions/workflows/build.yml)
[![License](https://img.shields.io/github/license/Agash/VTubeStudio.Client.svg)](LICENSE.txt)

A .NET client for the [plugin API of VTube Studio](https://github.com/DenchiSoft/VTubeStudio). It has every request and
event of the documentation, typed, and finds running VTube Studios in the local network. It works with Native AOT and
trimming, and runs on .NET 10 and .NET 11.

```bash
dotnet add package VTubeStudio.Client
```

## Connect and sign in

The user turns the plugin API on in VTube Studio's settings and allows each plugin once. `SignInAsync` returns the token
to keep; with it, VTube Studio does not ask again.

```csharp
using VTubeStudio.Client;
using VTubeStudio.Client.Events;
using VTubeStudio.Client.Messages;

await using VTubeStudioClient vts = new(new() { PluginName = "My Plugin", PluginDeveloper = "Me" });
await vts.ConnectAsync();

string? kept = File.Exists("token.txt") ? File.ReadAllText("token.txt") : null;
string token = await vts.SignInAsync(kept);
File.WriteAllText("token.txt", token);

foreach (Hotkey hotkey in await vts.GetHotkeysAsync())
{
    Console.WriteLine($"{hotkey.Name}: {hotkey.Type}");
}

await vts.TriggerHotkeyAsync("My hotkey");
```

VTube Studio usually listens on port 8001. When the user chose another, `VTubeStudioDiscovery` finds it:

```csharp
IReadOnlyList<VTubeStudioInstance> running = await new VTubeStudioDiscovery().GetRunningAsync();
Uri? endpoint = running.FirstOrDefault(instance => instance.IsApiActive)?.Endpoint;
```

## Requests

Every request is a record that knows its answer. Common ones have a short form as a method of the client, all of them go
through `SendAsync`:

```csharp
CurrentModelResponse model = await vts.GetCurrentModelAsync();
Console.WriteLine($"{model.ModelName} is at {model.ModelPosition.PositionX}.");

await vts.SendAsync(new MoveModelRequest { Duration = TimeSpan.FromSeconds(0.5), PositionX = 0.25 });

await vts.SendAsync(
    new ItemLoadRequest { FileName = "akari_fly (@walfieee)", UnloadWhenPluginDisconnects = true }
);
```

What `null` stands for is on each property: mostly to keep things as they are.

VTube Studio holds a tracking parameter for about a second after its value was sent, so send it again and again:

```csharp
await vts.InjectParametersAsync([new() { Id = "FaceAngleX", Value = 12.3 }]);
```

## Visual effects

Every setting has a name, its limits and its default:

```csharp
using System.Drawing;
using VTubeStudio.Client.Effects;

await vts.SetVisualEffectsAsync(
    [BloomEffect.Strength.To(0.5), BloomEffect.MainColorTint.To(Color.Orange)],
    fadeTime: TimeSpan.FromSeconds(1)
);
await vts.TurnOffVisualEffectsAsync();
```

## Events

A handler is called for each event until its subscription is disposed or the connection ends:

```csharp
await using IAsyncDisposable subscription = await vts.SubscribeAsync<ItemEvent>(item =>
    Console.WriteLine($"{item.ItemFileName}: {item.ItemEventType}")
);
```

`WatchAsync` gives them one after the other instead, and ends with the connection. Some events have a configuration:

```csharp
await foreach (
    HotkeyTriggeredEvent hotkey in vts.WatchAsync(
        new HotkeyTriggeredEventConfig { IgnoreHotkeysTriggeredByApi = true }
    )
)
{
    Console.WriteLine($"The user pressed {hotkey.HotkeyName}.");
}
```

The client does not connect again by itself: `Disconnected` tells when the connection ended. Connect, sign in and
subscribe again then.

## Errors

Every failure is a `VTubeStudioException`. A `VTubeStudioApiException` is a refusal and says why, a
`VTubeStudioDisconnectedException` means that there is no connection.

```csharp
try
{
    await vts.LoadModelAsync("an id");
}
catch (VTubeStudioApiException ex) when (ex.ErrorId is VTubeStudioErrorId.ModelLoadCooldownNotOver)
{
    Console.WriteLine("VTube Studio loads one model every two seconds.");
}
```

## Messages the client does not have

Derive from `VTubeStudioRequest<TSelf, TResponse>` for a request of a newer VTube Studio, and implement
`IVTubeStudioEvent<TSelf>` for an event. Both take their JSON from your own source-generated context.

## Dependency injection

```bash
dotnet add package VTubeStudio.Client.DependencyInjection
```

```csharp
using Microsoft.Extensions.DependencyInjection;
using VTubeStudio.Client.DependencyInjection;

ServiceCollection services = new();
services.AddVTubeStudioClient(options =>
{
    options.PluginName = "My Plugin";
    options.PluginDeveloper = "Me";
});
```

## Sample

[`samples/VTubeStudio.Client.Sample`](samples/VTubeStudio.Client.Sample) finds VTube Studio, lists what it has and prints
its events.

## Contributing

See [CONTRIBUTING.md](.github/CONTRIBUTING.md). The error ids, hotkey actions and visual effects are generated from
[VTube Studio's own files](eng/vtubestudio); `dotnet run eng/generate.cs -- --update` takes over the newest ones.

## License

MIT, see [LICENSE.txt](LICENSE.txt). The files in `eng/vtubestudio` are DenchiSoft's, under
[their MIT license](eng/vtubestudio/LICENSE).
