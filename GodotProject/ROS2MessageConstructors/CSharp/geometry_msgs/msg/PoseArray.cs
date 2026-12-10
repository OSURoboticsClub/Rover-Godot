// THIS FILE IS AUTO GENERATED THROUGH THE SCRIPT IN ROVER-GODOT/godot_udp_ros_bridge/python_josn_tool
// DO NOT MANUALLY EDIT THE CONTENT OF THIS FILE, INSTEAD EDIT THE GENERATOR SCRIPT

// JSON PREVIEW :
//{
//   "topic": "",
//   "msgType": "geometry_msgs/msg/PoseArray",
//   "data": {
//      "header": {
//         "stamp": {
//            "sec": "int",
//            "nanosec": "uint"
//         },
//         "frame_id": "string"
//      },
//      "poses": {
//         "position": {
//            "x": "double",
//            "y": "double",
//            "z": "double"
//         },
//         "orientation": {
//            "x": "double",
//            "y": "double",
//            "z": "double",
//            "w": "double"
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
    /** An array of poses with a header for global reference. */
    
    public record PoseArray () {
        public std_msgs.Header header { get; set; }= new();
        public List<Pose> poses { get; set; }= new();
    }
    
     namespace msg {
        /** An array of poses with a header for global reference. */
        
        public class PoseArray : BaseMessage {
            
            /** The path to the topic you are sending to. */
            public override string topic { get; set; }= "";
            /** The type of topic you are sending. */
            public override string msgType { get; set; }= "geometry_msgs/msg/PoseArray";
            public geometry_msgs.PoseArray data { get; set; }= new();
            public override string to_json(JsonSerializerOptions options = null) {
                return JsonSerializer.Serialize(this, options??defaultOptions);
            }
            
            public override PoseArray from_json(string json, JsonSerializerOptions options = null) {
                return JsonSerializer.Deserialize<PoseArray>(json, options??defaultOptions);
            }
        }
    }
}


