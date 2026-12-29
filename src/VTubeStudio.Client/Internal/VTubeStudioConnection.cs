using System.Buffers;
using System.Collections.Concurrent;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Net.WebSockets;
using System.Text.Json;
using Microsoft.Extensions.Logging;
using VTubeStudio.Client.Serialization;

namespace VTubeStudio.Client.Internal;

/// <summary>
/// One connection to VTube Studio, from its opening to its end: sends requests, and matches the answers by id.
/// </summary>
internal sealed partial class VTubeStudioConnection : IAsyncDisposable
{
    private const int ReadSize = 4096;

    private static readonly TimeSpan _closeTimeout = TimeSpan.FromSeconds(2);

    private readonly ClientWebSocket _socket;
    private readonly VTubeStudioClientOptions _options;
    private readonly ILogger _logger;
    private readonly ConcurrentDictionary<string, TaskCompletionSource<Answer>> _waiting = new(
        StringComparer.Ordinal
    );

    [SuppressMessage(
        "Usage",
        "CA2213",
        Justification = "Holds nothing to free while its wait handle is unused, and a send may still release it."
    )]
    private readonly SemaphoreSlim _sending = new(1, 1);
    private readonly CancellationTokenSource _stop = new();
    private long _lastId;
    private volatile bool _hasEnded;

    private VTubeStudioConnection(
        ClientWebSocket socket,
        VTubeStudioClientOptions options,
        ILogger logger
    )
    {
        _socket = socket;
        _options = options;
        _logger = logger;
        Events = new(this, logger);
        Completion = Task.Run(ReceiveAsync, CancellationToken.None);
    }

    /// <summary>Gets a task that ends when the connection does, whichever side ended it. It never fails.</summary>
    public Task Completion { get; }

    /// <summary>Gets the events of this connection. VTube Studio forgets them when it ends.</summary>
    public EventFeeds Events { get; }

    public static async Task<VTubeStudioConnection> OpenAsync(
        VTubeStudioClientOptions options,
        ILogger logger,
        CancellationToken ct
    )
    {
        ClientWebSocket socket = new();
        try
        {
            await socket.ConnectAsync(options.Endpoint, ct).ConfigureAwait(false);
            return new(socket, options, logger);
        }
        catch (WebSocketException ex)
        {
            socket.Dispose();
            throw new VTubeStudioException(
                $"Could not connect to VTube Studio at {options.Endpoint.AbsoluteUri}. Is its plugin API turned on?",
                ex
            );
        }
        catch
        {
            socket.Dispose();
            throw;
        }
    }

    public async Task<TResponse> SendAsync<TResponse>(
        VTubeStudioRequest<TResponse> request,
        CancellationToken ct
    )
    {
        string id = Interlocked.Increment(ref _lastId).ToString(CultureInfo.InvariantCulture);
        TaskCompletionSource<Answer> waiting = new(
            TaskCreationOptions.RunContinuationsAsynchronously
        );
        _waiting[id] = waiting;
        try
        {
            if (_hasEnded)
            {
                throw Closed(cause: null);
            }

            await WriteAsync(Envelope.Write(id, request), ct).ConfigureAwait(false);
            Answer answer = await waiting
                .Task.WaitAsync(
                    request.WaitsForUser ? Timeout.InfiniteTimeSpan : _options.RequestTimeout,
                    _options.TimeProvider,
                    ct
                )
                .ConfigureAwait(false);
            return Read(request, answer);
        }
        catch (TimeoutException ex)
        {
            throw new VTubeStudioException(
                $"VTube Studio did not answer '{request.MessageType}' within {_options.RequestTimeout.TotalSeconds.ToString(CultureInfo.InvariantCulture)} seconds.",
                ex
            )
            {
                Request = request.MessageType,
            };
        }
        finally
        {
            _ = _waiting.TryRemove(id, out _);
        }
    }

    public async ValueTask DisposeAsync()
    {
        await CloseOutputAsync().ConfigureAwait(false);
        await _stop.CancelAsync().ConfigureAwait(false);
        await Completion.ConfigureAwait(false);
        _socket.Dispose();
        _stop.Dispose();
    }

    private static TResponse Read<TResponse>(VTubeStudioRequest<TResponse> request, Answer answer)
    {
        try
        {
            if (answer.IsError)
            {
                ApiErrorData? error = JsonSerializer.Deserialize(
                    answer.Data,
                    VTubeStudioJsonContext.Default.ApiErrorData
                );
                throw new VTubeStudioApiException(
                    $"VTube Studio refused '{request.MessageType}': {error?.Message}"
                )
                {
                    Request = request.MessageType,
                    ErrorId = error?.ErrorId ?? VTubeStudioErrorId.InternalServerError,
                };
            }

            return JsonSerializer.Deserialize(answer.Data, request.ResponseType)
                ?? throw new JsonException("The answer is null.");
        }
        catch (JsonException ex)
        {
            throw new VTubeStudioException(
                $"VTube Studio answered '{request.MessageType}' in an unknown form.",
                ex
            )
            {
                Request = request.MessageType,
            };
        }
    }

    private static VTubeStudioDisconnectedException Closed(Exception? cause) =>
        cause is null
            ? new("The connection to VTube Studio closed before it answered.")
            : new("The connection to VTube Studio is closed.", cause);

    [LoggerMessage(
        EventId = 2,
        Level = LogLevel.Warning,
        Message = "The connection to VTube Studio was lost."
    )]
    private static partial void LogConnectionLost(ILogger logger, Exception exception);

    [LoggerMessage(
        EventId = 3,
        Level = LogLevel.Warning,
        Message = "VTube Studio sent a message that cannot be read. It is ignored."
    )]
    private static partial void LogUnreadable(ILogger logger, Exception exception);

    [LoggerMessage(
        EventId = 4,
        Level = LogLevel.Debug,
        Message = "The connection to VTube Studio ended without a proper close."
    )]
    private static partial void LogCloseFailed(ILogger logger, Exception exception);

    private async Task WriteAsync(ReadOnlyMemory<byte> message, CancellationToken ct)
    {
        await _sending.WaitAsync(ct).ConfigureAwait(false);
        try
        {
            // Canceling a send that has begun would end the whole connection, so only the wait before it is canceled.
            await _socket
                .SendAsync(message, WebSocketMessageType.Text, endOfMessage: true, _stop.Token)
                .ConfigureAwait(false);
        }
        catch (Exception ex)
            when (ex is WebSocketException or OperationCanceledException or ObjectDisposedException)
        {
            throw Closed(ex);
        }
        finally
        {
            _ = _sending.Release();
        }
    }

    private async Task CloseOutputAsync()
    {
        // Only this side's half of the close: an application that never answers must not hold the caller
        // (RFC 6455 section 7.1.1 lets a client end the connection once it has sent its Close frame).
        if (_socket.State is WebSocketState.Open or WebSocketState.CloseReceived)
        {
            using CancellationTokenSource timeout = new(_closeTimeout, _options.TimeProvider);
            try
            {
                await _socket
                    .CloseOutputAsync(
                        WebSocketCloseStatus.NormalClosure,
                        statusDescription: null,
                        timeout.Token
                    )
                    .ConfigureAwait(false);
            }
            catch (Exception ex) when (ex is WebSocketException or OperationCanceledException)
            {
                LogCloseFailed(_logger, ex);
            }
        }
    }

    private async Task ReceiveAsync()
    {
        // One buffer for all messages. A stream per message (WebSocketStream) would be no faster: the kind of a message
        // is read before its content, so all of it has to be in memory.
        ArrayBufferWriter<byte> message = new();
        try
        {
            while (
                await _socket
                    .ReceiveAsync(message.GetMemory(ReadSize), _stop.Token)
                    .ConfigureAwait(false)
                    is { MessageType: not WebSocketMessageType.Close } part
            )
            {
                message.Advance(part.Count);
                if (part.EndOfMessage)
                {
                    Dispatch(message.WrittenMemory);
                    message.ResetWrittenCount();
                }
            }

            await CloseOutputAsync().ConfigureAwait(false);
        }
        catch (OperationCanceledException)
        {
            // Deliberately not logged: the client was closed.
        }
        catch (WebSocketException ex)
        {
            LogConnectionLost(_logger, ex);
        }
        finally
        {
            // Set before the waiting requests are failed: a request that comes later sees it and fails itself.
            _hasEnded = true;
            foreach (TaskCompletionSource<Answer> waiting in _waiting.Values)
            {
                _ = waiting.TrySetException(Closed(cause: null));
            }
        }
    }

    private void Dispatch(ReadOnlyMemory<byte> message)
    {
        try
        {
            var envelope = Envelope.Read(message);
            if (_waiting.TryGetValue(envelope.RequestId, out TaskCompletionSource<Answer>? waiting))
            {
                _ = waiting.TrySetResult(
                    new(
                        envelope.MessageType.Equals("APIError", StringComparison.Ordinal),
                        envelope.Data.ToArray()
                    )
                );
            }
            else
            {
                Events.Publish(envelope);
            }
        }
        catch (JsonException ex)
        {
            LogUnreadable(_logger, ex);
        }
    }

    private sealed record Answer(bool IsError, byte[] Data);
}
