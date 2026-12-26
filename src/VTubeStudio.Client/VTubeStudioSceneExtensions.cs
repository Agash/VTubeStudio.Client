using VTubeStudio.Client.Effects;
using VTubeStudio.Client.Messages;

namespace VTubeStudio.Client;

/// <summary>Short forms of the requests about ArtMeshes, items, the lighting, visual effects and NDI.</summary>
public static class VTubeStudioSceneExtensions
{
    /// <param name="client">The client.</param>
    extension(VTubeStudioClient client)
    {
        /// <summary>Asks for the ArtMeshes of the loaded model.</summary>
        /// <param name="ct">Cancels the wait for the answer.</param>
        /// <returns>The answer.</returns>
        public Task<ArtMeshListResponse> GetArtMeshesAsync(CancellationToken ct = default) =>
            client.SendAsync(new ArtMeshListRequest(), ct);

        /// <summary>Tints ArtMeshes of the loaded model. The tint ends with the connection.</summary>
        /// <param name="artMeshes">Which ArtMeshes.</param>
        /// <param name="tint">The tint.</param>
        /// <param name="ct">Cancels the wait for the answer.</param>
        /// <returns>How many were tinted.</returns>
        public async Task<int> TintArtMeshesAsync(
            ArtMeshMatcher artMeshes,
            ColorTint tint,
            CancellationToken ct = default
        ) =>
            (
                await client
                    .SendAsync(
                        new ColorTintRequest { ArtMeshMatcher = artMeshes, ColorTint = tint },
                        ct
                    )
                    .ConfigureAwait(false)
            ).MatchedArtMeshes;

        /// <summary>Asks for the items in the scene.</summary>
        /// <param name="ct">Cancels the wait for the answer.</param>
        /// <returns>The items.</returns>
        public async Task<IReadOnlyList<ItemInstance>> GetItemsAsync(
            CancellationToken ct = default
        ) =>
            (
                await client.SendAsync(new ItemListRequest(), ct).ConfigureAwait(false)
            ).ItemInstancesInScene;

        /// <summary>Asks for the item files. VTube Studio reads them from disk, which can make it stutter.</summary>
        /// <param name="ct">Cancels the wait for the answer.</param>
        /// <returns>The item files.</returns>
        public async Task<IReadOnlyList<ItemFile>> GetItemFilesAsync(
            CancellationToken ct = default
        ) =>
            (
                await client
                    .SendAsync(
                        new ItemListRequest
                        {
                            IncludeItemInstancesInScene = false,
                            IncludeAvailableItemFiles = true,
                        },
                        ct
                    )
                    .ConfigureAwait(false)
            ).AvailableItemFiles;

        /// <summary>Takes items out of the scene, whoever loaded them.</summary>
        /// <param name="instanceIds">The items' ids.</param>
        /// <param name="ct">Cancels the wait for the answer.</param>
        /// <returns>The items.</returns>
        public async Task<IReadOnlyList<UnloadedItem>> UnloadItemsAsync(
            IReadOnlyList<string> instanceIds,
            CancellationToken ct = default
        ) =>
            (
                await client
                    .SendAsync(
                        new ItemUnloadRequest
                        {
                            InstanceIds = instanceIds,
                            AllowUnloadingItemsLoadedByUserOrOtherPlugins = true,
                        },
                        ct
                    )
                    .ConfigureAwait(false)
            ).UnloadedItems;

        /// <summary>Takes an item off the model.</summary>
        /// <param name="itemInstanceId">The item's id.</param>
        /// <param name="ct">Cancels the wait for the answer.</param>
        /// <returns>A task that ends when VTube Studio has confirmed it.</returns>
        public Task UnpinItemAsync(string itemInstanceId, CancellationToken ct = default) =>
            client.SendAsync(
                new ItemPinRequest { ItemInstanceId = itemInstanceId, Pin = false },
                ct
            );

        /// <summary>Asks for the scene lighting.</summary>
        /// <param name="ct">Cancels the wait for the answer.</param>
        /// <returns>The answer.</returns>
        public Task<SceneLightingResponse> GetSceneLightingAsync(CancellationToken ct = default) =>
            client.SendAsync(new SceneLightingRequest(), ct);

        /// <summary>Asks for the visual effects and their settings.</summary>
        /// <param name="effects">The effects to ask for, or null for all.</param>
        /// <param name="ct">Cancels the wait for the answer.</param>
        /// <returns>The effects.</returns>
        public async Task<IReadOnlyList<PostProcessingEffect>> GetVisualEffectsAsync(
            IReadOnlyList<VisualEffect>? effects = null,
            CancellationToken ct = default
        ) =>
            (
                await client
                    .SendAsync(
                        new PostProcessingListRequest
                        {
                            FillPostProcessingEffectsArray = true,
                            EffectIdFilter = effects ?? [],
                        },
                        ct
                    )
                    .ConfigureAwait(false)
            ).PostProcessingEffects;

        /// <summary>Asks for the presets of the visual effects.</summary>
        /// <param name="ct">Cancels the wait for the answer.</param>
        /// <returns>Their names.</returns>
        public async Task<IReadOnlyList<string>> GetVisualEffectPresetsAsync(
            CancellationToken ct = default
        ) =>
            (
                await client
                    .SendAsync(
                        new PostProcessingListRequest { FillPostProcessingPresetsArray = true },
                        ct
                    )
                    .ConfigureAwait(false)
            ).PostProcessingPresets;

        /// <summary>Turns the visual effects on and sets values of them.</summary>
        /// <param name="values">The values, such as <c>BloomEffect.Strength.To(0.5)</c>.</param>
        /// <param name="fadeTime">How long the change takes, up to 2 seconds.</param>
        /// <param name="ct">Cancels the wait for the answer.</param>
        /// <returns>A task that ends when VTube Studio has confirmed it.</returns>
        public Task SetVisualEffectsAsync(
            IReadOnlyList<EffectValue> values,
            TimeSpan fadeTime = default,
            CancellationToken ct = default
        ) =>
            client.SendAsync(
                new PostProcessingUpdateRequest
                {
                    PostProcessingOn = true,
                    PostProcessingValues = values,
                    FadeTime = fadeTime,
                },
                ct
            );

        /// <summary>Turns the visual effects on and sets a preset.</summary>
        /// <param name="preset">The preset's name.</param>
        /// <param name="fadeTime">How long the change takes, up to 2 seconds.</param>
        /// <param name="ct">Cancels the wait for the answer.</param>
        /// <returns>A task that ends when VTube Studio has confirmed it.</returns>
        public Task LoadVisualEffectPresetAsync(
            string preset,
            TimeSpan fadeTime = default,
            CancellationToken ct = default
        ) =>
            client.SendAsync(
                new PostProcessingUpdateRequest
                {
                    PostProcessingOn = true,
                    PresetToSet = preset,
                    FadeTime = fadeTime,
                },
                ct
            );

        /// <summary>Turns the visual effects off.</summary>
        /// <param name="fadeTime">How long the change takes, up to 2 seconds.</param>
        /// <param name="ct">Cancels the wait for the answer.</param>
        /// <returns>A task that ends when VTube Studio has confirmed it.</returns>
        public Task TurnOffVisualEffectsAsync(
            TimeSpan fadeTime = default,
            CancellationToken ct = default
        ) =>
            client.SendAsync(
                new PostProcessingUpdateRequest { PostProcessingOn = false, FadeTime = fadeTime },
                ct
            );

        /// <summary>Asks for the NDI settings.</summary>
        /// <param name="ct">Cancels the wait for the answer.</param>
        /// <returns>The answer.</returns>
        public Task<NdiConfigResponse> GetNdiConfigAsync(CancellationToken ct = default) =>
            client.SendAsync(new NdiConfigRequest(), ct);

        /// <summary>Turns NDI on or off and keeps the other NDI settings.</summary>
        /// <param name="isActive">Whether VTube Studio sends NDI.</param>
        /// <param name="ct">Cancels the wait for the answer.</param>
        /// <returns>The settings.</returns>
        public async Task<NdiConfigResponse> SetNdiActiveAsync(
            bool isActive,
            CancellationToken ct = default
        )
        {
            NdiConfigResponse config = await client.GetNdiConfigAsync(ct).ConfigureAwait(false);
            NdiConfigResponse switched = await client
                .SendAsync(
                    new SetNdiConfigRequest
                    {
                        NdiActive = isActive,
                        UseNdi5 = config.UseNdi5,
                        UseCustomResolution = config.UseCustomResolution,
                    },
                    ct
                )
                .ConfigureAwait(false);

            // The answer repeats the request, which leaves the size out.
            return switched with
            {
                CustomWidth = config.CustomWidth,
                CustomHeight = config.CustomHeight,
            };
        }
    }
}
