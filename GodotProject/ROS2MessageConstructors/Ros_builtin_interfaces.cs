using Godot;
using System.Text.Json;
using System.Collections.Generic;
using Godot.Collections;
using System.Linq;
namespace ROS2Messages.builtin_interfaces;
public record Time()
{
    int sec = 0;
    uint nanosec = 0;
}
