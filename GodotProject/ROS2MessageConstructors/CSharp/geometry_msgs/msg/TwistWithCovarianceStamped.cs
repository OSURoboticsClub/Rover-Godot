// THIS FILE IS AUTO GENERATED THROUGH THE SCRIPT IN ROVER-GODOT/godot_udp_ros_bridge/python_josn_tool
// DO NOT MANUALLY EDIT THE CONTENT OF THIS FILE, INSTEAD EDIT THE GENERATOR SCRIPT

// JSON PREVIEW :
//{
//   "topic": "",
//   "msgType": "geometry_msgs/msg/TwistWithCovarianceStamped",
//   "data": {
//      "header": {
//         "stamp": {
//            "sec": "int",
//            "nanosec": "uint"
//         },
//         "frame_id": "string"
//      },
//      "twist": {
//         "twist": {
//            "linear": {
//               "x": "double",
//               "y": "double",
//               "z": "double"
//            },
//            "angular": {
//               "x": "double",
//               "y": "double",
//               "z": "double"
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
    /** This represents an estimated twist with reference coordinate frame and timestamp. */
    
    public record TwistWithCovarianceStamped () {
        public std_msgs.Header header { get; set; }= new();
        public TwistWithCovariance twist { get; set; }= new();
    }
    
     namespace msg {
        /** This represents an estimated twist with reference coordinate frame and timestamp. */
        
        public class TwistWithCovarianceStamped : BaseMessage {
            
            /** The path to the topic you are sending to. */
            public override string topic { get; set; }= "";
            /** The type of topic you are sending. */
            public override string msgType { get; set; }= "geometry_msgs/msg/TwistWithCovarianceStamped";
            public geometry_msgs.TwistWithCovarianceStamped data { get; set; }= new();
            public override string to_json(JsonSerializerOptions options = null) {
                return JsonSerializer.Serialize(this, options??defaultOptions);
            }
            
            public override TwistWithCovarianceStamped from_json(string json, JsonSerializerOptions options = null) {
                return JsonSerializer.Deserialize<TwistWithCovarianceStamped>(json, options??defaultOptions);
            }
        }
    }
}


