namespace VTubeStudio.Client.Tests;

[TestClass]
public sealed class SignInTests(TestContext testContext)
{
    private const string Allowed = """{"authenticationToken":"new token"}""";
    private const string SignedIn = """{"authenticated":true,"reason":"Token valid."}""";

    private CancellationToken Ct => testContext.CancellationToken;

    [TestMethod]
    [Timeout(30_000, CooperativeCancellation = true)]
    public async Task SignInAsync_WithKeptToken_DoesNotAskTheUserAsync()
    {
        await using FakeVTubeStudio app = await FakeVTubeStudio.StartAsync(Ct);
        _ = app.Answers("AuthenticationRequest", SignedIn);
        await using VTubeStudioClient client = await app.ConnectAsync(Ct);

        Assert.AreEqual("kept token", await client.SignInAsync("kept token", Ct));

        Assert.AreEqual(
            """{"pluginName":"My Plugin","pluginDeveloper":"Someone","authenticationToken":"kept token"}""",
            await app.RequestAsync(Ct)
        );
    }

    [TestMethod]
    [Timeout(30_000, CooperativeCancellation = true)]
    public async Task SignInAsync_WithoutToken_AsksTheUserAsync()
    {
        await using FakeVTubeStudio app = await FakeVTubeStudio.StartAsync(Ct);
        _ = app.Answers("AuthenticationTokenRequest", Allowed)
            .Answers("AuthenticationRequest", SignedIn);
        await using VTubeStudioClient client = await app.ConnectAsync(Ct, options =>
            options.PluginIcon = new byte[] { 1, 2, 3 }
        );

        Assert.AreEqual("new token", await client.SignInAsync(ct: Ct));

        Assert.AreEqual(
            """{"pluginName":"My Plugin","pluginDeveloper":"Someone","pluginIcon":"AQID"}""",
            await app.RequestAsync(Ct)
        );
    }

    [TestMethod]
    [Timeout(30_000, CooperativeCancellation = true)]
    public async Task SignInAsync_TokenTakenBack_AsksTheUserAgainAsync()
    {
        await using FakeVTubeStudio app = await FakeVTubeStudio.StartAsync(Ct);
        _ = app.Answers("AuthenticationTokenRequest", """{"errorID":50,"message":"Denied."}""")
            .Answers(
                "AuthenticationRequest",
                """{"authenticated":false,"reason":"Token invalid."}"""
            );
        await using VTubeStudioClient client = await app.ConnectAsync(Ct);

        VTubeStudioApiException denied = await Assert.ThrowsExactlyAsync<VTubeStudioApiException>(
            () =>
                client.SignInAsync("old token", Ct)
        );

        Assert.AreEqual(VTubeStudioErrorId.TokenRequestDenied, denied.ErrorId);
    }
}
