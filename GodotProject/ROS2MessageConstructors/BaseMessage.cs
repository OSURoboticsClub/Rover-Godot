using Godot;
using System.Text.Json;

namespace ROS2Messages;

public abstract class BaseMessage{
    public abstract string topic {get; set; }
    public abstract string msgType {get; set; }
    public abstract string to_json();
    public abstract BaseMessage from_json(string json);
    public void publish()
    {
        UdpController.inst.PublishMessage(this);
    }
}
