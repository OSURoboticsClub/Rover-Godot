// THIS FILE IS AUTO GENERATED THROUGH THE SCRIPT IN ROVER-GODOT/godot_udp_ros_bridge/python_josn_tool
// DO NOT MANUALLY EDIT THE CONTENT OF THIS FILE, INSTEAD EDIT THE GENERATOR SCRIPT

// JSON PREVIEW :
//{
//   "topic": "",
//   "msgType": "std_msgs/msg/Int32MultiArray",
//   "data": {
//      "layout": {
//         "dim": {
//            "label": "string",
//            "size": "uint",
//            "stride": "uint"
//         },
//         "data_offset": "uint"
//      },
//      "data": "List<int>"
//   }
//}


using Godot;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Collections.Generic;
using Godot.Collections;
using System.Linq;

namespace ROS2Messages.std_msgs{
    /** This was originally provided as an example message. It is deprecated as of Foxy It is recommended to create your own semantically meaningful message. However if you would like to continue using this please use the equivalent in example_msgs. Please look at the MultiArrayLayout message definition for documentation on all multiarrays. */
    
    public record Int32MultiArray () {
        /** specification of data layout */
        public MultiArrayLayout layout { get; set; }= new();
        /** array of data */
        public List<int> data { get; set; }= new();
    }
    
     namespace msg {
        /** This was originally provided as an example message. It is deprecated as of Foxy It is recommended to create your own semantically meaningful message. However if you would like to continue using this please use the equivalent in example_msgs. Please look at the MultiArrayLayout message definition for documentation on all multiarrays. */
        
        public class Int32MultiArray : BaseMessage {
            
            /** The path to the topic you are sending to. */
            public override string topic { get; set; }= "";
            /** The type of topic you are sending. */
            public override string msgType { get; set; }= "std_msgs/msg/Int32MultiArray";
            public std_msgs.Int32MultiArray data { get; set; }= new();
            public override string to_json(JsonSerializerOptions options = null) {
                return JsonSerializer.Serialize(this, options??defaultOptions);
            }
            
            public override Int32MultiArray from_json(string json, JsonSerializerOptions options = null) {
                return JsonSerializer.Deserialize<Int32MultiArray>(json, options??defaultOptions);
            }
        }
    }
}


