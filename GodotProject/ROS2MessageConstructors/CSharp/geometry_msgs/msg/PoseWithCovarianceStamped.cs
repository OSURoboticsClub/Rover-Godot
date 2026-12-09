// THIS FILE IS AUTO GENERATED THROUGH THE SCRIPT IN ROVER-GODOT/godot_udp_ros_bridge/python_josn_tool
// DO NOT MANUALLY EDIT THE CONTENT OF THIS FILE, INSTEAD EDIT THE GENERATOR SCRIPT

// JSON PREVIEW :
//{
//   "topic": "",
//   "msgType": "geometry_msgs/msg/PoseWithCovarianceStamped",
//   "data": {
//      "header": {
//         "stamp": {
//            "sec": "int",
//            "nanosec": "uint"
//         },
//         "frame_id": "string"
//      },
//      "pose": {
//         "pose": {
//            "position": {
//               "x": "double",
//               "y": "double",
//               "z": "double"
//            },
//            "orientation": {
//               "x": "double",
//               "y": "double",
//               "z": "double",
//               "w": "double"
//            }
//         },
//         "covariance": "List<double>"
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
    /** This expresses an estimated pose with a reference coordinate frame and timestamp */
    
    public record PoseWithCovarianceStamped () {
        public std_msgs.Header header { get; set; }= new();
        public PoseWithCovariance pose { get; set; }= new();
    }
    
     namespace msg {
        /** This expresses an estimated pose with a reference coordinate frame and timestamp */
        
        public class PoseWithCovarianceStamped : BaseMessage {
            
            /** The path to the topic you are sending to. */
            public override string topic { get; set; }= "";
            /** The type of topic you are sending. */
            public override string msgType { get; set; }= "geometry_msgs/msg/PoseWithCovarianceStamped";
            public geometry_msgs.PoseWithCovarianceStamped data { get; set; }= new();
            public override string to_json(JsonSerializerOptions options = null) {
                return JsonSerializer.Serialize(this, options??defaultOptions);
            }
            
            public override PoseWithCovarianceStamped from_json(string json, JsonSerializerOptions options = null) {
                return JsonSerializer.Deserialize<PoseWithCovarianceStamped>(json, options??defaultOptions);
            }
        }
    }
}


