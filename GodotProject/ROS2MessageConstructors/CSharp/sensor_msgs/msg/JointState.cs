// THIS FILE IS AUTO GENERATED THROUGH THE SCRIPT IN ROVER-GODOT/godot_udp_ros_bridge/python_josn_tool
// DO NOT MANUALLY EDIT THE CONTENT OF THIS FILE, INSTEAD EDIT THE GENERATOR SCRIPT

// JSON PREVIEW :
//{
//   "topic": "",
//   "msgType": "sensor_msgs/msg/JointState",
//   "data": {
//      "header": {
//         "stamp": {
//            "sec": "int",
//            "nanosec": "uint"
//         },
//         "frame_id": "string"
//      },
//      "name": "List<string>",
//      "position": "List<double>",
//      "velocity": "List<double>",
//      "effort": "List<double>"
//   }
//}


using Godot;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Collections.Generic;
using Godot.Collections;
using System.Linq;

namespace ROS2Messages.sensor_msgs{
    /** This is a message that holds data to describe the state of a set of torque controlled joints.  The state of each joint (revolute or prismatic) is defined by: * the position of the joint (rad or m), * the velocity of the joint (rad/s or m/s) and * the effort that is applied in the joint (Nm or N).  Each joint is uniquely identified by its name The header specifies the time at which the joint states were recorded. All the joint states in one message have to be recorded at the same time.  This message consists of a multiple arrays, one for each part of the joint state. The goal is to make each of the fields optional. When e.g. your joints have no effort associated with them, you can leave the effort array empty.  All arrays in this message should have the same size, or be empty. This is the only way to uniquely associate the joint name with the correct states. */
    
    public record JointState () {
        public std_msgs.Header header { get; set; }= new();
        public List<string> name { get; set; }= new();
        public List<double> position { get; set; }= new();
        public List<double> velocity { get; set; }= new();
        public List<double> effort { get; set; }= new();
    }
    
     namespace msg {
        /** This is a message that holds data to describe the state of a set of torque controlled joints.  The state of each joint (revolute or prismatic) is defined by: * the position of the joint (rad or m), * the velocity of the joint (rad/s or m/s) and * the effort that is applied in the joint (Nm or N).  Each joint is uniquely identified by its name The header specifies the time at which the joint states were recorded. All the joint states in one message have to be recorded at the same time.  This message consists of a multiple arrays, one for each part of the joint state. The goal is to make each of the fields optional. When e.g. your joints have no effort associated with them, you can leave the effort array empty.  All arrays in this message should have the same size, or be empty. This is the only way to uniquely associate the joint name with the correct states. */
        
        public class JointState : BaseMessage {
            
            /** The path to the topic you are sending to. */
            public override string topic { get; set; }= "";
            /** The type of topic you are sending. */
            public override string msgType { get; set; }= "sensor_msgs/msg/JointState";
            public sensor_msgs.JointState data { get; set; }= new();
            public override string to_json(JsonSerializerOptions options = null) {
                return JsonSerializer.Serialize(this, options??defaultOptions);
            }
            
            public override JointState from_json(string json, JsonSerializerOptions options = null) {
                return JsonSerializer.Deserialize<JointState>(json, options??defaultOptions);
            }
        }
    }
}


