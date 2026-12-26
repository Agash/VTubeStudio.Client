using System.Net;
using System.Net.Sockets;
using System.Runtime.CompilerServices;
using System.Text.Json;
using VTubeStudio.Client.Internal;
using VTubeStudio.Client.Serialization;

namespace VTubeStudio.Client;

/// <summary>
/// Finds running VTube Studios in the local network, also those whose plugin API is off. Each says every two seconds
/// that it is there.
/// </summary>
/// <param name="timeProvider">The clock.</param>
/// <param name="port">The UDP port VTube Studio sends to.</param>
public sealed class VTubeStudioDiscovery(
    TimeProvider? timeProvider = null,
    int port = VTubeStudioDiscovery.DefaultPort
)
{
    /// <summary>The UDP port VTube Studio sends to.</summary>
    public const int DefaultPort = 47779;

    private static readonly TimeSpan _listenTime = TimeSpan.FromSeconds(3);
    private readonly TimeProvider _timeProvider = timeProvider ?? TimeProvider.System;

    /// <summary>Gives a running VTube Studio every time one says that it is there.</summary>
    /// <param name="ct">Ends it.</param>
    /// <returns>The instances, each again and again.</returns>
    public async IAsyncEnumerable<VTubeStudioInstance> WatchAsync(
        [EnumeratorCancellation] CancellationToken ct = default
    )
    {
        using UdpClient udp = new(AddressFamily.InterNetwork);
        udp.Client.SetSocketOption(
            SocketOptionLevel.Socket,
            SocketOptionName.ReuseAddress,
            optionValue: true
        );
        udp.Client.Bind(new IPEndPoint(IPAddress.Any, port));
        while (true)
        {
            UdpReceiveResult packet = await udp.ReceiveAsync(ct).ConfigureAwait(false);
            if (Read(packet) is { } instance)
            {
                yield return instance;
            }
        }
    }

    /// <summary>Listens for a while and lists who is there.</summary>
    /// <param name="listenTime">How long to listen, or null for 3 seconds.</param>
    /// <param name="ct">Cancels the listening.</param>
    /// <returns>The instances.</returns>
    public async Task<IReadOnlyList<VTubeStudioInstance>> GetRunningAsync(
        TimeSpan? listenTime = null,
        CancellationToken ct = default
    )
    {
        Dictionary<string, VTubeStudioInstance> instances = [with(StringComparer.Ordinal)];
        using CancellationTokenSource time = new(listenTime ?? _listenTime, _timeProvider);
        using var stop = CancellationTokenSource.CreateLinkedTokenSource(time.Token, ct);
        try
        {
            await foreach (
                VTubeStudioInstance instance in WatchAsync(stop.Token).ConfigureAwait(false)
            )
            {
                instances[instance.InstanceId] = instance;
            }
        }
        catch (OperationCanceledException) when (!ct.IsCancellationRequested)
        {
            // Deliberately not reported: the time to listen is over.
        }

        return [.. instances.Values];
    }

    private static VTubeStudioInstance? Read(UdpReceiveResult packet)
    {
        try
        {
            var message = Envelope.Read(packet.Buffer);
            return
                message.MessageType.Equals("VTubeStudioAPIStateBroadcast", StringComparison.Ordinal)
                && JsonSerializer.Deserialize(
                    message.Data.Span,
                    VTubeStudioJsonContext.Default.InstanceAnnouncement
                )
                    is { } announcement
                ? new()
                {
                    InstanceId = announcement.InstanceId,
                    WindowTitle = announcement.WindowTitle,
                    IsApiActive = announcement.Active,
                    Endpoint = new UriBuilder(
                        "ws",
                        packet.RemoteEndPoint.Address.ToString(),
                        announcement.Port
                    ).Uri,
                }
                : null;
        }
        catch (JsonException)
        {
            // Deliberately not reported: any program in the network can send to the port.
            return null;
        }
    }
}
