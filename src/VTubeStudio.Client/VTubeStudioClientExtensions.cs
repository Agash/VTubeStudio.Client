using VTubeStudio.Client.Messages;

namespace VTubeStudio.Client;

/// <summary>Short forms of the requests about VTube Studio itself, models, hotkeys, expressions and parameters.</summary>
public static class VTubeStudioClientExtensions
{
    /// <param name="client">The client.</param>
    extension(VTubeStudioClient client)
    {
        /// <summary>Asks whether the API is on and this connection signed in. Needs no sign-in.</summary>
        /// <param name="ct">Cancels the wait for the answer.</param>
        /// <returns>The answer.</returns>
        public Task<ApiStateResponse> GetApiStateAsync(CancellationToken ct = default) =>
            client.SendAsync(new ApiStateRequest(), ct);

        /// <summary>Asks how VTube Studio runs.</summary>
        /// <param name="ct">Cancels the wait for the answer.</param>
        /// <returns>The answer.</returns>
        public Task<StatisticsResponse> GetStatisticsAsync(CancellationToken ct = default) =>
            client.SendAsync(new StatisticsRequest(), ct);

        /// <summary>Asks for the names of VTube Studio's folders.</summary>
        /// <param name="ct">Cancels the wait for the answer.</param>
        /// <returns>The answer.</returns>
        public Task<FolderInfoResponse> GetFolderInfoAsync(CancellationToken ct = default) =>
            client.SendAsync(new FolderInfoRequest(), ct);

        /// <summary>Asks which permissions there are and which this plugin has.</summary>
        /// <param name="ct">Cancels the wait for the answer.</param>
        /// <returns>The permissions.</returns>
        public async Task<IReadOnlyList<PermissionInfo>> GetPermissionsAsync(
            CancellationToken ct = default
        ) =>
            (await client.SendAsync(new PermissionRequest(), ct).ConfigureAwait(false)).Permissions;

        /// <summary>Asks the user for a permission, and waits for them.</summary>
        /// <param name="permission">The permission.</param>
        /// <param name="ct">Cancels the wait for the answer.</param>
        /// <returns>Whether the user granted it.</returns>
        public async Task<bool> RequestPermissionAsync(
            PermissionKind permission,
            CancellationToken ct = default
        ) =>
            (
                await client
                    .SendAsync(new PermissionRequest { RequestedPermission = permission }, ct)
                    .ConfigureAwait(false)
            ).GrantSuccess;

        /// <summary>Asks whether the tracker sees a face.</summary>
        /// <param name="ct">Cancels the wait for the answer.</param>
        /// <returns>Whether it does.</returns>
        public async Task<bool> IsFaceFoundAsync(CancellationToken ct = default) =>
            (await client.SendAsync(new FaceFoundRequest(), ct).ConfigureAwait(false)).Found;

        /// <summary>Asks about the loaded model.</summary>
        /// <param name="ct">Cancels the wait for the answer.</param>
        /// <returns>The answer.</returns>
        public Task<CurrentModelResponse> GetCurrentModelAsync(CancellationToken ct = default) =>
            client.SendAsync(new CurrentModelRequest(), ct);

        /// <summary>Asks for the models that can be loaded.</summary>
        /// <param name="ct">Cancels the wait for the answer.</param>
        /// <returns>The models.</returns>
        public async Task<IReadOnlyList<AvailableModel>> GetAvailableModelsAsync(
            CancellationToken ct = default
        ) =>
            (
                await client.SendAsync(new AvailableModelsRequest(), ct).ConfigureAwait(false)
            ).AvailableModels;

        /// <summary>Loads a model. VTube Studio accepts one every two seconds.</summary>
        /// <param name="modelId">The model's id.</param>
        /// <param name="ct">Cancels the wait for the answer.</param>
        /// <returns>A task that ends when VTube Studio has confirmed it.</returns>
        public Task LoadModelAsync(string modelId, CancellationToken ct = default) =>
            client.SendAsync(new ModelLoadRequest { ModelId = modelId }, ct);

        /// <summary>Unloads the model.</summary>
        /// <param name="ct">Cancels the wait for the answer.</param>
        /// <returns>A task that ends when VTube Studio has confirmed it.</returns>
        public Task UnloadModelAsync(CancellationToken ct = default) =>
            client.SendAsync(new ModelLoadRequest { ModelId = string.Empty }, ct);

        /// <summary>Asks for the physics settings of the loaded model.</summary>
        /// <param name="ct">Cancels the wait for the answer.</param>
        /// <returns>The answer.</returns>
        public Task<ModelPhysicsResponse> GetModelPhysicsAsync(CancellationToken ct = default) =>
            client.SendAsync(new ModelPhysicsRequest(), ct);

        /// <summary>Asks for the hotkeys of a model.</summary>
        /// <param name="modelId">The model's id, or null for the loaded one.</param>
        /// <param name="ct">Cancels the wait for the answer.</param>
        /// <returns>The hotkeys.</returns>
        public async Task<IReadOnlyList<Hotkey>> GetHotkeysAsync(
            string? modelId = null,
            CancellationToken ct = default
        ) =>
            (
                await client
                    .SendAsync(new HotkeysRequest { ModelId = modelId }, ct)
                    .ConfigureAwait(false)
            ).AvailableHotkeys;

        /// <summary>Triggers a hotkey.</summary>
        /// <param name="idOrName">The hotkey's id or name.</param>
        /// <param name="itemInstanceId">The id of a loaded Live2D item to trigger it in, or null for the model.</param>
        /// <param name="ct">Cancels the wait for the answer.</param>
        /// <returns>A task that ends when VTube Studio has confirmed it.</returns>
        public Task TriggerHotkeyAsync(
            string idOrName,
            string? itemInstanceId = null,
            CancellationToken ct = default
        ) =>
            client.SendAsync(
                new HotkeyTriggerRequest { HotkeyId = idOrName, ItemInstanceId = itemInstanceId },
                ct
            );

        /// <summary>Asks which expressions the loaded model has and which are on.</summary>
        /// <param name="ct">Cancels the wait for the answer.</param>
        /// <returns>The expressions.</returns>
        public async Task<IReadOnlyList<ExpressionInfo>> GetExpressionsAsync(
            CancellationToken ct = default
        ) =>
            (
                await client.SendAsync(new ExpressionStateRequest(), ct).ConfigureAwait(false)
            ).Expressions;

        /// <summary>Turns an expression on or off.</summary>
        /// <param name="expressionFile">The expression's file.</param>
        /// <param name="isActive">Whether it is on.</param>
        /// <param name="fadeTime">How long it fades in, up to 2 seconds, or null for a quarter of a second.</param>
        /// <param name="ct">Cancels the wait for the answer.</param>
        /// <returns>A task that ends when VTube Studio has confirmed it.</returns>
        public Task SetExpressionAsync(
            string expressionFile,
            bool isActive,
            TimeSpan? fadeTime = null,
            CancellationToken ct = default
        ) =>
            client.SendAsync(
                new ExpressionActivationRequest
                {
                    ExpressionFile = expressionFile,
                    Active = isActive,
                    FadeTime = fadeTime,
                },
                ct
            );

        /// <summary>Asks for the tracking parameters. The answer is large: do not ask for it with every frame.</summary>
        /// <param name="ct">Cancels the wait for the answer.</param>
        /// <returns>The answer.</returns>
        public Task<InputParameterListResponse> GetInputParametersAsync(
            CancellationToken ct = default
        ) => client.SendAsync(new InputParameterListRequest(), ct);

        /// <summary>Asks for the Live2D parameters of the loaded model.</summary>
        /// <param name="ct">Cancels the wait for the answer.</param>
        /// <returns>The parameters.</returns>
        public async Task<IReadOnlyList<ParameterInfo>> GetLive2DParametersAsync(
            CancellationToken ct = default
        ) =>
            (
                await client.SendAsync(new Live2DParameterListRequest(), ct).ConfigureAwait(false)
            ).Parameters;

        /// <summary>Asks for one tracking parameter.</summary>
        /// <param name="name">The parameter's name.</param>
        /// <param name="ct">Cancels the wait for the answer.</param>
        /// <returns>The answer.</returns>
        public Task<ParameterInfo> GetParameterAsync(string name, CancellationToken ct = default) =>
            client.SendAsync(new ParameterValueRequest { Name = name }, ct);

        /// <summary>Deletes a tracking parameter this plugin has created.</summary>
        /// <param name="name">The parameter's name.</param>
        /// <param name="ct">Cancels the wait for the answer.</param>
        /// <returns>A task that ends when VTube Studio has confirmed it.</returns>
        public Task DeleteParameterAsync(string name, CancellationToken ct = default) =>
            client.SendAsync(new ParameterDeletionRequest { ParameterName = name }, ct);

        /// <summary>Gives tracking parameters values. VTube Studio lets go of a value about a second after it was last sent.</summary>
        /// <param name="values">The values.</param>
        /// <param name="mode">How they are applied.</param>
        /// <param name="ct">Cancels the wait for the answer.</param>
        /// <returns>A task that ends when VTube Studio has confirmed it.</returns>
        public Task InjectParametersAsync(
            IReadOnlyList<ParameterValue> values,
            ParameterMode mode = ParameterMode.Set,
            CancellationToken ct = default
        ) =>
            client.SendAsync(
                new InjectParameterDataRequest { ParameterValues = values, Mode = mode },
                ct
            );
    }
}
