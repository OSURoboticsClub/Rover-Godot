// THIS FILE IS AUTO GENERATED THROUGH THE SCRIPT IN ROVER-GODOT/godot_udp_ros_bridge/python_josn_tool
// DO NOT MANUALLY EDIT THE CONTENT OF THIS FILE, INSTEAD EDIT THE GENERATOR SCRIPT

// JSON PREVIEW :
//{
//   "topic": "",
//   "msgType": "geometry_msgs/msg/AccelWithCovariance",
//   "data": {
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
//      },
//      "covariance": "List<double>"
//   }
//}


using Godot;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Collections.Generic;
using Godot.Collections;
using System.Linq;

namespace ROS2Messages.geometry_msgs{
    /** This expresses acceleration in free space with uncertainty. Row-major representation of the 6x6 covariance matrix The orientation parameters use a fixed-axis representation. In order, the parameters are: (x, y, z, rotation about X axis, rotation about Y axis, rotation about Z axis) */
    
    public record AccelWithCovariance () {
        public Accel accel { get; set; }= new();
        public List<double> covariance { get; set; }= new();
    }
    
     namespace msg {
        /** This expresses acceleration in free space with uncertainty. Row-major representation of the 6x6 covariance matrix The orientation parameters use a fixed-axis representation. In order, the parameters are: (x, y, z, rotation about X axis, rotation about Y axis, rotation about Z axis) */
        
        public class AccelWithCovariance : BaseMessage {
            
            /** The path to the topic you are sending to. */
            public override string topic { get; set; }= "";
            /** The type of topic you are sending. */
            public override string msgType { get; set; }= "geometry_msgs/msg/AccelWithCovariance";
            public geometry_msgs.AccelWithCovariance data { get; set; }= new();
            public override string to_json(JsonSerializerOptions options = null) {
                return JsonSerializer.Serialize(this, options??defaultOptions);
            }
            
            public override AccelWithCovariance from_json(string json, JsonSerializerOptions options = null) {
                return JsonSerializer.Deserialize<AccelWithCovariance>(json, options??defaultOptions);
            }
        }
    }
}


