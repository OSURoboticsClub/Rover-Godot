// THIS FILE IS AUTO GENERATED THROUGH THE SCRIPT IN ROVER-GODOT/godot_udp_ros_bridge/python_josn_tool
// DO NOT MANUALLY EDIT THE CONTENT OF THIS FILE, INSTEAD EDIT THE GENERATOR SCRIPT

// JSON PREVIEW :
//{
//   "topic": "",
//   "msgType": "geometry_msgs/msg/InertiaStamped",
//   "data": {
//      "header": {
//         "stamp": {
//            "sec": "int",
//            "nanosec": "uint"
//         },
//         "frame_id": "string"
//      },
//      "inertia": {
//         "m": "double",
//         "com": {
//            "x": "double",
//            "y": "double",
//            "z": "double"
//         },
//         "ixx": "double",
//         "ixy": "double",
//         "ixz": "double",
//         "iyy": "double",
//         "iyz": "double",
//         "izz": "double"
//      }
//   }
//}


using Godot;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Collections.Generic;
using Godot.Collections;
using System.Linq;

namespace ROS2Messages.geometry_msgs{
    /** An Inertia with a time stamp and reference frame. */
    
    public record InertiaStamped () {
        public std_msgs.Header header { get; set; }= new();
        public Inertia inertia { get; set; }= new();
    }
    
     namespace msg {
        /** An Inertia with a time stamp and reference frame. */
        
        public class InertiaStamped : BaseMessage {
            
            /** The path to the topic you are sending to. */
            public override string topic { get; set; }= "";
            /** The type of topic you are sending. */
            public override string msgType { get; set; }= "geometry_msgs/msg/InertiaStamped";
            public geometry_msgs.InertiaStamped data { get; set; }= new();
            public override string to_json(JsonSerializerOptions options = null) {
                return JsonSerializer.Serialize(this, options??defaultOptions);
            }
            
            public override InertiaStamped from_json(string json, JsonSerializerOptions options = null) {
                return JsonSerializer.Deserialize<InertiaStamped>(json, options??defaultOptions);
            }
        }
    }
}


