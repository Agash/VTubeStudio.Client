using System.Drawing;
using VTubeStudio.Client.Effects;
using VTubeStudio.Client.Messages;

namespace VTubeStudio.Client.Tests;

/// <summary>The messages are those of VTube Studio's documentation.</summary>
[TestClass]
public sealed class MessageTests(TestContext testContext)
{
    private CancellationToken Ct => testContext.CancellationToken;

    [TestMethod]
    [Timeout(30_000, CooperativeCancellation = true)]
    public async Task Requests_AsDocumented_AreWrittenAsync()
    {
        await using FakeVTubeStudio app = await FakeVTubeStudio.StartAsync(Ct);
        await using VTubeStudioClient client = await app.ConnectAsync(Ct);

        async Task IsSentAsAsync<TResponse>(VTubeStudioRequest<TResponse> request, string expected)
        {
            _ = await client.SendAsync(request, Ct);
            Assert.AreEqual(expected, await app.RequestAsync(Ct));
        }

        await IsSentAsAsync(
            new MoveModelRequest
            {
                Duration = TimeSpan.FromSeconds(0.2),
                PositionX = 0.1,
                Size = -22.5,
            },
            """{"timeInSeconds":0.2,"valuesAreRelativeToModel":false,"positionX":0.1,"size":-22.5}"""
        );
        await IsSentAsAsync(
            new SetModelPhysicsRequest
            {
                StrengthOverrides =
                [
                    new()
                    {
                        GroupId = "PhysicsSetting1",
                        Value = 1.5,
                        Duration = TimeSpan.FromSeconds(2),
                    },
                    new() { Value = 50 },
                ],
            },
            """{"strengthOverrides":[{"id":"PhysicsSetting1","value":1.5,"overrideSeconds":2,"setBaseValue":false},{"value":50,"overrideSeconds":5,"setBaseValue":true}],"windOverrides":[]}"""
        );
        await IsSentAsAsync(
            new InjectParameterDataRequest
            {
                Mode = ParameterMode.Add,
                ParameterValues =
                [
                    new()
                    {
                        Id = "FaceAngleX",
                        Value = 12.31,
                        Weight = 0.8,
                    },
                ],
            },
            """{"faceFound":false,"mode":"Add","parameterValues":[{"id":"FaceAngleX","value":12.31,"weight":0.8}]}"""
        );
        await IsSentAsAsync(
            new ColorTintRequest
            {
                ColorTint = ColorTint.From(Color.FromArgb(255, 150, 0)),
                ArtMeshMatcher = ArtMeshMatcher.All,
            },
            """{"colorTint":{"colorR":255,"colorG":150,"colorB":0,"colorA":255,"mixWithSceneLightingColor":1},"artMeshMatcher":{"tintAll":true,"artMeshNumber":[],"nameExact":[],"nameContains":[],"tagExact":[],"tagContains":[],"artMeshGroupIDExact":[]}}"""
        );
        await IsSentAsAsync(
            new SetNdiConfigRequest
            {
                NdiActive = true,
                UseNdi5 = true,
                UseCustomResolution = false,
            },
            """{"ndiActive":true,"useNDI5":true,"useCustomResolution":false,"customWidthNDI":-1,"customHeightNDI":-1,"setNewConfig":true}"""
        );
        await IsSentAsAsync(
            new ItemAnimationControlRequest { ItemInstanceId = "i", AutoStopFrames = [0, 7] },
            """{"itemInstanceID":"i","autoStopFrames":[0,7],"setAutoStopFrames":true,"setAnimationPlayState":false}"""
        );
        await IsSentAsAsync(
            new ItemMoveRequest
            {
                ItemsToMove =
                [
                    new()
                    {
                        ItemInstanceId = "i",
                        Duration = TimeSpan.FromSeconds(1),
                        FadeMode = ItemFadeMode.EaseOut,
                        Flip = false,
                    },
                ],
            },
            """{"itemsToMove":[{"itemInstanceID":"i","timeInSeconds":1,"fadeMode":"EaseOut","flip":false,"userCanStop":false,"setFlip":true}]}"""
        );
        await IsSentAsAsync(
            new ItemSortRequest
            {
                ItemInstanceId = "i",
                FrontOn = true,
                BackOn = true,
                Front = ItemLayer.At("D_FACE"),
                Back = ItemLayer.FullyInBack,
            },
            """{"itemInstanceID":"i","frontOn":true,"backOn":true,"setSplitPoint":"Unchanged","setFrontOrder":"UseArtMeshID","setBackOrder":"UseSpecialID","withinModelOrderFront":"D_FACE","withinModelOrderBack":"FullyInBack"}"""
        );
        await IsSentAsAsync(
            new PostProcessingUpdateRequest
            {
                PostProcessingOn = true,
                FadeTime = TimeSpan.FromSeconds(1.3),
                PostProcessingValues =
                [
                    BloomEffect.Strength.To(0.5),
                    BloomEffect.MainColorTint.To(Color.FromArgb(0x80, 0x62, 0x15, 0x9B)),
                    BloomEffect.StreakVertical.To(isOn: true),
                ],
            },
            """{"postProcessingOn":true,"postProcessingFadeTime":1.3,"setAllOtherValuesToDefault":false,"usingRestrictedEffects":false,"postProcessingValues":[{"configID":"Bloom_Strength","configValue":"0.5"},{"configID":"Bloom_MainColorTint","configValue":"62159B80"},{"configID":"Bloom_StreakVertical","configValue":"true"}],"setPostProcessingPreset":false,"setPostProcessingValues":true,"randomizeAll":false}"""
        );
        await IsSentAsAsync(
            new ItemLoadRequest { FileName = "a-picture.png", CustomData = new byte[] { 1, 2, 3 } },
            """{"fileName":"a-picture.png","failIfOrderTaken":false,"smoothing":0,"censored":false,"flipped":false,"locked":false,"unloadWhenPluginDisconnects":false,"customDataBase64":"AQID"}"""
        );
    }

    [TestMethod]
    [Timeout(30_000, CooperativeCancellation = true)]
    public async Task Answers_AsDocumented_AreReadAsync()
    {
        await using FakeVTubeStudio app = await FakeVTubeStudio.StartAsync(Ct);
        _ = app.Answers(
                "HotkeysInCurrentModelRequest",
                """{"modelLoaded":true,"modelName":"Akari","modelID":"m","availableHotkeys":[{"name":"wave","type":"TriggerAnimation","description":"Triggers an animation","file":"a.motion3.json","hotkeyID":"h","keyCombination":[],"onScreenButtonID":3},{"name":"new","type":"FutureAction","description":"Future","file":"","hotkeyID":"h2","keyCombination":[],"onScreenButtonID":-1}]}"""
            )
            .Answers(
                "ExpressionStateRequest",
                """{"modelLoaded":true,"modelName":"Akari","modelID":"m","expressions":[{"name":"cry","file":"cry.exp3.json","active":true,"deactivateWhenKeyIsLetGo":false,"autoDeactivateAfterSeconds":true,"secondsRemaining":1.5,"secondsSinceLastActive":0,"usedInHotkeys":[{"name":"c","id":"h"}],"parameters":[{"name":"ParamTear","value":1}]}]}"""
            )
            .Answers(
                "ItemListRequest",
                """{"itemsInSceneCount":1,"totalItemsAllowedCount":60,"canLoadItemsRightNow":true,"availableSpots":[-1,3],"itemInstancesInScene":[{"fileName":"Ribbon","instanceID":"i","order":1,"type":"Live2D","frameCount":-1,"currentFrame":-1,"pinnedToModel":true,"pinnedModelID":"m","pinnedArtMeshID":"D_FACE_00"}],"availableItemFiles":[]}"""
            )
            .Answers(
                "ItemMoveRequest",
                """{"movedItems":[{"itemInstanceID":"i","success":true,"errorID":-1},{"itemInstanceID":"j","success":false,"errorID":900}]}"""
            )
            .Answers(
                "PostProcessingListRequest",
                """{"postProcessingSupported":true,"postProcessingEffects":[{"internalID":"b","enumID":"Bloom","explanation":"Bloom","effectIsActive":true,"effectIsRestricted":false,"configEntries":[{"internalID":"s","enumID":"Bloom_Strength","explanation":"Effect on/off","type":"Float","activationConfig":true,"floatValue":0.5,"floatMin":0,"floatMax":1,"floatDefault":0}]}],"postProcessingPresets":["night"]}"""
            );
        await using VTubeStudioClient client = await app.ConnectAsync(Ct);

        IReadOnlyList<Hotkey> hotkeys = await client.GetHotkeysAsync(ct: Ct);
        Assert.AreEqual(HotkeyAction.TriggerAnimation, hotkeys[0].Type);
        Assert.AreEqual(3, hotkeys[0].OnScreenButtonId);
        Assert.AreEqual(HotkeyAction.Unknown, hotkeys[1].Type);
        Assert.AreEqual("Future", hotkeys[1].Description);

        ExpressionInfo expression = Assert.ContainsSingle(await client.GetExpressionsAsync(Ct));
        Assert.IsTrue(expression.AutoDeactivates);
        Assert.AreEqual(TimeSpan.FromSeconds(1.5), expression.TimeRemaining);
        Assert.AreEqual("h", Assert.ContainsSingle(expression.UsedInHotkeys).Id);

        ItemInstance item = Assert.ContainsSingle(await client.GetItemsAsync(Ct));
        Assert.AreEqual(ItemType.Live2D, item.Type);
        Assert.AreEqual("D_FACE_00", item.PinnedArtMeshId);

        ItemMoveResponse moved = await client.SendAsync(
            new ItemMoveRequest { ItemsToMove = [] },
            Ct
        );
        Assert.AreEqual(VTubeStudioErrorId.None, moved.MovedItems[0].ErrorId);
        Assert.AreEqual(
            VTubeStudioErrorId.ItemMoveRequestInstanceIdNotFound,
            moved.MovedItems[1].ErrorId
        );

        PostProcessingEffect effect = Assert.ContainsSingle(
            await client.GetVisualEffectsAsync([VisualEffect.Bloom], Ct)
        );
        Assert.AreEqual(VisualEffect.Bloom, effect.Effect);
        PostProcessingSetting setting = Assert.ContainsSingle(effect.ConfigEntries);
        Assert.AreEqual(BloomEffect.Strength.Id, setting.Id);
        Assert.AreEqual(PostProcessingSettingType.Float, setting.Type);
        Assert.AreEqual(0.5, setting.FloatValue);
    }

    [TestMethod]
    [Timeout(30_000, CooperativeCancellation = true)]
    public async Task SetNdiActiveAsync_KeepsTheOtherSettingsAsync()
    {
        await using FakeVTubeStudio app = await FakeVTubeStudio.StartAsync(Ct);
        _ = app.Answers(
            "NDIConfigRequest",
            """{"setNewConfig":false,"ndiActive":false,"useNDI5":true,"useCustomResolution":true,"customWidthNDI":1024,"customHeightNDI":512}"""
        );
        await using VTubeStudioClient client = await app.ConnectAsync(Ct);

        _ = await client.SetNdiActiveAsync(isActive: true, Ct);

        Assert.AreEqual("{}", await app.RequestAsync(Ct));
        Assert.AreEqual(
            """{"ndiActive":true,"useNDI5":true,"useCustomResolution":true,"customWidthNDI":-1,"customHeightNDI":-1,"setNewConfig":true}""",
            await app.RequestAsync(Ct)
        );
    }
}
