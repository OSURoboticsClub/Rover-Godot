// THIS FILE IS AUTO GENERATED THROUGH THE SCRIPT IN ROVER-GODOT/godot_udp_ros_bridge/python_josn_tool
// DO NOT MANUALLY EDIT THE CONTENT OF THIS FILE, INSTEAD EDIT THE GENERATOR SCRIPT

// JSON PREVIEW :
//{
//   "topic": "",
//   "msgType": "std_msgs/msg/Header",
//   "data": {
//      "stamp": {
//         "sec": "int",
//         "nanosec": "uint"
//      },
//      "frame_id": "string"
//   }
//}


using Godot;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Collections.Generic;
using Godot.Collections;
using System.Linq;

namespace ROS2Messages.std_msgs{
    /** Standard metadata for higher-level stamped data types. This is generally used to communicate timestamped data in a particular coordinate frame. Two-integer timestamp that is expressed as seconds and nanoseconds. Transform frame with which this data is associated. */
    
    public record Header () {
        public builtin_interfaces.Time stamp { get; set; }= new();
        public string frame_id { get; set; }= "";
    }
    
     namespace msg {
        /** Standard metadata for higher-level stamped data types. This is generally used to communicate timestamped data in a particular coordinate frame. Two-integer timestamp that is expressed as seconds and nanoseconds. Transform frame with which this data is associated. */
        
        public class Header : BaseMessage {
            
            /** The path to the topic you are sending to. */
            public override string topic { get; set; }= "";
            /** The type of topic you are sending. */
            public override string msgType { get; set; }= "std_msgs/msg/Header";
            public std_msgs.Header data { get; set; }= new();
            public override string to_json(JsonSerializerOptions options = null) {
                return JsonSerializer.Serialize(this, options??defaultOptions);
            }
            
            public override Header from_json(string json, JsonSerializerOptions options = null) {
                return JsonSerializer.Deserialize<Header>(json, options??defaultOptions);
            }
        }
    }
}


