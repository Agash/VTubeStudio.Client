using System.Net.WebSockets;
using System.Text.Json;
using VTubeStudio.Client.Messages;

namespace VTubeStudio.Client.Tests;

[TestClass]
public sealed class ConnectionTests(TestContext testContext)
{
    private const string Refusal = """{"errorID":151,"message":"The model does not exist."}""";

    private CancellationToken Ct => testContext.CancellationToken;

    [TestMethod]
    [Timeout(30_000, CooperativeCancellation = true)]
    public async Task ConnectAsync_NothingListens_ThrowsAsync()
    {
        await using VTubeStudioClient client = new(new() { Endpoint = new("ws://127.0.0.1:9") });

        _ = await Assert.ThrowsExactlyAsync<VTubeStudioException>(() => client.ConnectAsync(Ct));
        _ = await Assert.ThrowsExactlyAsync<VTubeStudioDisconnectedException>(() =>
            client.GetStatisticsAsync(Ct)
        );
        Assert.IsFalse(client.IsConnected);
    }

    [TestMethod]
    [Timeout(30_000, CooperativeCancellation = true)]
    public async Task SendAsync_AnyRequest_HasTheEnvelopeAsync()
    {
        await using FakeVTubeStudio app = await FakeVTubeStudio.StartAsync(Ct);
        await using VTubeStudioClient client = await app.ConnectAsync(Ct);

        _ = await client.GetStatisticsAsync(Ct);

        JsonElement message = await app.MessageAsync(Ct);
        Assert.AreEqual("VTubeStudioPublicAPI", message.GetProperty("apiName").GetString());
        Assert.AreEqual("1.0", message.GetProperty("apiVersion").GetString());
        Assert.AreEqual("StatisticsRequest", message.GetProperty("messageType").GetString());
        Assert.AreNotEqual(string.Empty, message.GetProperty("requestID").GetString());
        Assert.AreEqual("{}", message.GetProperty("data").GetRawText());
    }

    [TestMethod]
    [Timeout(30_000, CooperativeCancellation = true)]
    public async Task SendAsync_Refused_SaysWhyAsync()
    {
        await using FakeVTubeStudio app = await FakeVTubeStudio.StartAsync(Ct);
        _ = app.Answers("ModelLoadRequest", Refusal);
        await using VTubeStudioClient client = await app.ConnectAsync(Ct);

        VTubeStudioApiException refused = await Assert.ThrowsExactlyAsync<VTubeStudioApiException>(
            () =>
                client.LoadModelAsync("nothing", Ct)
        );

        Assert.AreEqual(VTubeStudioErrorId.ModelIdInvalid, refused.ErrorId);
        Assert.AreEqual("ModelLoadRequest", refused.Request);
        Assert.Contains("The model does not exist.", refused.Message);
        Assert.IsTrue(client.IsConnected);
    }

    [TestMethod]
    [Timeout(30_000, CooperativeCancellation = true)]
    [DataRow("""{"found":"perhaps"}""")]
    [DataRow("""{"found":true,"found":false}""")]
    public async Task SendAsync_AnswerInUnknownForm_ThrowsAsync(string answer)
    {
        await using FakeVTubeStudio app = await FakeVTubeStudio.StartAsync(Ct);
        _ = app.Answers("FaceFoundRequest", answer);
        await using VTubeStudioClient client = await app.ConnectAsync(Ct);

        _ = await Assert.ThrowsExactlyAsync<VTubeStudioException>(() =>
            client.IsFaceFoundAsync(Ct)
        );

        Assert.IsTrue(client.IsConnected);
    }

    [TestMethod]
    [Timeout(30_000, CooperativeCancellation = true)]
    public async Task SendAsync_NoAnswer_TimesOutAsync()
    {
        await using FakeVTubeStudio app = await FakeVTubeStudio.StartAsync(Ct);
        _ = app.Answers("FaceFoundRequest", data: null);
        await using VTubeStudioClient client = await app.ConnectAsync(Ct, options =>
            options.RequestTimeout = TimeSpan.FromMilliseconds(50)
        );

        VTubeStudioException late = await Assert.ThrowsExactlyAsync<VTubeStudioException>(() =>
            client.IsFaceFoundAsync(Ct)
        );

        Assert.AreEqual("FaceFoundRequest", late.Request);
        _ = await client.GetStatisticsAsync(Ct);
    }

    [TestMethod]
    [Timeout(30_000, CooperativeCancellation = true)]
    public async Task SendAsync_WhileTheUserIsAsked_WaitsBeyondTheTimeoutAsync()
    {
        await using FakeVTubeStudio app = await FakeVTubeStudio.StartAsync(Ct);
        _ = app.Answers("PermissionRequest", data: null).Answers("FaceFoundRequest", data: null);
        await using VTubeStudioClient client = await app.ConnectAsync(Ct, options =>
            options.RequestTimeout = TimeSpan.FromMilliseconds(50)
        );

        Task<bool> asked = client.RequestPermissionAsync(PermissionKind.ControlNDISettings, Ct);
        _ = await Assert.ThrowsExactlyAsync<VTubeStudioException>(() =>
            client.IsFaceFoundAsync(Ct)
        );
        Assert.IsFalse(asked.IsCompleted);

        JsonElement request = await app.MessageAsync(Ct);
        await FakeVTubeStudio.SendAsync(
            await app.SocketAsync(Ct),
            $$$"""{"requestID":"{{{request.GetProperty("requestID").GetString()}}}","messageType":"PermissionResponse","data":{"grantSuccess":true,"requestedPermission":"ControlNDISettings","permissions":[]}}""",
            Ct
        );

        Assert.IsTrue(await asked);
        Assert.AreEqual(
            """{"requestedPermission":"ControlNDISettings"}""",
            request.GetProperty("data").GetRawText()
        );
    }

    [TestMethod]
    [Timeout(30_000, CooperativeCancellation = true)]
    public async Task Connection_EndsWhileWaiting_FailsTheRequestAndRaisesDisconnectedAsync()
    {
        await using FakeVTubeStudio app = await FakeVTubeStudio.StartAsync(Ct);
        _ = app.Answers("FaceFoundRequest", data: null);
        await using VTubeStudioClient client = await app.ConnectAsync(Ct);
        TaskCompletionSource ended = new();
        client.Disconnected += (_, _) => ended.TrySetResult();

        Task<bool> waiting = client.IsFaceFoundAsync(Ct);
        _ = await app.MessageAsync(Ct);
        await (await app.SocketAsync(Ct)).CloseOutputAsync(
            WebSocketCloseStatus.NormalClosure,
            statusDescription: null,
            Ct
        );

        _ = await Assert.ThrowsExactlyAsync<VTubeStudioDisconnectedException>(() => waiting);
        await ended.Task.WaitAsync(Ct);
        Assert.IsFalse(client.IsConnected);
        await client.ConnectAsync(Ct);
        _ = await client.GetStatisticsAsync(Ct);
    }

    [TestMethod]
    [Timeout(30_000, CooperativeCancellation = true)]
    public async Task DisposeAsync_WhileConnected_ClosesTheConnectionAsync()
    {
        await using FakeVTubeStudio app = await FakeVTubeStudio.StartAsync(Ct);
        VTubeStudioClient client = await app.ConnectAsync(Ct);

        await client.DisposeAsync();

        await app.ClosedByClient.WaitAsync(Ct);
        _ = await Assert.ThrowsExactlyAsync<ObjectDisposedException>(() =>
            client.GetStatisticsAsync(Ct)
        );
    }

    [TestMethod]
    [Timeout(30_000, CooperativeCancellation = true)]
    public async Task SendAsync_FromManyThreads_MatchesEveryAnswerAsync()
    {
        await using FakeVTubeStudio app = await FakeVTubeStudio.StartAsync(Ct);
        _ = app.Answers("FaceFoundRequest", """{"found":true}""")
            .Answers("StatisticsRequest", """{"uptime":1439384,"framerate":73}""");
        await using VTubeStudioClient client = await app.ConnectAsync(Ct);

        await Parallel.ForAsync(0, 100, Ct, async (_, ct) =>
        {
            Assert.IsTrue(await client.IsFaceFoundAsync(ct));
            StatisticsResponse statistics = await client.GetStatisticsAsync(ct);
            Assert.AreEqual(73, statistics.Framerate);
            Assert.AreEqual(TimeSpan.FromMilliseconds(1_439_384), statistics.Uptime);
        });
    }
}
