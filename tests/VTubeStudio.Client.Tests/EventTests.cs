using System.Net.WebSockets;
using VTubeStudio.Client.Events;
using VTubeStudio.Client.Messages;

namespace VTubeStudio.Client.Tests;

[TestClass]
public sealed class EventTests(TestContext testContext)
{
    private CancellationToken Ct => testContext.CancellationToken;

    [TestMethod]
    [Timeout(30_000, CooperativeCancellation = true)]
    public async Task SubscribeAsync_TwoHandlers_ShareOneSubscriptionUntilTheLastEndsAsync()
    {
        await using FakeVTubeStudio app = await FakeVTubeStudio.StartAsync(Ct);
        await using VTubeStudioClient client = await app.ConnectAsync(Ct);

        IAsyncDisposable first = await client.SubscribeAsync<TestEvent>(
            _ => { },
            new TestEventConfig { TestMessageForEvent = "hello" },
            Ct
        );
        IAsyncDisposable second = await client.SubscribeAsync<TestEvent>(_ => { }, ct: Ct);
        const string Configured =
            """{"eventName":"TestEvent","subscribe":true,"config":{"testMessageForEvent":"hello"}}""";
        Assert.AreEqual(Configured, await app.RequestAsync(Ct));
        Assert.AreEqual(Configured, await app.RequestAsync(Ct));

        await first.DisposeAsync();
        await first.DisposeAsync();
        await second.DisposeAsync();
        Assert.AreEqual(
            """{"eventName":"TestEvent","subscribe":false}""",
            await app.RequestAsync(Ct)
        );

        await using IAsyncDisposable third = await client.SubscribeAsync<TestEvent>(
            _ => { },
            ct: Ct
        );
        Assert.AreEqual(
            """{"eventName":"TestEvent","subscribe":true,"config":{}}""",
            await app.RequestAsync(Ct)
        );
    }

    [TestMethod]
    [Timeout(30_000, CooperativeCancellation = true)]
    [DataRow(
        """{"messageType":"ExpressionToggledEvent","requestID":"e","data":{"expressionName":"a"},"data":{"expressionName":"b"}}"""
    )]
    [DataRow(
        """{"messageType":"TestEvent","messageType":"ExpressionToggledEvent","requestID":"e","data":{"expressionName":"a"}}"""
    )]
    [DataRow(
        """{"messageType":"ExpressionToggledEvent","requestID":"e","requestID":"f","data":{"expressionName":"a"}}"""
    )]
    [DataRow(
        """{"messageType":"ExpressionToggledEvent","requestID":"e","data":{"expressionName":"a","expressionName":"b"}}"""
    )]
    public async Task Event_WithAKeyTwice_IsLeftOutAsync(string message)
    {
        await using FakeVTubeStudio app = await FakeVTubeStudio.StartAsync(Ct);
        await using VTubeStudioClient client = await app.ConnectAsync(Ct);
        WebSocket socket = await app.SocketAsync(Ct);
        List<string> seen = [];
        await using IAsyncDisposable subscription =
            await client.SubscribeAsync<ExpressionToggledEvent>(
                happened => seen.Add(happened.ExpressionName),
                ct: Ct
            );

        await FakeVTubeStudio.SendAsync(socket, message, Ct);
        await FakeVTubeStudio.PublishAsync(
            socket,
            "ExpressionToggledEvent",
            """{"expressionName":"cry"}""",
            Ct
        );
        _ = await client.GetStatisticsAsync(Ct);

        Assert.AreSequenceEqual<string>(["cry"], seen);
    }

    [TestMethod]
    [Timeout(30_000, CooperativeCancellation = true)]
    public async Task SubscribeAsync_Refused_LeavesNoHandlerAsync()
    {
        await using FakeVTubeStudio app = await FakeVTubeStudio.StartAsync(Ct);
        _ = app.Answers("EventSubscriptionRequest", """{"errorID":950,"message":"Unknown."}""");
        await using VTubeStudioClient client = await app.ConnectAsync(Ct);
        WebSocket socket = await app.SocketAsync(Ct);
        List<string> seen = [];

        VTubeStudioApiException refused = await Assert.ThrowsExactlyAsync<VTubeStudioApiException>(
            () =>
                client.SubscribeAsync<ExpressionToggledEvent>(
                    happened => seen.Add(happened.ExpressionName),
                    ct: Ct
                )
        );
        await FakeVTubeStudio.PublishAsync(
            socket,
            "ExpressionToggledEvent",
            """{"expressionName":"cry"}""",
            Ct
        );
        _ = await client.GetStatisticsAsync(Ct);

        Assert.AreEqual(
            VTubeStudioErrorId.EventSubscriptionRequestEventTypeUnknown,
            refused.ErrorId
        );
        Assert.IsEmpty(seen);
    }

    [TestMethod]
    [Timeout(30_000, CooperativeCancellation = true)]
    public async Task Publish_HandlerThrowsOrMessageIsUnreadable_OthersStillGetEventsAsync()
    {
        await using FakeVTubeStudio app = await FakeVTubeStudio.StartAsync(Ct);
        await using VTubeStudioClient client = await app.ConnectAsync(Ct);
        WebSocket socket = await app.SocketAsync(Ct);
        List<string> seen = [];
        _ = await client.SubscribeAsync<BackgroundChangedEvent>(
            _ => throw new InvalidOperationException("A bug of the application."),
            ct: Ct
        );
        _ = await client.SubscribeAsync<BackgroundChangedEvent>(
            happened => seen.Add(happened.BackgroundName),
            ct: Ct
        );

        await FakeVTubeStudio.SendAsync(socket, "not JSON", Ct);
        await FakeVTubeStudio.PublishAsync(socket, "BackgroundChangedEvent", "[]", Ct);
        await FakeVTubeStudio.PublishAsync(
            socket,
            "BackgroundChangedEvent",
            """{"backgroundName":"school"}""",
            Ct
        );
        _ = await client.GetStatisticsAsync(Ct);

        Assert.AreSequenceEqual(["school"], seen);
    }

    [TestMethod]
    [Timeout(30_000, CooperativeCancellation = true)]
    public async Task WatchAsync_ConnectionEnds_EndsAfterTheLastEventAsync()
    {
        await using FakeVTubeStudio app = await FakeVTubeStudio.StartAsync(Ct);
        await using VTubeStudioClient client = await app.ConnectAsync(Ct);
        WebSocket socket = await app.SocketAsync(Ct);
        List<long> seen = [];

        // The first event comes as soon as the client has subscribed.
        async Task PublishFirstAsync()
        {
            _ = await app.RequestAsync(Ct);
            await FakeVTubeStudio.PublishAsync(socket, "TestEvent", """{"counter":1}""", Ct);
        }

        Task publishing = PublishFirstAsync();
        await foreach (TestEvent happened in client.WatchAsync<TestEvent>(ct: Ct))
        {
            seen.Add(happened.Counter);
            if (seen.Count == 1)
            {
                await FakeVTubeStudio.PublishAsync(socket, "TestEvent", """{"counter":2}""", Ct);
                await socket.CloseOutputAsync(
                    WebSocketCloseStatus.NormalClosure,
                    statusDescription: null,
                    Ct
                );
            }
        }

        await publishing;
        Assert.AreSequenceEqual([1L, 2L], seen);
    }

    [TestMethod]
    [Timeout(30_000, CooperativeCancellation = true)]
    public async Task Events_AsDocumented_AreReadAsync()
    {
        await using FakeVTubeStudio app = await FakeVTubeStudio.StartAsync(Ct);
        await using VTubeStudioClient client = await app.ConnectAsync(Ct);
        WebSocket socket = await app.SocketAsync(Ct);

        async Task<TEvent> ReadAsync<TEvent>(string data)
            where TEvent : IVTubeStudioEvent<TEvent>
        {
            TaskCompletionSource<TEvent> read = new();
            await using IAsyncDisposable subscription = await client.SubscribeAsync<TEvent>(
                happened => read.TrySetResult(happened),
                ct: Ct
            );
            await FakeVTubeStudio.PublishAsync(socket, TEvent.EventName, data, Ct);
            return await read.Task.WaitAsync(Ct);
        }

        HotkeyTriggeredEvent hotkey = await ReadAsync<HotkeyTriggeredEvent>(
            """{"hotkeyID":"h1","hotkeyName":"wave","hotkeyAction":"ChangeVTSModel","hotkeyFile":"a.json","hotkeyTriggeredByAPI":true,"modelID":"m","modelName":"Akari","isLive2DItem":false}"""
        );
        Assert.AreEqual(HotkeyAction.ChangeVtsModel, hotkey.HotkeyAction);
        Assert.IsTrue(hotkey.HotkeyTriggeredByApi);
        Assert.AreEqual("h1", hotkey.HotkeyId);

        ItemEvent item = await ReadAsync<ItemEvent>(
            """{"itemEventType":"SomethingNew","itemInstanceID":"i","itemFileName":"f.png","itemPosition":{"x":0.5,"y":-0.25}}"""
        );
        Assert.AreEqual(ItemEventType.Unknown, item.ItemEventType);
        Assert.AreEqual(new ScenePoint(0.5, -0.25), item.ItemPosition);

        ModelClickedEvent click = await ReadAsync<ModelClickedEvent>(
            """{"modelLoaded":true,"loadedModelID":"m","loadedModelName":"Akari","modelWasClicked":true,"mouseButtonID":1,"clickPosition":{"x":0.1,"y":0.2},"windowSize":{"x":2268,"y":1243},"clickedArtMeshCount":1,"artMeshHits":[{"artMeshOrder":0,"isMasked":true,"hitInfo":{"modelID":"m","artMeshID":"hair","angle":130.8,"size":1,"vertexID1":80,"vertexID2":76,"vertexID3":75,"vertexWeight1":0.4,"vertexWeight2":0.1,"vertexWeight3":0.5}}]}"""
        );
        Assert.AreEqual(MouseButton.Right, click.MouseButton);
        Assert.AreEqual(new WindowSize(2268, 1243), click.WindowSize);
        Assert.AreEqual("hair", Assert.ContainsSingle(click.ArtMeshHits).Point.ArtMeshId);

        ModelAnimationEvent animation = await ReadAsync<ModelAnimationEvent>(
            """{"animationEventType":"Custom","animationEventTime":1.5,"animationEventData":"boom","animationName":"a.motion3.json","animationLength":2.25,"isIdleAnimation":false}"""
        );
        Assert.AreEqual(AnimationEventType.Custom, animation.AnimationEventType);
        Assert.AreEqual(TimeSpan.FromSeconds(1.5), animation.AnimationEventTime);

        ArtMeshOutlineEvent outline = await ReadAsync<ArtMeshOutlineEvent>(
            """{"modelLoaded":true,"modelID":"m","eventCounter":7,"artMeshOutlines":[{"artMeshID":"hair","artMeshVisible":true,"outlineArea":0.5,"outlinePoints":[{"points":[0.1,0.2,0.3,0.4]}]}]}"""
        );
        Assert.AreSequenceEqual(
            [new ScenePoint(0.1, 0.2), new ScenePoint(0.3, 0.4)],
            outline.ArtMeshOutlines[0].OutlinePoints[0].Points
        );
    }
}
