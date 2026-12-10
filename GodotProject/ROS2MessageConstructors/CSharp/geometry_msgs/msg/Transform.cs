// THIS FILE IS AUTO GENERATED THROUGH THE SCRIPT IN ROVER-GODOT/godot_udp_ros_bridge/python_josn_tool
// DO NOT MANUALLY EDIT THE CONTENT OF THIS FILE, INSTEAD EDIT THE GENERATOR SCRIPT

// JSON PREVIEW :
//{
//   "topic": "",
//   "msgType": "geometry_msgs/msg/Transform",
//   "data": {
//      "translation": {
//         "x": "double",
//         "y": "double",
//         "z": "double"
//      },
//      "rotation": {
//         "x": "double",
//         "y": "double",
//         "z": "double",
//         "w": "double"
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
    /** This represents the transform between two coordinate frames in free space. */
    
    public record Transform () {
        public Vector3 translation { get; set; }= new();
        public Quaternion rotation { get; set; }= new();
    }
    
     namespace msg {
        /** This represents the transform between two coordinate frames in free space. */
        
        public class Transform : BaseMessage {
            
            /** The path to the topic you are sending to. */
            public override string topic { get; set; }= "";
            /** The type of topic you are sending. */
            public override string msgType { get; set; }= "geometry_msgs/msg/Transform";
            public geometry_msgs.Transform data { get; set; }= new();
            public override string to_json(JsonSerializerOptions options = null) {
                return JsonSerializer.Serialize(this, options??defaultOptions);
            }
            
            public override Transform from_json(string json, JsonSerializerOptions options = null) {
                return JsonSerializer.Deserialize<Transform>(json, options??defaultOptions);
            }
        }
    }
}


