using System.Drawing;
using VTubeStudio.Client.Effects;
using VTubeStudio.Client.Events;
using VTubeStudio.Client.Messages;

namespace VTubeStudio.Client.Tests;

/// <summary>
/// Run against a real VTube Studio with a model loaded, and leave everything as it was. README.md says how.
/// </summary>
[TestClass]
[TestCategory("Integration")]
[DoNotParallelize]
public sealed class LiveTests(TestContext testContext)
{
    private const string Parameter = "ClientLiveTest";

    private static VTubeStudioClient? _client;

    private static VTubeStudioClient Client =>
        _client ?? throw new InvalidOperationException("VTube Studio is not connected.");

    private CancellationToken Ct => testContext.CancellationToken;

    [ClassInitialize]
    public static async Task ConnectAsync(TestContext context)
    {
        if (Environment.GetEnvironmentVariable("VTS_LIVE_TESTS") is not "1")
        {
            Assert.Inconclusive("Set VTS_LIVE_TESTS to 1 while VTube Studio runs.");
        }

        VTubeStudioClient client = new(
            new()
            {
                Endpoint = new(
                    Environment.GetEnvironmentVariable("VTS_ENDPOINT") ?? "ws://localhost:8001"
                ),
                PluginName = "VTubeStudio.Client Tests",
                PluginDeveloper = "Agash",
            }
        );
        await client.ConnectAsync(context.CancellationToken);
        string? kept = Environment.GetEnvironmentVariable("VTS_TOKEN");
        string token = await client.SignInAsync(kept, context.CancellationToken);
        if (!token.Equals(kept, StringComparison.Ordinal))
        {
            context.WriteLine($"VTS_TOKEN={token}");
        }

        _client = client;
    }

    [ClassCleanup]
    public static async Task DisconnectAsync()
    {
        if (_client is not null)
        {
            await _client.DisposeAsync();
        }
    }

    [TestMethod]
    [Timeout(60_000, CooperativeCancellation = true)]
    public async Task Discovery_FindsTheAppAsync()
    {
        IReadOnlyList<VTubeStudioInstance> running =
            await new VTubeStudioDiscovery().GetRunningAsync(TimeSpan.FromSeconds(5), Ct);

        VTubeStudioInstance instance = Assert.ContainsSingle(running);
        testContext.WriteLine(instance.ToString());
        Assert.IsTrue(instance.IsApiActive);
        await using VTubeStudioClient client = new(new() { Endpoint = instance.Endpoint });
        await client.ConnectAsync(Ct);
        Assert.IsTrue((await client.GetApiStateAsync(Ct)).Active);
    }

    [TestMethod]
    [Timeout(60_000, CooperativeCancellation = true)]
    public async Task Session_IsReadAsync()
    {
        ApiStateResponse state = await Client.GetApiStateAsync(Ct);
        Assert.IsTrue(state.CurrentSessionAuthenticated);
        StatisticsResponse statistics = await Client.GetStatisticsAsync(Ct);
        testContext.WriteLine(statistics.ToString());
        Assert.IsGreaterThan(TimeSpan.Zero, statistics.Uptime);
        Assert.IsGreaterThan(0, statistics.WindowWidth);
        Assert.AreNotEqual(string.Empty, (await Client.GetFolderInfoAsync(Ct)).Models);
        IReadOnlyList<PermissionInfo> permissions = await Client.GetPermissionsAsync(Ct);
        testContext.WriteLine(string.Join(", ", permissions));
        Assert.Contains(
            permission => permission.Name is PermissionKind.LoadCustomImagesAsItems,
            permissions
        );
        _ = await Client.IsFaceFoundAsync(Ct);
    }

    [TestMethod]
    [Timeout(60_000, CooperativeCancellation = true)]
    public async Task Model_IsReadMovedAndPutBackAsync()
    {
        CurrentModelResponse model = await Client.GetCurrentModelAsync(Ct);
        testContext.WriteLine(model.ToString());
        Assert.IsTrue(model.ModelLoaded, "Load a model first.");
        Assert.Contains(
            available => available.ModelId == model.ModelId && available.ModelLoaded,
            await Client.GetAvailableModelsAsync(Ct)
        );
        TaskCompletionSource<ModelMovedEvent> moved = new();
        await using IAsyncDisposable subscription = await Client.SubscribeAsync<ModelMovedEvent>(
            happened =>
            {
                if (Math.Abs(happened.ModelPosition.PositionX - 0.25) < 0.001)
                {
                    _ = moved.TrySetResult(happened);
                }
            },
            ct: Ct
        );

        _ = await Client.SendAsync(
            new MoveModelRequest { Duration = TimeSpan.FromSeconds(0.3), PositionX = 0.25 },
            Ct
        );

        ModelMovedEvent there = await moved.Task.WaitAsync(Ct);
        Assert.AreEqual(model.ModelPosition.PositionY, there.ModelPosition.PositionY, 0.001);
        _ = await Client.SendAsync(
            new MoveModelRequest { PositionX = model.ModelPosition.PositionX },
            Ct
        );
    }

    [TestMethod]
    [Timeout(60_000, CooperativeCancellation = true)]
    public async Task Hotkeys_AreKnownAndTriggeredAsync()
    {
        IReadOnlyList<Hotkey> hotkeys = await Client.GetHotkeysAsync(ct: Ct);
        testContext.WriteLine(string.Join("\n", hotkeys));
        Assert.IsTrue(hotkeys.All(hotkey => hotkey.Type is not HotkeyAction.Unknown));
        Hotkey expression = hotkeys.First(hotkey => hotkey.Type is HotkeyAction.ToggleExpression);
        TaskCompletionSource<HotkeyTriggeredEvent> triggered = new();
        await using IAsyncDisposable subscription =
            await Client.SubscribeAsync<HotkeyTriggeredEvent>(
                happened => triggered.TrySetResult(happened),
                new HotkeyTriggeredEventConfig { OnlyForAction = HotkeyAction.ToggleExpression },
                Ct
            );

        await Client.TriggerHotkeyAsync(expression.HotkeyId, ct: Ct);

        HotkeyTriggeredEvent seen = await triggered.Task.WaitAsync(Ct);
        Assert.AreEqual(expression.HotkeyId, seen.HotkeyId);
        Assert.AreEqual(HotkeyAction.ToggleExpression, seen.HotkeyAction);
        Assert.IsTrue(seen.HotkeyTriggeredByApi);
        await Client.TriggerHotkeyAsync(expression.HotkeyId, ct: Ct);
    }

    [TestMethod]
    [Timeout(60_000, CooperativeCancellation = true)]
    public async Task Expression_IsTurnedOnAndOffAsync()
    {
        ExpressionInfo expression = (await Client.GetExpressionsAsync(Ct)).First(e => !e.Active);

        await Client.SetExpressionAsync(expression.File, isActive: true, TimeSpan.Zero, Ct);
        ExpressionStateResponse on = await Client.SendAsync(
            new ExpressionStateRequest { ExpressionFile = expression.File, Details = true },
            Ct
        );
        await Client.SetExpressionAsync(expression.File, isActive: false, ct: Ct);

        ExpressionInfo active = Assert.ContainsSingle(on.Expressions);
        testContext.WriteLine(active.ToString());
        Assert.IsTrue(active.Active);
        Assert.IsNotEmpty(active.Parameters);
    }

    [TestMethod]
    [Timeout(60_000, CooperativeCancellation = true)]
    public async Task Parameter_IsCreatedInjectedAndDeletedAsync()
    {
        Assert.IsNotEmpty((await Client.GetInputParametersAsync(Ct)).DefaultParameters);
        Assert.IsNotEmpty(await Client.GetLive2DParametersAsync(Ct));
        _ = await Client.SendAsync(
            new ParameterCreationRequest
            {
                ParameterName = Parameter,
                Explanation = "Can be deleted.",
                Min = -10,
                Max = 10,
                DefaultValue = 1,
            },
            Ct
        );

        await Client.InjectParametersAsync([new() { Id = Parameter, Value = 7 }], ct: Ct);

        // The value is there from the next frame on.
        await foreach (
            TestEvent _ in Client.WatchAsync(
                new TestEventConfig { TestMessageForEvent = "wait" },
                Ct
            )
        )
        {
            break;
        }

        ParameterInfo parameter = await Client.GetParameterAsync(Parameter, Ct);
        await Client.DeleteParameterAsync(Parameter, Ct);
        testContext.WriteLine(parameter.ToString());
        Assert.AreEqual(10, parameter.Max);
        VTubeStudioApiException gone = await Assert.ThrowsExactlyAsync<VTubeStudioApiException>(
            () =>
                Client.GetParameterAsync(Parameter, Ct)
        );
        Assert.AreEqual(VTubeStudioErrorId.ParameterValueRequestParameterNotFound, gone.ErrorId);
    }

    [TestMethod]
    [Timeout(60_000, CooperativeCancellation = true)]
    public async Task ArtMeshes_AreTintedAndFoundAsync()
    {
        ArtMeshListResponse artMeshes = await Client.GetArtMeshesAsync(Ct);
        int tinted = await Client.TintArtMeshesAsync(
            ArtMeshMatcher.All,
            ColorTint.From(Color.Orange),
            Ct
        );
        _ = await Client.TintArtMeshesAsync(ArtMeshMatcher.All, ColorTint.None, Ct);
        Assert.HasCount(tinted, artMeshes.ArtMeshNames);
    }

    [TestMethod]
    [Timeout(60_000, CooperativeCancellation = true)]
    public async Task ArtMeshes_AreFoundAtAPositionAsync()
    {
        CurrentModelResponse model = await Client.GetCurrentModelAsync(Ct);
        ArtMeshAtPositionRequest request = new()
        {
            X = model.ModelPosition.PositionX,
            Y = model.ModelPosition.PositionY,
        };
        try
        {
            ArtMeshAtPositionResponse at = await Client.SendAsync(request, Ct);
            testContext.WriteLine(at.ToString());
            Assert.AreEqual(model.ModelId, at.LoadedModelId);
        }
        catch (VTubeStudioApiException ex)
            when (ex.ErrorId is VTubeStudioErrorId.RequestTypeUnknown)
        {
            Assert.Inconclusive("This VTube Studio does not have the request yet.");
        }
    }

    [TestMethod]
    [Timeout(60_000, CooperativeCancellation = true)]
    public async Task Item_GoesThroughEverythingAsync()
    {
        ItemListResponse list = await Client.SendAsync(
            new ItemListRequest { IncludeAvailableSpots = true, IncludeAvailableItemFiles = true },
            Ct
        );
        Assert.IsTrue(list.CanLoadItemsRightNow);
        Assert.IsNotEmpty(list.AvailableSpots);
        Assert.IsTrue(list.AvailableItemFiles.All(file => file.Type is not ItemType.Unknown));
        ItemFile file = list.AvailableItemFiles.First(f => f.Type is ItemType.AnimationFolder);
        List<ItemEvent> events = [];
        await using IAsyncDisposable subscription = await Client.SubscribeAsync<ItemEvent>(
            events.Add,
            ct: Ct
        );

        string id = (
            await Client.SendAsync(
                new ItemLoadRequest
                {
                    FileName = file.FileName,
                    PositionX = 0.5,
                    PositionY = 0.5,
                    FadeTime = TimeSpan.Zero,
                    UnloadWhenPluginDisconnects = true,
                },
                Ct
            )
        ).InstanceId;
        ItemAnimationControlResponse stopped = await Client.SendAsync(
            new ItemAnimationControlRequest
            {
                ItemInstanceId = id,
                Frame = 0,
                Opacity = 0.5,
                AnimationPlayState = false,
            },
            Ct
        );
        Assert.IsFalse(stopped.AnimationPlaying);
        ItemMoveResponse moved = await Client.SendAsync(
            new ItemMoveRequest
            {
                ItemsToMove =
                [
                    new()
                    {
                        ItemInstanceId = id,
                        PositionX = -0.5,
                        FadeMode = ItemFadeMode.Overshoot,
                        Duration = TimeSpan.FromSeconds(0.2),
                        Flip = true,
                    },
                    new() { ItemInstanceId = "nothing" },
                ],
            },
            Ct
        );
        Assert.IsTrue(moved.MovedItems[0].Success);
        Assert.AreEqual(VTubeStudioErrorId.None, moved.MovedItems[0].ErrorId);
        Assert.AreEqual(
            VTubeStudioErrorId.ItemMoveRequestInstanceIdNotFound,
            moved.MovedItems[1].ErrorId
        );
        string artMesh = (await Client.GetArtMeshesAsync(Ct)).ArtMeshNames[0];
        ItemSortResponse sorted = await Client.SendAsync(
            new ItemSortRequest
            {
                ItemInstanceId = id,
                FrontOn = true,
                Front = ItemLayer.At(artMesh),
            },
            Ct
        );
        Assert.IsTrue(sorted.LoadedModelHadRequestedFrontLayer);
        ItemPinResponse pinned = await Client.SendAsync(
            new ItemPinRequest
            {
                ItemInstanceId = id,
                VertexPinType = PinPlace.Center,
                PinInfo = new() { ArtMeshId = artMesh },
            },
            Ct
        );
        Assert.IsTrue(pinned.IsPinned);
        ItemInstance item = (await Client.GetItemsAsync(Ct)).Single(i => i.InstanceId == id);
        testContext.WriteLine(item.ToString());
        Assert.AreEqual(artMesh, item.PinnedArtMeshId);
        Assert.IsTrue(item.Flipped);
        await Client.UnpinItemAsync(id, Ct);
        Assert.AreEqual(
            id,
            Assert.ContainsSingle(await Client.UnloadItemsAsync([id], Ct)).InstanceId
        );
        _ = await Client.GetStatisticsAsync(Ct);
        testContext.WriteLine(string.Join("\n", events));
        Assert.Contains(e => e.ItemEventType is ItemEventType.Added, events);
        Assert.IsTrue(events.TrueForAll(e => e.ItemEventType is not ItemEventType.Unknown));
    }

    [TestMethod]
    [Timeout(60_000, CooperativeCancellation = true)]
    public async Task Physics_IsReadAndOverriddenAsync()
    {
        ModelPhysicsResponse physics = await Client.GetModelPhysicsAsync(Ct);
        testContext.WriteLine(physics.ToString());
        if (physics is { ModelHasPhysics: true, PhysicsSwitchedOn: true })
        {
            _ = await Client.SendAsync(
                new SetModelPhysicsRequest
                {
                    StrengthOverrides =
                    [
                        new() { Value = 80, Duration = TimeSpan.FromSeconds(0.5) },
                    ],
                },
                Ct
            );
            Assert.IsTrue((await Client.GetModelPhysicsAsync(Ct)).ApiPhysicsOverrideActive);
        }
    }

    [TestMethod]
    [Timeout(60_000, CooperativeCancellation = true)]
    public async Task VisualEffects_AreAllKnownAndChangeAsync()
    {
        PostProcessingListResponse before = await Client.SendAsync(
            new PostProcessingListRequest(),
            Ct
        );
        IReadOnlyList<PostProcessingEffect> effects = await Client.GetVisualEffectsAsync(ct: Ct);
        testContext.WriteLine(
            string.Join(
                ", ",
                effects.Where(e => e.Effect is VisualEffect.Unknown).Select(e => e.InternalId)
            )
        );
        Assert.IsTrue(effects.All(effect => effect.Effect is not VisualEffect.Unknown));
        Assert.IsTrue(
            effects
                .SelectMany(effect => effect.ConfigEntries)
                .All(setting => setting.Type is not PostProcessingSettingType.Unknown)
        );
        _ = await Client.GetVisualEffectPresetsAsync(Ct);
        if (
            before is not { CanSendPostProcessingUpdateRequestRightNow: true, ActiveEffectCount: 0 }
        )
        {
            Assert.Inconclusive("Effects are on, or cannot be changed now.");
        }

        await Client.SetVisualEffectsAsync(
            [BloomEffect.Strength.To(0.5), BloomEffect.MainColorTint.To(Color.Orange)],
            ct: Ct
        );
        PostProcessingEffect bloom = Assert.ContainsSingle(
            await Client.GetVisualEffectsAsync([VisualEffect.Bloom], Ct)
        );
        _ = await Client.SendAsync(
            new PostProcessingUpdateRequest
            {
                PostProcessingOn = before.PostProcessingActive,
                SetAllOtherValuesToDefault = true,
                PostProcessingValues = [BloomEffect.Strength.To(0)],
            },
            Ct
        );
        Assert.IsTrue(bloom.EffectIsActive);
        Assert.AreEqual(
            "FFA500FF",
            bloom.ConfigEntries.Single(s => s.Id == BloomEffect.MainColorTint.Id).ColorValue
        );
    }

    [TestMethod]
    [Timeout(60_000, CooperativeCancellation = true)]
    public async Task SceneLightingAndNdi_AreReadAsync()
    {
        testContext.WriteLine((await Client.GetSceneLightingAsync(Ct)).ToString());
        testContext.WriteLine((await Client.GetNdiConfigAsync(Ct)).ToString());
    }

    [TestMethod]
    [Timeout(60_000, CooperativeCancellation = true)]
    public async Task Ndi_IsTurnedOnAndBackAsync()
    {
        NdiConfigResponse before = await Client.GetNdiConfigAsync(Ct);

        NdiConfigResponse switched = await Client.SetNdiActiveAsync(!before.NdiActive, Ct);

        Assert.AreEqual(before with { NdiActive = !before.NdiActive }, switched);
        Assert.AreEqual(switched, await Client.GetNdiConfigAsync(Ct));
        // VTube Studio takes a new configuration every three seconds.
        await Task.Delay(TimeSpan.FromSeconds(3.5), TimeProvider.System, Ct);
        Assert.AreEqual(before, await Client.SetNdiActiveAsync(before.NdiActive, Ct));
    }

    [TestMethod]
    [Timeout(60_000, CooperativeCancellation = true)]
    public async Task Events_CanAllBeSubscribedAsync()
    {
        await FollowAsync<TestEvent>();
        await FollowAsync<ModelLoadedEvent>();
        await FollowAsync<TrackingStatusChangedEvent>();
        await FollowAsync<BackgroundChangedEvent>();
        await FollowAsync<ModelConfigChangedEvent>();
        await FollowAsync<ModelMovedEvent>();
        await FollowAsync<ModelOutlineEvent>();
        await FollowAsync<HotkeyTriggeredEvent>();
        await FollowAsync<ModelAnimationEvent>();
        await FollowAsync<ItemEvent>();
        await FollowAsync<ModelClickedEvent>();
        await FollowAsync<PostProcessingEvent>();
        await FollowAsync<Live2DCubismEditorConnectedEvent>();
        await FollowAsync<ExpressionToggledEvent>();

        async Task FollowAsync<TEvent>()
            where TEvent : IVTubeStudioEvent<TEvent>
        {
            try
            {
                await using IAsyncDisposable subscription = await Client.SubscribeAsync<TEvent>(
                    happened => testContext.WriteLine($"{happened}"),
                    ct: Ct
                );
            }
            catch (VTubeStudioApiException ex)
                when (ex.ErrorId is VTubeStudioErrorId.EventSubscriptionRequestEventTypeUnknown)
            {
                testContext.WriteLine($"This VTube Studio has no {TEvent.EventName}.");
            }
        }
    }

    [TestMethod]
    [Timeout(60_000, CooperativeCancellation = true)]
    public async Task Model_IsLoadedAgainAsync()
    {
        CurrentModelResponse model = await Client.GetCurrentModelAsync(Ct);
        Assert.IsTrue(model.ModelLoaded, "Load a model first.");
        TaskCompletionSource<ModelLoadedEvent> loaded = new();
        await using IAsyncDisposable subscription = await Client.SubscribeAsync<ModelLoadedEvent>(
            happened =>
            {
                if (happened.ModelLoaded)
                {
                    _ = loaded.TrySetResult(happened);
                }
            },
            ct: Ct
        );

        await Client.LoadModelAsync(model.ModelId, Ct);

        ModelLoadedEvent again = await loaded.Task.WaitAsync(Ct);
        Assert.AreEqual(model.ModelId, again.ModelId);
    }
}
