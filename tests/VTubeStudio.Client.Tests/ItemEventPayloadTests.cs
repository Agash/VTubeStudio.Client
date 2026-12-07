using System.Text.Json;
using VTubeStudio.Client.Events;

namespace VTubeStudio.Client.Tests;

/// <summary>The item event as VTube Studio writes it: the type by name and the position as a Unity Vector2.</summary>
[TestClass]
public sealed class ItemEventPayloadTests
{
    [TestMethod]
    public void Deserialize_VTubeStudioShape_ReadsTypeAndPosition()
    {
        ItemEventPayload? payload = JsonSerializer.Deserialize(
            """{"itemEventType":"DroppedPinned","itemInstanceID":"3dcf","itemFileName":"my_item.png","itemPosition":{"x":-0.34,"y":0.51}}""",
            ItemEventPayload.JsonTypeInfo
        );

        Assert.IsNotNull(payload);
        Assert.AreEqual(ItemEventType.DroppedPinned, payload.ItemEventType);
        Assert.AreEqual("3dcf", payload.ItemInstanceId);
        Assert.AreEqual(-0.34, payload.ItemPosition!.X, 1e-9);
        Assert.AreEqual(0.51, payload.ItemPosition.Y, 1e-9);
    }

    [TestMethod]
    public void Deserialize_TypeNewerThanTheLibrary_ReadsUnknown()
    {
        ItemEventPayload? payload = JsonSerializer.Deserialize(
            """{"itemEventType":"Teleported","itemInstanceID":"a"}""",
            ItemEventPayload.JsonTypeInfo
        );

        Assert.AreEqual(ItemEventType.Unknown, payload!.ItemEventType);
    }
}
