using System.Net;
using System.Net.Sockets;
using System.Net.WebSockets;
using VTubeStudio.Client.Errors;
using VTubeStudio.Client.Messages;

namespace VTubeStudio.Client.Tests;

/// <summary>Requests of a client whose connection closes, over a real WebSocket on this computer.</summary>
[TestClass]
public sealed class DisconnectTests
{
    public TestContext TestContext { get; set; } = null!;

    [TestMethod]
    [Timeout(15_000, CooperativeCancellation = true)]
    [DataRow(true, DisplayName = "VTube Studio closes")]
    [DataRow(false, DisplayName = "The client disconnects")]
    public async Task Request_WhenTheConnectionCloses_FailsAtOnce(bool appCloses)
    {
        CancellationToken ct = TestContext.CancellationTokenSource.Token;
        using HttpListener listener = Listen(out Uri endpoint);
        await using VTubeStudioClient client = new(
            new VTubeStudioClientOptions
            {
                PluginName = "DisconnectTests",
                PluginDeveloper = "Tests",
                Endpoint = endpoint,
                RequestTimeout = TimeSpan.FromMinutes(5),
            }
        );
        Task connecting = client.ConnectAsync(ct);
        HttpListenerContext context = await listener.GetContextAsync().WaitAsync(ct);
        using WebSocket app = (await context.AcceptWebSocketAsync(subProtocol: null)).WebSocket;
        await connecting;

        Task<AuthenticationResponse> request = client.AuthenticateAsync("token", ct);
        byte[] buffer = new byte[4096];
        _ = await app.ReceiveAsync(buffer, ct);
        Task disconnecting = Task.CompletedTask;
        if (!appCloses)
        {
            disconnecting = client.DisconnectAsync(ct);
            _ = await app.ReceiveAsync(buffer, ct);
        }

        await app.CloseOutputAsync(WebSocketCloseStatus.NormalClosure, "bye", ct);

        VTubeStudioDisconnectedException error =
            await Assert.ThrowsExactlyAsync<VTubeStudioDisconnectedException>(() => request);
        Assert.Contains("closed", error.Message);
        await disconnecting;
    }

    private static HttpListener Listen(out Uri endpoint)
    {
        using TcpListener free = new(IPAddress.Loopback, 0);
        free.Start();
        int port = ((IPEndPoint)free.LocalEndpoint).Port;
        free.Stop();
        HttpListener listener = new();
        listener.Prefixes.Add($"http://127.0.0.1:{port}/");
        listener.Start();
        endpoint = new Uri($"ws://127.0.0.1:{port}/");
        return listener;
    }
}
