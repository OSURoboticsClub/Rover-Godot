// THIS FILE IS AUTO GENERATED THROUGH THE SCRIPT IN ROVER-GODOT/godot_udp_ros_bridge/python_josn_tool
// DO NOT MANUALLY EDIT THE CONTENT OF THIS FILE, INSTEAD EDIT THE GENERATOR SCRIPT

// JSON PREVIEW :
//{
//   "topic": "",
//   "msgType": "geometry_msgs/msg/WrenchStamped",
//   "data": {
//      "header": {
//         "stamp": {
//            "sec": "int",
//            "nanosec": "uint"
//         },
//         "frame_id": "string"
//      },
//      "wrench": {
//         "force": {
//            "x": "double",
//            "y": "double",
//            "z": "double"
//         },
//         "torque": {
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

namespace ROS2Messages.geometry_msgs{
    /** A wrench with reference coordinate frame and timestamp */
    
    public record WrenchStamped () {
        public std_msgs.Header header { get; set; }= new();
        public Wrench wrench { get; set; }= new();
    }
    
     namespace msg {
        /** A wrench with reference coordinate frame and timestamp */
        
        public class WrenchStamped : BaseMessage {
            
            /** The path to the topic you are sending to. */
            public override string topic { get; set; }= "";
            /** The type of topic you are sending. */
            public override string msgType { get; set; }= "geometry_msgs/msg/WrenchStamped";
            public geometry_msgs.WrenchStamped data { get; set; }= new();
            public override string to_json(JsonSerializerOptions options = null) {
                return JsonSerializer.Serialize(this, options??defaultOptions);
            }
            
            public override WrenchStamped from_json(string json, JsonSerializerOptions options = null) {
                return JsonSerializer.Deserialize<WrenchStamped>(json, options??defaultOptions);
            }
        }
    }
}


