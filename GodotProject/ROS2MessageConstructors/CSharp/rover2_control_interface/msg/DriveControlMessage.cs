// THIS FILE IS AUTO GENERATED THROUGH THE SCRIPT IN ROVER-GODOT/godot_udp_ros_bridge/python_josn_tool
// DO NOT MANUALLY EDIT THE CONTENT OF THIS FILE, INSTEAD EDIT THE GENERATOR SCRIPT

// JSON PREVIEW :
//{
//   "topic": "",
//   "msgType": "rover2_control_interface/msg/DriveControlMessage",
//   "data": {
//      "first_motor_direction": "bool",
//      "first_motor_sleep": "bool",
//      "first_motor_speed": "ushort"
//   }
//}


using Godot;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Collections.Generic;
using Godot.Collections;
using System.Linq;

namespace ROS2Messages.rover2_control_interface{
    
    public record DriveControlMessage () {
        public bool first_motor_direction { get; set; }= false;
        public bool first_motor_sleep { get; set; }= false;
        public ushort first_motor_speed { get; set; }= 0;
    }
    
     namespace msg {
        public class DriveControlMessage : BaseMessage {
            
            /** The path to the topic you are sending to. */
            public override string topic { get; set; }= "";
            /** The type of topic you are sending. */
            public override string msgType { get; set; }= "rover2_control_interface/msg/DriveControlMessage";
            public rover2_control_interface.DriveControlMessage data { get; set; }= new();
            public override string to_json(JsonSerializerOptions options = null) {
                return JsonSerializer.Serialize(this, options??defaultOptions);
            }
            
            public override DriveControlMessage from_json(string json, JsonSerializerOptions options = null) {
                return JsonSerializer.Deserialize<DriveControlMessage>(json, options??defaultOptions);
            }
        }
    }
}


