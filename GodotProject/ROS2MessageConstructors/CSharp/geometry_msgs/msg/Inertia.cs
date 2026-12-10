// THIS FILE IS AUTO GENERATED THROUGH THE SCRIPT IN ROVER-GODOT/godot_udp_ros_bridge/python_josn_tool
// DO NOT MANUALLY EDIT THE CONTENT OF THIS FILE, INSTEAD EDIT THE GENERATOR SCRIPT

// JSON PREVIEW :
//{
//   "topic": "",
//   "msgType": "geometry_msgs/msg/Inertia",
//   "data": {
//      "m": "double",
//      "com": {
//         "x": "double",
//         "y": "double",
//         "z": "double"
//      },
//      "ixx": "double",
//      "ixy": "double",
//      "ixz": "double",
//      "iyy": "double",
//      "iyz": "double",
//      "izz": "double"
//   }
//}


using Godot;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Collections.Generic;
using Godot.Collections;
using System.Linq;

namespace ROS2Messages.geometry_msgs{
    /** Mass [kg] Center of mass [m] Inertia Tensor [kg-m^2] about the center of mass | ixx ixy ixz | I = | ixy iyy iyz | | ixz iyz izz | */
    
    public record Inertia () {
        public double m { get; set; }= 0.0;
        public geometry_msgs.Vector3 com { get; set; }= new();
        public double ixx { get; set; }= 0.0;
        public double ixy { get; set; }= 0.0;
        public double ixz { get; set; }= 0.0;
        public double iyy { get; set; }= 0.0;
        public double iyz { get; set; }= 0.0;
        public double izz { get; set; }= 0.0;
    }
    
     namespace msg {
        /** Mass [kg] Center of mass [m] Inertia Tensor [kg-m^2] about the center of mass | ixx ixy ixz | I = | ixy iyy iyz | | ixz iyz izz | */
        
        public class Inertia : BaseMessage {
            
            /** The path to the topic you are sending to. */
            public override string topic { get; set; }= "";
            /** The type of topic you are sending. */
            public override string msgType { get; set; }= "geometry_msgs/msg/Inertia";
            public geometry_msgs.Inertia data { get; set; }= new();
            public override string to_json(JsonSerializerOptions options = null) {
                return JsonSerializer.Serialize(this, options??defaultOptions);
            }
            
            public override Inertia from_json(string json, JsonSerializerOptions options = null) {
                return JsonSerializer.Deserialize<Inertia>(json, options??defaultOptions);
            }
        }
    }
}


