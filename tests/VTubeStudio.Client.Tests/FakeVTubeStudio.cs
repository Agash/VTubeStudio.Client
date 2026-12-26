using System.Collections.Concurrent;
using System.Net.WebSockets;
using System.Text;
using System.Text.Json;
using System.Threading.Channels;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;

namespace VTubeStudio.Client.Tests;

/// <summary>VTube Studio's plugin API on this machine: answers each request with what a test sets, or else confirms it.</summary>
internal sealed class FakeVTubeStudio : IAsyncDisposable
{
    private readonly WebApplication _app;
    private readonly ConcurrentDictionary<string, string?> _answers = new(StringComparer.Ordinal);
    private readonly Channel<JsonElement> _requests = Channel.CreateUnbounded<JsonElement>();
    private readonly Channel<WebSocket> _sockets = Channel.CreateUnbounded<WebSocket>();
    private readonly CancellationTokenSource _stop = new();
    private readonly TaskCompletionSource _closed = new(
        TaskCreationOptions.RunContinuationsAsynchronously
    );

    private FakeVTubeStudio()
    {
        WebApplicationBuilder builder = WebApplication.CreateEmptyBuilder(new());
        _ = builder.WebHost.UseKestrelCore().UseUrls("http://127.0.0.1:0");
        _app = builder.Build();
        _ = _app.UseWebSockets();
        _app.Run(ServeAsync);
    }

    public Uri Endpoint =>
        new(_app.Urls.Single().Replace("http:", "ws:", StringComparison.Ordinal));

    /// <summary>Gets a task that ends when a client has sent its close frame.</summary>
    public Task ClosedByClient => _closed.Task;

    public static async Task<FakeVTubeStudio> StartAsync(CancellationToken ct)
    {
        FakeVTubeStudio app = new();
        await app._app.StartAsync(ct);
        return app;
    }

    public static Task SendAsync(WebSocket socket, string json, CancellationToken ct) =>
        socket.SendAsync(
            Encoding.UTF8.GetBytes(json),
            WebSocketMessageType.Text,
            endOfMessage: true,
            ct
        );

    /// <summary>Sends an event. VTube Studio gives each an id of its own.</summary>
    public static Task PublishAsync(
        WebSocket socket,
        string eventName,
        string data,
        CancellationToken ct
    ) => SendAsync(socket, Message("e8a5b0f6ad0d4a57", eventName, data), ct);

    /// <summary>Sets the data of the answer to a request; null leaves it unanswered.</summary>
    public FakeVTubeStudio Answers(string request, string? data)
    {
        _answers[request] = data;
        return this;
    }

    public async Task<VTubeStudioClient> ConnectAsync(
        CancellationToken ct,
        Action<VTubeStudioClientOptions>? configure = null
    )
    {
        VTubeStudioClientOptions options = new()
        {
            Endpoint = Endpoint,
            PluginName = "My Plugin",
            PluginDeveloper = "Someone",
        };
        configure?.Invoke(options);
        VTubeStudioClient client = new(options);
        await client.ConnectAsync(ct);
        return client;
    }

    /// <summary>The next request with its envelope.</summary>
    public async Task<JsonElement> MessageAsync(CancellationToken ct) =>
        await _requests.Reader.ReadAsync(ct);

    /// <summary>The data of the next request.</summary>
    public async Task<string> RequestAsync(CancellationToken ct) =>
        (await MessageAsync(ct)).GetProperty("data").GetRawText();

    public async Task<WebSocket> SocketAsync(CancellationToken ct) =>
        await _sockets.Reader.ReadAsync(ct);

    public async ValueTask DisposeAsync()
    {
        await _stop.CancelAsync();
        await _app.DisposeAsync();
        _stop.Dispose();
    }

    private static string Message(string id, string type, string data) => $$"""
        {"apiName":"VTubeStudioPublicAPI","apiVersion":"1.0","timestamp":1625405710728,"requestID":"{{id}}","messageType":"{{type}}","data":{{data}}}
        """;

    private async Task ServeAsync(HttpContext context)
    {
        using WebSocket socket = await context.WebSockets.AcceptWebSocketAsync();
        await _sockets.Writer.WriteAsync(socket, _stop.Token);
        try
        {
            await AnswerAsync(socket);
        }
        catch (Exception ex) when (ex is OperationCanceledException or WebSocketException)
        {
            // The test ended the connection or is over.
        }
    }

    private async Task AnswerAsync(WebSocket socket)
    {
        byte[] buffer = new byte[16_384];
        while (
            await socket.ReceiveAsync(buffer.AsMemory(), _stop.Token)
                is { MessageType: WebSocketMessageType.Text } received
        )
        {
            var request = JsonElement.Parse(buffer.AsSpan(0, received.Count));
            await _requests.Writer.WriteAsync(request, _stop.Token);
            string type = request.GetProperty("messageType").GetString() ?? string.Empty;
            string id = request.GetProperty("requestID").GetString() ?? string.Empty;
            if (_answers.GetValueOrDefault(type, "{}") is { } data)
            {
                string answer =
                    data.Contains("\"errorID\":", StringComparison.Ordinal)
                    && !data.Contains("movedItems", StringComparison.Ordinal)
                        ? "APIError"
                        : type.Replace("Request", "Response", StringComparison.Ordinal);
                await SendAsync(socket, Message(id, answer, data), _stop.Token);
            }
        }

        _ = _closed.TrySetResult();
    }
}
