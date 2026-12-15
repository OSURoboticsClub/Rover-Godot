using Godot;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace ROS2Messages;

/** An abstract class containing variables and function common to all services. */
public abstract class BaseService {
    public static JsonSerializerOptions defaultOptions = new JsonSerializerOptions{DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull};
    /** The path to the service you are sending to. */
    public abstract string service {get; set; }
    /** The type of service you are sending. */
    public abstract string srvType {get; set; }
    /** Converts the service into a string rerpresented a serialized json. */
    public abstract string to_json(JsonSerializerOptions options = null);
    /** Deserializes the given string representing a json into this service. */
    public abstract BaseService from_json(string json, JsonSerializerOptions options = null);
    /** Sends self via the UDPController without waiting for a response. */
    public void send_request()
    {
        UdpController.inst.SendClientReq(this);
    }
}
