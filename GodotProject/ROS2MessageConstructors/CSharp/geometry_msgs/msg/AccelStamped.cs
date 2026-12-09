// THIS FILE IS AUTO GENERATED THROUGH THE SCRIPT IN ROVER-GODOT/godot_udp_ros_bridge/python_josn_tool
// DO NOT MANUALLY EDIT THE CONTENT OF THIS FILE, INSTEAD EDIT THE GENERATOR SCRIPT

// JSON PREVIEW :
//{
//   "topic": "",
//   "msgType": "geometry_msgs/msg/AccelStamped",
//   "data": {
//      "header": {
//         "stamp": {
//            "sec": "int",
//            "nanosec": "uint"
//         },
//         "frame_id": "string"
//      },
//      "accel": {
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

namespace ROS2Messages.geometry_msgs{
    /** An accel with reference coordinate frame and timestamp */
    
    public record AccelStamped () {
        public std_msgs.Header header { get; set; }= new();
        public Accel accel { get; set; }= new();
    }
    
     namespace msg {
        /** An accel with reference coordinate frame and timestamp */
        
        public class AccelStamped : BaseMessage {
            
            /** The path to the topic you are sending to. */
            public override string topic { get; set; }= "";
            /** The type of topic you are sending. */
            public override string msgType { get; set; }= "geometry_msgs/msg/AccelStamped";
            public geometry_msgs.AccelStamped data { get; set; }= new();
            public override string to_json(JsonSerializerOptions options = null) {
                return JsonSerializer.Serialize(this, options??defaultOptions);
            }
            
            public override AccelStamped from_json(string json, JsonSerializerOptions options = null) {
                return JsonSerializer.Deserialize<AccelStamped>(json, options??defaultOptions);
            }
        }
    }
}


