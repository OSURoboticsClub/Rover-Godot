// THIS FILE IS AUTO GENERATED THROUGH THE SCRIPT IN ROVER-GODOT/godot_udp_ros_bridge/python_josn_tool
// DO NOT MANUALLY EDIT THE CONTENT OF THIS FILE, INSTEAD EDIT THE GENERATOR SCRIPT

// JSON PREVIEW :
//{
//   "topic": "",
//   "msgType": "std_msgs/msg/ColorRGBA",
//   "data": {
//      "r": "float",
//      "g": "float",
//      "b": "float",
//      "a": "float"
//   }
//}


using Godot;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Collections.Generic;
using Godot.Collections;
using System.Linq;

namespace ROS2Messages.std_msgs{
    
    public record ColorRGBA () {
        public float r { get; set; }= 0.0f;
        public float g { get; set; }= 0.0f;
        public float b { get; set; }= 0.0f;
        public float a { get; set; }= 0.0f;
    }
    
     namespace msg {
        public class ColorRGBA : BaseMessage {
            
            /** The path to the topic you are sending to. */
            public override string topic { get; set; }= "";
            /** The type of topic you are sending. */
            public override string msgType { get; set; }= "std_msgs/msg/ColorRGBA";
            public std_msgs.ColorRGBA data { get; set; }= new();
            public override string to_json(JsonSerializerOptions options = null) {
                return JsonSerializer.Serialize(this, options??defaultOptions);
            }
            
            public override ColorRGBA from_json(string json, JsonSerializerOptions options = null) {
                return JsonSerializer.Deserialize<ColorRGBA>(json, options??defaultOptions);
            }
        }
    }
}


