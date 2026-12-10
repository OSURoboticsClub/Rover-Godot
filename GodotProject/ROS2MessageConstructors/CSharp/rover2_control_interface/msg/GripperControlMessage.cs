// THIS FILE IS AUTO GENERATED THROUGH THE SCRIPT IN ROVER-GODOT/godot_udp_ros_bridge/python_josn_tool
// DO NOT MANUALLY EDIT THE CONTENT OF THIS FILE, INSTEAD EDIT THE GENERATOR SCRIPT

// JSON PREVIEW :
//{
//   "topic": "",
//   "msgType": "rover2_control_interface/msg/GripperControlMessage",
//   "data": {
//      "target": "short",
//      "should_home": "bool",
//      "toggle_light": "bool",
//      "toggle_laser": "bool"
//   }
//}


using Godot;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Collections.Generic;
using Godot.Collections;
using System.Linq;

namespace ROS2Messages.rover2_control_interface{
    
    public record GripperControlMessage () {
        public short target { get; set; }= 0;
        public bool should_home { get; set; }= false;
        public bool toggle_light { get; set; }= false;
        public bool toggle_laser { get; set; }= false;
    }
    
     namespace msg {
        public class GripperControlMessage : BaseMessage {
            
            /** The path to the topic you are sending to. */
            public override string topic { get; set; }= "";
            /** The type of topic you are sending. */
            public override string msgType { get; set; }= "rover2_control_interface/msg/GripperControlMessage";
            public rover2_control_interface.GripperControlMessage data { get; set; }= new();
            public override string to_json(JsonSerializerOptions options = null) {
                return JsonSerializer.Serialize(this, options??defaultOptions);
            }
            
            public override GripperControlMessage from_json(string json, JsonSerializerOptions options = null) {
                return JsonSerializer.Deserialize<GripperControlMessage>(json, options??defaultOptions);
            }
        }
    }
}


