// THIS FILE IS AUTO GENERATED THROUGH THE SCRIPT IN ROVER-GODOT/godot_udp_ros_bridge/python_josn_tool
// DO NOT MANUALLY EDIT THE CONTENT OF THIS FILE, INSTEAD EDIT THE GENERATOR SCRIPT

// JSON PREVIEW :
//{
//   "topic": "",
//   "msgType": "example_interfaces/msg/UInt64",
//   "data": {
//      "data": "ulong"
//   }
//}


using Godot;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Collections.Generic;
using Godot.Collections;
using System.Linq;

namespace ROS2Messages.example_interfaces{
    /** This is an example message of using a primitive datatype, unint64. If you want to test with this that's fine, but if you are deploying it into a system you should create a semantically meaningful message type. If you want to embed it in another message, use the primitive data type instead. */
    
    public record UInt64 () {
        public ulong data { get; set; }= 0;
    }
    
     namespace msg {
        /** This is an example message of using a primitive datatype, unint64. If you want to test with this that's fine, but if you are deploying it into a system you should create a semantically meaningful message type. If you want to embed it in another message, use the primitive data type instead. */
        
        public class UInt64 : BaseMessage {
            
            /** The path to the topic you are sending to. */
            public override string topic { get; set; }= "";
            /** The type of topic you are sending. */
            public override string msgType { get; set; }= "example_interfaces/msg/UInt64";
            public example_interfaces.UInt64 data { get; set; }= new();
            public override string to_json(JsonSerializerOptions options = null) {
                return JsonSerializer.Serialize(this, options??defaultOptions);
            }
            
            public override UInt64 from_json(string json, JsonSerializerOptions options = null) {
                return JsonSerializer.Deserialize<UInt64>(json, options??defaultOptions);
            }
        }
    }
}


