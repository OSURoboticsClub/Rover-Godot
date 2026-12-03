using Godot;
using System.Text.Json;

namespace ROS2Messages;

public interface BaseService {
    public string to_json()
    {
        return JsonSerializer.Serialize(this);
    }
    public abstract BaseService from_json(string json);
}
