// THIS FILE IS AUTO GENERATED THROUGH THE SCRIPT IN ROVER-GODOT/godot_udp_ros_bridge/python_josn_tool
// DO NOT MANUALLY EDIT THE CONTENT OF THIS FILE, INSTEAD EDIT THE GENERATOR SCRIPT

// JSON PREVIEW :
//{
//   "topic": "",
//   "msgType": "sensor_msgs/msg/MultiDOFJointState",
//   "data": {
//      "header": {
//         "stamp": {
//            "sec": "int",
//            "nanosec": "uint"
//         },
//         "frame_id": "string"
//      },
//      "joint_names": "List<string>",
//      "transforms": {
//         "translation": {
//            "x": "double",
//            "y": "double",
//            "z": "double"
//         },
//         "rotation": {
//            "x": "double",
//            "y": "double",
//            "z": "double",
//            "w": "double"
//         }
//      },
//      "twist": {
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

namespace ROS2Messages.sensor_msgs{
    /** Representation of state for joints with multiple degrees of freedom, following the structure of JointState which can only represent a single degree of freedom.  It is assumed that a joint in a system corresponds to a transform that gets applied along the kinematic chain. For example, a planar joint (as in URDF) is 3DOF (x, y, yaw) and those 3DOF can be expressed as a transformation matrix, and that transformation matrix can be converted back to (x, y, yaw)  Each joint is uniquely identified by its name The header specifies the time at which the joint states were recorded. All the joint states in one message have to be recorded at the same time.  This message consists of a multiple arrays, one for each part of the joint state. The goal is to make each of the fields optional. When e.g. your joints have no wrench associated with them, you can leave the wrench array empty.  All arrays in this message should have the same size, or be empty. This is the only way to uniquely associate the joint name with the correct states. */
    
    public record MultiDOFJointState () {
        public std_msgs.Header header { get; set; }= new();
        public List<string> joint_names { get; set; }= new();
        public List<geometry_msgs.Transform> transforms { get; set; }= new();
        public List<geometry_msgs.Twist> twist { get; set; }= new();
        public List<geometry_msgs.Wrench> wrench { get; set; }= new();
    }
    
     namespace msg {
        /** Representation of state for joints with multiple degrees of freedom, following the structure of JointState which can only represent a single degree of freedom.  It is assumed that a joint in a system corresponds to a transform that gets applied along the kinematic chain. For example, a planar joint (as in URDF) is 3DOF (x, y, yaw) and those 3DOF can be expressed as a transformation matrix, and that transformation matrix can be converted back to (x, y, yaw)  Each joint is uniquely identified by its name The header specifies the time at which the joint states were recorded. All the joint states in one message have to be recorded at the same time.  This message consists of a multiple arrays, one for each part of the joint state. The goal is to make each of the fields optional. When e.g. your joints have no wrench associated with them, you can leave the wrench array empty.  All arrays in this message should have the same size, or be empty. This is the only way to uniquely associate the joint name with the correct states. */
        
        public class MultiDOFJointState : BaseMessage {
            
            /** The path to the topic you are sending to. */
            public override string topic { get; set; }= "";
            /** The type of topic you are sending. */
            public override string msgType { get; set; }= "sensor_msgs/msg/MultiDOFJointState";
            public sensor_msgs.MultiDOFJointState data { get; set; }= new();
            public override string to_json(JsonSerializerOptions options = null) {
                return JsonSerializer.Serialize(this, options??defaultOptions);
            }
            
            public override MultiDOFJointState from_json(string json, JsonSerializerOptions options = null) {
                return JsonSerializer.Deserialize<MultiDOFJointState>(json, options??defaultOptions);
            }
        }
    }
}


