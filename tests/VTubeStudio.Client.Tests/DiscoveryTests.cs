using System.Net;
using System.Net.Sockets;
using System.Text;

namespace VTubeStudio.Client.Tests;

[TestClass]
public sealed class DiscoveryTests(TestContext testContext)
{
    private const string Announcement = """
        {"apiName":"VTubeStudioPublicAPI","apiVersion":"1.0","timestamp":1625405710728,"requestID":"VTubeStudioAPIStateBroadcast",
        "messageType":"VTubeStudioAPIStateBroadcast","data":{"active":true,"port":8002,"trackingPort":25565,"instanceID":"93aa0d0494304fddb057850a4a4a4bd2","windowTitle":"VTube Studio 1"}}
        """;

    private CancellationToken Ct => testContext.CancellationToken;

    [TestMethod]
    [Timeout(30_000, CooperativeCancellation = true)]
    public async Task WatchAsync_Announced_GivesTheEndpointAsync()
    {
        int port = FreePort();
        VTubeStudioDiscovery discovery = new(port: port);
        using var found = CancellationTokenSource.CreateLinkedTokenSource(Ct);
        Task announcing = AnnounceAsync(port, found.Token);

        VTubeStudioInstance? instance = null;
        await foreach (VTubeStudioInstance running in discovery.WatchAsync(Ct))
        {
            instance = running;
            break;
        }

        await found.CancelAsync();
        await announcing;
        Assert.AreEqual(
            new VTubeStudioInstance
            {
                InstanceId = "93aa0d0494304fddb057850a4a4a4bd2",
                WindowTitle = "VTube Studio 1",
                IsApiActive = true,
                Endpoint = new("ws://127.0.0.1:8002"),
            },
            instance
        );
    }

    [TestMethod]
    [Timeout(30_000, CooperativeCancellation = true)]
    public async Task GetRunningAsync_NobodyThere_IsEmptyAsync() =>
        Assert.IsEmpty(
            await new VTubeStudioDiscovery(port: FreePort()).GetRunningAsync(
                TimeSpan.FromMilliseconds(50),
                Ct
            )
        );

    // Sends again and again, as VTube Studio does, with something else in between.
    private static async Task AnnounceAsync(int port, CancellationToken ct)
    {
        using UdpClient sender = new(AddressFamily.InterNetwork);
        IPEndPoint target = new(IPAddress.Loopback, port);
        using PeriodicTimer timer = new(TimeSpan.FromMilliseconds(20), TimeProvider.System);
        try
        {
            while (await timer.WaitForNextTickAsync(ct))
            {
                _ = await sender.SendAsync("something else"u8.ToArray(), target, ct);
                _ = await sender.SendAsync(Encoding.UTF8.GetBytes(Announcement), target, ct);
            }
        }
        catch (OperationCanceledException)
        {
            // The test has seen it.
        }
    }

    private static int FreePort()
    {
        using UdpClient udp = new(0, AddressFamily.InterNetwork);
        return Assert.IsInstanceOfType<IPEndPoint>(udp.Client.LocalEndPoint).Port;
    }
}
