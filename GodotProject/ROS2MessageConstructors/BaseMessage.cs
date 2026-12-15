using Godot;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace ROS2Messages;

/** An abstract class containing variables and function common to all messages. */
public abstract class BaseMessage{
    public static JsonSerializerOptions defaultOptions = new JsonSerializerOptions{DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull};

    /** The path to the topic you are sending to. */
    public abstract string topic {get; set; }
    /** The type of topic you are sending. */
    public abstract string msgType {get; set; }
    /** Converts the message into a string rerpresented a serialized json. */
    public abstract string to_json(JsonSerializerOptions options = null);
    /** Deserializes the given string representing a json into this message. */
    public abstract BaseMessage from_json(string json, JsonSerializerOptions options = null);
    /** Sends self via the UDPController. */
    public void publish()
    {
        UdpController.inst.PublishMessage(this);
    }
}
