// THIS FILE IS AUTO GENERATED THROUGH THE SCRIPT IN ROVER-GODOT/godot_udp_ros_bridge/python_josn_tool
// DO NOT MANUALLY EDIT THE CONTENT OF THIS FILE, INSTEAD EDIT THE GENERATOR SCRIPT

// JSON PREVIEW :
//{
//   "topic": "",
//   "msgType": "example_interfaces/msg/Float64MultiArray",
//   "data": {
//      "layout": {
//         "dim": {
//            "label": "string",
//            "size": "uint",
//            "stride": "uint"
//         },
//         "data_offset": "uint"
//      },
//      "data": "List<double>"
//   }
//}


using Godot;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Collections.Generic;
using Godot.Collections;
using System.Linq;

namespace ROS2Messages.example_interfaces{
    /** This is an example of using complex datatypes. It is not recommended to use directly. To use a similar datastruct please define a custom message with appropriate semantic meaning. Please look at the MultiArrayLayout message definition for documentation on all multiarrays. */
    
    public record Float64MultiArray () {
        /** specification of data layout */
        public MultiArrayLayout layout { get; set; }= new();
        /** array of data */
        public List<double> data { get; set; }= new();
    }
    
     namespace msg {
        /** This is an example of using complex datatypes. It is not recommended to use directly. To use a similar datastruct please define a custom message with appropriate semantic meaning. Please look at the MultiArrayLayout message definition for documentation on all multiarrays. */
        
        public class Float64MultiArray : BaseMessage {
            
            /** The path to the topic you are sending to. */
            public override string topic { get; set; }= "";
            /** The type of topic you are sending. */
            public override string msgType { get; set; }= "example_interfaces/msg/Float64MultiArray";
            public example_interfaces.Float64MultiArray data { get; set; }= new();
            public override string to_json(JsonSerializerOptions options = null) {
                return JsonSerializer.Serialize(this, options??defaultOptions);
            }
            
            public override Float64MultiArray from_json(string json, JsonSerializerOptions options = null) {
                return JsonSerializer.Deserialize<Float64MultiArray>(json, options??defaultOptions);
            }
        }
    }
}


