// THIS FILE IS AUTO GENERATED THROUGH THE SCRIPT IN ROVER-GODOT/godot_udp_ros_bridge/python_josn_tool
// DO NOT MANUALLY EDIT THE CONTENT OF THIS FILE, INSTEAD EDIT THE GENERATOR SCRIPT

// JSON PREVIEW :
//{
//   "topic": "",
//   "msgType": "geometry_msgs/msg/TransformStamped",
//   "data": {
//      "header": {
//         "stamp": {
//            "sec": "int",
//            "nanosec": "uint"
//         },
//         "frame_id": "string"
//      },
//      "child_frame_id": "string",
//      "transform": {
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
    /** This expresses a transform from coordinate frame header.frame_id to the coordinate frame child_frame_id at the time of header.stamp  This message is mostly used by the <a href="https://docs.ros.org/en/rolling/p/tf2/">tf2</a> package. See its documentation for more information.  The child_frame_id is necessary in addition to the frame_id in the Header to communicate the full reference for the transform in a self contained message. The frame id in the header is used as the reference frame of this transform. The frame id of the child frame to which this transform points. Translation and rotation in 3-dimensions of child_frame_id from header.frame_id. */
    
    public record TransformStamped () {
        public std_msgs.Header header { get; set; }= new();
        public string child_frame_id { get; set; }= "";
        public Transform transform { get; set; }= new();
    }
    
     namespace msg {
        /** This expresses a transform from coordinate frame header.frame_id to the coordinate frame child_frame_id at the time of header.stamp  This message is mostly used by the <a href="https://docs.ros.org/en/rolling/p/tf2/">tf2</a> package. See its documentation for more information.  The child_frame_id is necessary in addition to the frame_id in the Header to communicate the full reference for the transform in a self contained message. The frame id in the header is used as the reference frame of this transform. The frame id of the child frame to which this transform points. Translation and rotation in 3-dimensions of child_frame_id from header.frame_id. */
        
        public class TransformStamped : BaseMessage {
            
            /** The path to the topic you are sending to. */
            public override string topic { get; set; }= "";
            /** The type of topic you are sending. */
            public override string msgType { get; set; }= "geometry_msgs/msg/TransformStamped";
            public geometry_msgs.TransformStamped data { get; set; }= new();
            public override string to_json(JsonSerializerOptions options = null) {
                return JsonSerializer.Serialize(this, options??defaultOptions);
            }
            
            public override TransformStamped from_json(string json, JsonSerializerOptions options = null) {
                return JsonSerializer.Deserialize<TransformStamped>(json, options??defaultOptions);
            }
        }
    }
}


