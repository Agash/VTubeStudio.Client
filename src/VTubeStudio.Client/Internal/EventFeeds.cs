using System.Collections.Concurrent;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using Microsoft.Extensions.Logging;
using VTubeStudio.Client.Events;

namespace VTubeStudio.Client.Internal;

/// <summary>
/// The events of one connection. VTube Studio knows one subscription with one configuration for each, which all handlers
/// of the event share.
/// </summary>
/// <param name="connection">The connection.</param>
/// <param name="logger">The logger.</param>
[SuppressMessage(
    "Design",
    "CA1001",
    Justification = "The semaphore holds nothing to free while its wait handle is unused."
)]
internal sealed partial class EventFeeds(VTubeStudioConnection connection, ILogger logger)
{
    private readonly ConcurrentDictionary<string, Feed> _feeds = new(StringComparer.Ordinal);

    // Keeps the requests in the order of the changes, so that the last one VTube Studio gets is the one that counts.
    private readonly SemaphoreSlim _changing = new(1, 1);

    [SuppressMessage(
        "Reliability",
        "CA2000",
        Justification = "The caller gets it, or nobody follows the event and it has nothing to end."
    )]
    public async Task<IAsyncDisposable> SubscribeAsync<TEvent>(
        Action<TEvent> handler,
        VTubeStudioEventConfig<TEvent>? config,
        CancellationToken ct
    )
        where TEvent : IVTubeStudioEvent<TEvent>
    {
        Following following = new(this, TEvent.EventName, data => Handle(data, handler));
        await _changing.WaitAsync(ct).ConfigureAwait(false);
        try
        {
            // Listens before it asks: the first event can come right behind the answer.
            Feed feed = _feeds.GetValueOrDefault(TEvent.EventName, Feed.Empty);
            Action<Utf8JsonWriter> writeConfig = config is null ? feed.WriteConfig : config.Write;
            _feeds[TEvent.EventName] = feed with { Followers = [.. feed.Followers, following] };
            try
            {
                _ = await connection
                    .SendAsync(new EventSubscriptionRequest(TEvent.EventName, writeConfig), ct)
                    .ConfigureAwait(false);
            }
            catch
            {
                Remove(following);
                throw;
            }

            _feeds[TEvent.EventName] = _feeds[TEvent.EventName] with { WriteConfig = writeConfig };
            return following;
        }
        finally
        {
            _ = _changing.Release();
        }
    }

    public void Publish(Envelope message)
    {
        if (_feeds.TryGetValue(message.MessageType, out Feed? feed))
        {
            foreach (Following following in feed.Followers)
            {
                following.Handle(message.Data);
            }
        }
    }

    [LoggerMessage(
        EventId = 5,
        Level = LogLevel.Error,
        Message = "A handler of the event {EventName} failed."
    )]
    private static partial void LogHandlerFailed(
        ILogger logger,
        string eventName,
        Exception exception
    );

    [LoggerMessage(
        EventId = 6,
        Level = LogLevel.Debug,
        Message = "VTube Studio could not be told to stop sending {EventName}."
    )]
    private static partial void LogUnsubscribeFailed(
        ILogger logger,
        string eventName,
        Exception exception
    );

    [SuppressMessage(
        "Design",
        "CA1031",
        Justification = "The application's handlers can throw anything, which must not end the connection."
    )]
    private void Handle<TEvent>(ReadOnlyMemory<byte> data, Action<TEvent> handler)
        where TEvent : IVTubeStudioEvent<TEvent>
    {
        TEvent happened = JsonSerializer.Deserialize(data.Span, TEvent.JsonTypeInfo)
            ?? throw new JsonException("The event is null.");
        try
        {
            handler(happened);
        }
        catch (Exception ex)
        {
            LogHandlerFailed(logger, TEvent.EventName, ex);
        }
    }

    private bool Remove(Following following)
    {
        if (
            !_feeds.TryGetValue(following.EventName, out Feed? feed)
            || !feed.Followers.Contains(following)
        )
        {
            return false;
        }

        Following[] rest = [.. feed.Followers.Where(other => other != following)];
        if (rest.Length > 0)
        {
            _feeds[following.EventName] = feed with { Followers = rest };
            return false;
        }

        return _feeds.TryRemove(following.EventName, out _);
    }

    private async ValueTask UnsubscribeAsync(Following following)
    {
        await _changing.WaitAsync().ConfigureAwait(false);
        try
        {
            if (Remove(following) && !connection.Completion.IsCompleted)
            {
                _ = await connection
                    .SendAsync(
                        new EventSubscriptionRequest(following.EventName, WriteConfig: null),
                        CancellationToken.None
                    )
                    .ConfigureAwait(false);
            }
        }
        catch (VTubeStudioException ex)
        {
            // Nobody listens any more, whatever VTube Studio still sends.
            LogUnsubscribeFailed(logger, following.EventName, ex);
        }
        finally
        {
            _ = _changing.Release();
        }
    }

    private sealed record Feed(Following[] Followers, Action<Utf8JsonWriter> WriteConfig)
    {
        public static Feed Empty { get; } = new([], static writer =>
            {
                writer.WriteStartObject();
                writer.WriteEndObject();
            });
    }

    private sealed class Following(
        EventFeeds feeds,
        string eventName,
        Action<ReadOnlyMemory<byte>> handle
    ) : IAsyncDisposable
    {
        public string EventName => eventName;

        public void Handle(ReadOnlyMemory<byte> data) => handle(data);

        public ValueTask DisposeAsync() => feeds.UnsubscribeAsync(this);
    }
}
