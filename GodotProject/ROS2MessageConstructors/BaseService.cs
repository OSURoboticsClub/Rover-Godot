using Godot;
using System.Text.Json;

namespace ROS2Messages;

/** <summary>An abstract class containing variables and function common to all services.</summary> */
public abstract class BaseService {
    /** <summary>The path to the service you are sending to.</summary> */
    public abstract string service {get; set; }
    /** <summary>The type of service you are sending.</summary> */
    public abstract string srvType {get; set; }
    /** <summary>Converts the service into a string rerpresented a serialized json.</summary> */
    public abstract string to_json();
    /** <summary>Deserializes the given string representing a json into this service.</summary> */
    public abstract BaseService from_json(string json);
    /** <summary>Sends self via the UDPController without waiting for a response.</summary> */
    public void send_request()
    {
        UdpController.inst.SendClientReq(this);
    }
}
