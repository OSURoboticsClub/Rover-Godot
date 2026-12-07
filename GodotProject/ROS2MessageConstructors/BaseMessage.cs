using Godot;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace ROS2Messages;

/** <summary>An abstract class containing variables and function common to all messages.</summary> */
public abstract class BaseMessage{
    public static JsonSerializerOptions defaultOptions = new JsonSerializerOptions{DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull};

    /** <summary>The path to the topic you are sending to.</summary> */
    public abstract string topic {get; set; }
    /** <summary>The type of topic you are sending.</summary> */
    public abstract string msgType {get; set; }
    /** <summary>Converts the message into a string rerpresented a serialized json.</summary> */
    public abstract string to_json(JsonSerializerOptions options = null);
    /** <summary>Deserializes the given string representing a json into this message.</summary> */
    public abstract BaseMessage from_json(string json, JsonSerializerOptions options = null);
    /** <summary>Sends self via the UDPController.</summary> */
    public void publish()
    {
        UdpController.inst.PublishMessage(this);
    }
}
