using Godot;
using System.Text.Json;

namespace ROS2Messages;

public interface BaseMessage{
    public string to_json()
    {
        return JsonSerializer.Serialize(this);
    }
    public abstract BaseMessage from_json(string json);
}
