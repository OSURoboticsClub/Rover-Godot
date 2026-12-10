// THIS FILE IS AUTO GENERATED THROUGH THE SCRIPT IN ROVER-GODOT/godot_udp_ros_bridge/python_josn_tool
// DO NOT MANUALLY EDIT THE CONTENT OF THIS FILE, INSTEAD EDIT THE GENERATOR SCRIPT

// JSON PREVIEW :
//{
//   "topic": "",
//   "msgType": "rover2_control_interface/msg/DriveCommandMessage",
//   "data": {
//      "controller_present": "bool",
//      "ignore_drive_control": "bool",
//      "drive_twist": {
//         "linear": {
//            "x": "double",
//            "y": "double",
//            "z": "double"
//         },
//         "angular": {
//            "x": "double",
//            "y": "double",
//            "z": "double"
//         }
//      }
//   }
//}


using Godot;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Collections.Generic;
using Godot.Collections;
using System.Linq;

namespace ROS2Messages.rover2_control_interface{
    
    public record DriveCommandMessage () {
        public bool controller_present { get; set; }= false;
        public bool ignore_drive_control { get; set; }= false;
        public geometry_msgs.Twist drive_twist { get; set; }= new();
    }
    
     namespace msg {
        public class DriveCommandMessage : BaseMessage {
            
            /** The path to the topic you are sending to. */
            public override string topic { get; set; }= "";
            /** The type of topic you are sending. */
            public override string msgType { get; set; }= "rover2_control_interface/msg/DriveCommandMessage";
            public rover2_control_interface.DriveCommandMessage data { get; set; }= new();
            public override string to_json(JsonSerializerOptions options = null) {
                return JsonSerializer.Serialize(this, options??defaultOptions);
            }
            
            public override DriveCommandMessage from_json(string json, JsonSerializerOptions options = null) {
                return JsonSerializer.Deserialize<DriveCommandMessage>(json, options??defaultOptions);
            }
        }
    }
}


