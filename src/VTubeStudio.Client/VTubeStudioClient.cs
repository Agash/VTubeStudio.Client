using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using System.Threading.Channels;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;
using VTubeStudio.Client.Events;
using VTubeStudio.Client.Internal;
using VTubeStudio.Client.Messages;

namespace VTubeStudio.Client;

/// <summary>
/// Controls VTube Studio through its plugin API, which the user turns on in the settings. Connect, then
/// <see cref="SignInAsync">sign in</see>. The client can be used from several threads at once. Every request throws a
/// <see cref="VTubeStudioException"/> when VTube Studio refuses it, does not answer in time, or is not connected.
/// </summary>
/// <param name="options">Where VTube Studio listens, and the plugin to sign in as.</param>
/// <param name="logger">The logger.</param>
public sealed partial class VTubeStudioClient(
    VTubeStudioClientOptions options,
    ILogger<VTubeStudioClient>? logger = null
) : IAsyncDisposable
{
    private readonly VTubeStudioClientOptions _options = options
        ?? throw new ArgumentNullException(nameof(options));
    private readonly ILogger _logger = logger ?? NullLogger<VTubeStudioClient>.Instance;

    [SuppressMessage(
        "Usage",
        "CA2213",
        Justification = "Holds nothing to free while its wait handle is unused, and a caller may still release it."
    )]
    private readonly SemaphoreSlim _changing = new(1, 1);
    private VTubeStudioConnection? _connection;
    private bool _isDisposed;

    /// <summary>Occurs when a connection has ended, whichever side ended it. Its subscriptions ended with it.</summary>
    public event EventHandler? Disconnected;

    /// <summary>Gets a value indicating whether VTube Studio is connected.</summary>
    public bool IsConnected => _connection is { Completion.IsCompleted: false };

    /// <summary>Connects to VTube Studio. Does nothing when it is connected already.</summary>
    /// <param name="ct">Cancels the connecting.</param>
    /// <returns>A task that ends when VTube Studio is connected.</returns>
    /// <exception cref="VTubeStudioException">VTube Studio is not running, or its plugin API is off.</exception>
    public async Task ConnectAsync(CancellationToken ct = default)
    {
        await _changing.WaitAsync(ct).ConfigureAwait(false);
        try
        {
            ObjectDisposedException.ThrowIf(_isDisposed, this);
            if (IsConnected)
            {
                return;
            }

            await CloseAsync().ConfigureAwait(false);
            _connection = await VTubeStudioConnection
                .OpenAsync(_options, _logger, ct)
                .ConfigureAwait(false);
            LogConnected(_logger, _options.Endpoint);
            _ = ReportEndAsync(_connection);
        }
        finally
        {
            _ = _changing.Release();
        }
    }

    /// <summary>Closes the connection. <see cref="ConnectAsync"/> opens a new one.</summary>
    /// <param name="ct">Cancels the wait for a connecting that is under way.</param>
    /// <returns>A task that ends when the connection is closed.</returns>
    public async Task DisconnectAsync(CancellationToken ct = default)
    {
        await _changing.WaitAsync(ct).ConfigureAwait(false);
        try
        {
            await CloseAsync().ConfigureAwait(false);
        }
        finally
        {
            _ = _changing.Release();
        }
    }

    /// <inheritdoc/>
    public async ValueTask DisposeAsync()
    {
        await _changing.WaitAsync().ConfigureAwait(false);
        try
        {
            _isDisposed = true;
            await CloseAsync().ConfigureAwait(false);
        }
        finally
        {
            _ = _changing.Release();
        }
    }

    /// <summary>
    /// Signs the connection in, which every connection needs. Without a token, or when the user took the permission back,
    /// VTube Studio asks the user to allow the plugin, and this waits for them.
    /// </summary>
    /// <param name="token">The token an earlier call returned, or null.</param>
    /// <param name="ct">Cancels the wait for the user.</param>
    /// <returns>The token to keep and give to the next call.</returns>
    /// <exception cref="VTubeStudioApiException">The user did not allow the plugin.</exception>
    public async Task<string> SignInAsync(string? token = null, CancellationToken ct = default)
    {
        if (!string.IsNullOrEmpty(token))
        {
            AuthenticationResponse kept = await AuthenticateAsync(token, ct).ConfigureAwait(false);
            if (kept.Authenticated)
            {
                return token;
            }
        }

        string allowed = await RequestTokenAsync(ct).ConfigureAwait(false);
        AuthenticationResponse answer = await AuthenticateAsync(allowed, ct).ConfigureAwait(false);
        return answer.Authenticated
            ? allowed
            : throw new VTubeStudioException(
                $"VTube Studio did not accept the token it just gave: {answer.Reason}"
            );
    }

    /// <summary>Asks the user to allow the plugin, and waits for them.</summary>
    /// <param name="ct">Cancels the wait for the user.</param>
    /// <returns>The token to sign in with, now and in the future.</returns>
    /// <exception cref="VTubeStudioApiException">The user did not allow the plugin.</exception>
    public async Task<string> RequestTokenAsync(CancellationToken ct = default) =>
        (
            await SendAsync(
                    new AuthenticationTokenRequest
                    {
                        PluginName = _options.PluginName,
                        PluginDeveloper = _options.PluginDeveloper,
                        PluginIcon = _options.PluginIcon,
                    },
                    ct
                )
                .ConfigureAwait(false)
        ).AuthenticationToken;

    /// <summary>Signs the connection in with a token.</summary>
    /// <param name="token">The token.</param>
    /// <param name="ct">Cancels the wait for the answer.</param>
    /// <returns>Whether it worked. It does not when the user took the permission back.</returns>
    public Task<AuthenticationResponse> AuthenticateAsync(
        string token,
        CancellationToken ct = default
    )
    {
        ArgumentException.ThrowIfNullOrEmpty(token);
        return SendAsync(
            new AuthenticationRequest
            {
                PluginName = _options.PluginName,
                PluginDeveloper = _options.PluginDeveloper,
                AuthenticationToken = token,
            },
            ct
        );
    }

    /// <summary>Sends a request. The extension methods of the client have a shorter form for most of them.</summary>
    /// <typeparam name="TResponse">The type of the answer.</typeparam>
    /// <param name="request">The request.</param>
    /// <param name="ct">Cancels the wait for the answer.</param>
    /// <returns>The answer.</returns>
    /// <exception cref="VTubeStudioApiException">VTube Studio refused the request.</exception>
    /// <exception cref="VTubeStudioDisconnectedException">VTube Studio is not connected.</exception>
    public Task<TResponse> SendAsync<TResponse>(
        VTubeStudioRequest<TResponse> request,
        CancellationToken ct = default
    )
    {
        ArgumentNullException.ThrowIfNull(request);
        return Connected().SendAsync(request, ct);
    }

    /// <summary>
    /// Calls a handler for every event of a type, until the connection ends. The handlers are called one after the other as
    /// the events come, so one that takes long holds up the answers too.
    /// </summary>
    /// <typeparam name="TEvent">The event.</typeparam>
    /// <param name="handler">The handler.</param>
    /// <param name="config">
    /// The configuration, or null for the one the event has. VTube Studio keeps one for each event and connection: a new one
    /// counts for the earlier handlers of the event too.
    /// </param>
    /// <param name="ct">Cancels the wait for the answer.</param>
    /// <returns>What ends the subscription. VTube Studio stops sending the event when its last one ends.</returns>
    public Task<IAsyncDisposable> SubscribeAsync<TEvent>(
        Action<TEvent> handler,
        VTubeStudioEventConfig<TEvent>? config = null,
        CancellationToken ct = default
    )
        where TEvent : IVTubeStudioEvent<TEvent>
    {
        ArgumentNullException.ThrowIfNull(handler);
        return Connected().Events.SubscribeAsync(handler, config, ct);
    }

    /// <summary>Gives the events of a type one after the other. It ends with the connection.</summary>
    /// <typeparam name="TEvent">The event.</typeparam>
    /// <param name="config">The configuration, as in <see cref="SubscribeAsync"/>.</param>
    /// <param name="ct">Ends it.</param>
    /// <returns>The events.</returns>
    public async IAsyncEnumerable<TEvent> WatchAsync<TEvent>(
        VTubeStudioEventConfig<TEvent>? config = null,
        [EnumeratorCancellation] CancellationToken ct = default
    )
        where TEvent : IVTubeStudioEvent<TEvent>
    {
        VTubeStudioConnection connection = Connected();
        var events = Channel.CreateUnbounded<TEvent>(
            new UnboundedChannelOptions { SingleReader = true, SingleWriter = true }
        );
        IAsyncDisposable subscription = await connection
            .Events.SubscribeAsync<TEvent>(
                happened => _ = events.Writer.TryWrite(happened),
                config,
                ct
            )
            .ConfigureAwait(false);
        await using (subscription.ConfigureAwait(false))
        {
            _ = connection.Completion.ContinueWith(
                _ => events.Writer.TryComplete(),
                CancellationToken.None,
                TaskContinuationOptions.ExecuteSynchronously,
                TaskScheduler.Default
            );
            await foreach (TEvent happened in events.Reader.ReadAllAsync(ct).ConfigureAwait(false))
            {
                yield return happened;
            }
        }
    }

    [LoggerMessage(
        EventId = 1,
        Level = LogLevel.Information,
        Message = "Connected to VTube Studio at {Endpoint}."
    )]
    private static partial void LogConnected(ILogger logger, Uri endpoint);

    [LoggerMessage(
        EventId = 7,
        Level = LogLevel.Error,
        Message = "A handler of the end of the connection failed."
    )]
    private static partial void LogHandlerFailed(ILogger logger, Exception exception);

    private VTubeStudioConnection Connected()
    {
        ObjectDisposedException.ThrowIf(_isDisposed, this);
        return _connection is { Completion.IsCompleted: false } connection
            ? connection
            : throw new VTubeStudioDisconnectedException("VTube Studio is not connected.");
    }

    private async Task CloseAsync()
    {
        if (_connection is { } connection)
        {
            _connection = null;
            await connection.DisposeAsync().ConfigureAwait(false);
        }
    }

    [SuppressMessage(
        "Design",
        "CA1031",
        Justification = "The application's handlers can throw anything, and nobody waits for this task."
    )]
    private async Task ReportEndAsync(VTubeStudioConnection connection)
    {
        await connection.Completion.ConfigureAwait(false);
        try
        {
            Disconnected?.Invoke(this, EventArgs.Empty);
        }
        catch (Exception ex)
        {
            LogHandlerFailed(_logger, ex);
        }
    }
}
