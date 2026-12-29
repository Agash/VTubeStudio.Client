using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using VTubeStudio.Client.Effects;
using VTubeStudio.Client.Events;
using VTubeStudio.Client.Internal;
using VTubeStudio.Client.Messages;

namespace VTubeStudio.Client.Serialization;

[JsonSourceGenerationOptions(
    JsonSerializerDefaults.Web,
    AllowDuplicateProperties = false,
    Converters = [
        typeof(LenientEnumConverter<AnimationEventType>),
        typeof(LenientEnumConverter<HotkeyAction>),
        typeof(LenientEnumConverter<ItemEventType>),
        typeof(LenientEnumConverter<ItemFadeMode>),
        typeof(LenientEnumConverter<ItemType>),
        typeof(LenientEnumConverter<ParameterMode>),
        typeof(LenientEnumConverter<PermissionKind>),
        typeof(LenientEnumConverter<PinAngle>),
        typeof(LenientEnumConverter<PinPlace>),
        typeof(LenientEnumConverter<PinSize>),
        typeof(LenientEnumConverter<PostProcessingSettingType>),
        typeof(LenientEnumConverter<VisualEffect>),
        typeof(SecondsConverter),
    ],
    DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
    NumberHandling = JsonNumberHandling.Strict,
    PropertyNameCaseInsensitive = false,
    RespectNullableAnnotations = true,
    RespectRequiredConstructorParameters = true
)]
[JsonSerializable(typeof(ApiErrorData))]
[JsonSerializable(typeof(ApiStateRequest))]
[JsonSerializable(typeof(ApiStateResponse))]
[JsonSerializable(typeof(ArtMeshAtPositionRequest))]
[JsonSerializable(typeof(ArtMeshAtPositionResponse))]
[JsonSerializable(typeof(ArtMeshListRequest))]
[JsonSerializable(typeof(ArtMeshListResponse))]
[JsonSerializable(typeof(ArtMeshOutlineEvent))]
[JsonSerializable(typeof(ArtMeshOutlineEventConfig))]
[JsonSerializable(typeof(ArtMeshSelectionRequest))]
[JsonSerializable(typeof(ArtMeshSelectionResponse))]
[JsonSerializable(typeof(ArtMeshTrackingEvent))]
[JsonSerializable(typeof(ArtMeshTrackingEventConfig))]
[JsonSerializable(typeof(AuthenticationRequest))]
[JsonSerializable(typeof(AuthenticationResponse))]
[JsonSerializable(typeof(AuthenticationTokenRequest))]
[JsonSerializable(typeof(AuthenticationTokenResponse))]
[JsonSerializable(typeof(AvailableModelsRequest))]
[JsonSerializable(typeof(AvailableModelsResponse))]
[JsonSerializable(typeof(BackgroundChangedEvent))]
[JsonSerializable(typeof(ColorTintRequest))]
[JsonSerializable(typeof(ColorTintResponse))]
[JsonSerializable(typeof(CurrentModelRequest))]
[JsonSerializable(typeof(CurrentModelResponse))]
[JsonSerializable(typeof(EmptyResponse))]
[JsonSerializable(typeof(EventSubscriptionResponse))]
[JsonSerializable(typeof(ExpressionActivationRequest))]
[JsonSerializable(typeof(ExpressionStateRequest))]
[JsonSerializable(typeof(ExpressionStateResponse))]
[JsonSerializable(typeof(ExpressionToggledEvent))]
[JsonSerializable(typeof(ExpressionToggledEventConfig))]
[JsonSerializable(typeof(FaceFoundRequest))]
[JsonSerializable(typeof(FaceFoundResponse))]
[JsonSerializable(typeof(FolderInfoRequest))]
[JsonSerializable(typeof(FolderInfoResponse))]
[JsonSerializable(typeof(HotkeyTriggerRequest))]
[JsonSerializable(typeof(HotkeyTriggerResponse))]
[JsonSerializable(typeof(HotkeyTriggeredEvent))]
[JsonSerializable(typeof(HotkeyTriggeredEventConfig))]
[JsonSerializable(typeof(HotkeysRequest))]
[JsonSerializable(typeof(HotkeysResponse))]
[JsonSerializable(typeof(InjectParameterDataRequest))]
[JsonSerializable(typeof(InputParameterListRequest))]
[JsonSerializable(typeof(InputParameterListResponse))]
[JsonSerializable(typeof(InstanceAnnouncement))]
[JsonSerializable(typeof(ItemAnimationControlRequest))]
[JsonSerializable(typeof(ItemAnimationControlResponse))]
[JsonSerializable(typeof(ItemEvent))]
[JsonSerializable(typeof(ItemEventConfig))]
[JsonSerializable(typeof(ItemListRequest))]
[JsonSerializable(typeof(ItemListResponse))]
[JsonSerializable(typeof(ItemLoadRequest))]
[JsonSerializable(typeof(ItemLoadResponse))]
[JsonSerializable(typeof(ItemMoveRequest))]
[JsonSerializable(typeof(ItemMoveResponse))]
[JsonSerializable(typeof(ItemPinRequest))]
[JsonSerializable(typeof(ItemPinResponse))]
[JsonSerializable(typeof(ItemSortRequest))]
[JsonSerializable(typeof(ItemSortResponse))]
[JsonSerializable(typeof(ItemUnloadRequest))]
[JsonSerializable(typeof(ItemUnloadResponse))]
[JsonSerializable(typeof(Live2DCubismEditorConnectedEvent))]
[JsonSerializable(typeof(Live2DParameterListRequest))]
[JsonSerializable(typeof(Live2DParameterListResponse))]
[JsonSerializable(typeof(ModelAnimationEvent))]
[JsonSerializable(typeof(ModelAnimationEventConfig))]
[JsonSerializable(typeof(ModelClickedEvent))]
[JsonSerializable(typeof(ModelClickedEventConfig))]
[JsonSerializable(typeof(ModelConfigChangedEvent))]
[JsonSerializable(typeof(ModelLoadRequest))]
[JsonSerializable(typeof(ModelLoadResponse))]
[JsonSerializable(typeof(ModelLoadedEvent))]
[JsonSerializable(typeof(ModelLoadedEventConfig))]
[JsonSerializable(typeof(ModelMovedEvent))]
[JsonSerializable(typeof(ModelOutlineEvent))]
[JsonSerializable(typeof(ModelOutlineEventConfig))]
[JsonSerializable(typeof(ModelPhysicsRequest))]
[JsonSerializable(typeof(ModelPhysicsResponse))]
[JsonSerializable(typeof(MoveModelRequest))]
[JsonSerializable(typeof(NdiConfigRequest))]
[JsonSerializable(typeof(NdiConfigResponse))]
[JsonSerializable(typeof(ParameterCreationRequest))]
[JsonSerializable(typeof(ParameterCreationResponse))]
[JsonSerializable(typeof(ParameterDeletionRequest))]
[JsonSerializable(typeof(ParameterDeletionResponse))]
[JsonSerializable(typeof(ParameterInfo))]
[JsonSerializable(typeof(ParameterValueRequest))]
[JsonSerializable(typeof(PermissionRequest))]
[JsonSerializable(typeof(PermissionResponse))]
[JsonSerializable(typeof(PostProcessingEvent))]
[JsonSerializable(typeof(PostProcessingListRequest))]
[JsonSerializable(typeof(PostProcessingListResponse))]
[JsonSerializable(typeof(PostProcessingUpdateRequest))]
[JsonSerializable(typeof(PostProcessingUpdateResponse))]
[JsonSerializable(typeof(SceneLightingRequest))]
[JsonSerializable(typeof(SceneLightingResponse))]
[JsonSerializable(typeof(SetModelPhysicsRequest))]
[JsonSerializable(typeof(SetNdiConfigRequest))]
[JsonSerializable(typeof(StatisticsRequest))]
[JsonSerializable(typeof(StatisticsResponse))]
[JsonSerializable(typeof(TestEvent))]
[JsonSerializable(typeof(TestEventConfig))]
[JsonSerializable(typeof(TrackingStatusChangedEvent))]
[SuppressMessage("Maintainability", "CA1506", Justification = "It lists every message.")]
internal sealed partial class VTubeStudioJsonContext : JsonSerializerContext;
