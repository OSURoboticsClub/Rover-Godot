// THIS FILE IS AUTO GENERATED THROUGH THE SCRIPT IN ROVER-GODOT/godot_udp_ros_bridge/python_josn_tool
// DO NOT MANUALLY EDIT THE CONTENT OF THIS FILE, INSTEAD EDIT THE GENERATOR SCRIPT

// JSON PREVIEW :
//{
//   "topic": "",
//   "msgType": "example_interfaces/msg/Int16MultiArray",
//   "data": {
//      "layout": {
//         "dim": {
//            "label": "string",
//            "size": "uint",
//            "stride": "uint"
//         },
//         "data_offset": "uint"
//      },
//      "data": "List<short>"
//   }
//}


using Godot;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Collections.Generic;
using Godot.Collections;
using System.Linq;

namespace ROS2Messages.example_interfaces{
	/** <summary>This is an example of using complex datatypes. It is not recommended to use directly. To use a similar datastruct please define a custom message with appropriate semantic meaning. Please look at the MultiArrayLayout message definition for documentation on all multiarrays. </summary> */
	public record Int16MultiArray () {
		/** <summary>specification of data layout</summary> */
		public MultiArrayLayout layout { get; set; }= new();
		/** <summary>array of data</summary> */
		public List<short> data { get; set; }= new();
	}
	
	 namespace msg {
		/** <summary>This is an example of using complex datatypes. It is not recommended to use directly. To use a similar datastruct please define a custom message with appropriate semantic meaning. Please look at the MultiArrayLayout message definition for documentation on all multiarrays. </summary> */
		public class Int16MultiArray : BaseMessage {
			
			/** <summary>The path to the topic you are sending to.</summary> */
			public override string topic { get; set; }= "";
			/** <summary>The type of topic you are sending.</summary> */
			public override string msgType { get; set; }= "example_interfaces/msg/Int16MultiArray";
			public example_interfaces.Int16MultiArray data { get; set; }= new();
			public override string to_json(JsonSerializerOptions options = null) {
				return JsonSerializer.Serialize(this, options??defaultOptions);
			}
			
			public override Int16MultiArray from_json(string json, JsonSerializerOptions options = null) {
				return JsonSerializer.Deserialize<Int16MultiArray>(json, options??defaultOptions);
			}
		}
	}
}


