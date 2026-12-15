// THIS FILE IS AUTO GENERATED THROUGH THE SCRIPT IN ROVER-GODOT/godot_udp_ros_bridge/python_josn_tool
// DO NOT MANUALLY EDIT THE CONTENT OF THIS FILE, INSTEAD EDIT THE GENERATOR SCRIPT

// JSON PREVIEW :
//{
//   "topic": "",
//   "msgType": "example_interfaces/msg/MultiArrayDimension",
//   "data": {
//      "label": "string",
//      "size": "uint",
//      "stride": "uint"
//   }
//}


using Godot;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Collections.Generic;
using Godot.Collections;
using System.Linq;

namespace ROS2Messages.example_interfaces{
    /** This is an example of using complex datatypes. It is not recommended to use directly. To use a similar datastruct please define a custom message with appropriate semantic meaning. */
    
    public record MultiArrayDimension () {
        /** label of given dimension */
        public string label { get; set; }= "";
        /** size of given dimension (in type units) */
        public uint size { get; set; }= 0;
        /** stride of given dimension */
        public uint stride { get; set; }= 0;
    }
    
     namespace msg {
        /** This is an example of using complex datatypes. It is not recommended to use directly. To use a similar datastruct please define a custom message with appropriate semantic meaning. */
        
        public class MultiArrayDimension : BaseMessage {
            
            /** The path to the topic you are sending to. */
            public override string topic { get; set; }= "";
            /** The type of topic you are sending. */
            public override string msgType { get; set; }= "example_interfaces/msg/MultiArrayDimension";
            public example_interfaces.MultiArrayDimension data { get; set; }= new();
            public override string to_json(JsonSerializerOptions options = null) {
                return JsonSerializer.Serialize(this, options??defaultOptions);
            }
            
            public override MultiArrayDimension from_json(string json, JsonSerializerOptions options = null) {
                return JsonSerializer.Deserialize<MultiArrayDimension>(json, options??defaultOptions);
            }
        }
    }
}


