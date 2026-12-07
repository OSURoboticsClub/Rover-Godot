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
	/** <summary>This is an example of using complex datatypes. It is not recommended to use directly. To use a similar datastruct please define a custom message with appropriate semantic meaning. </summary> */
	public record MultiArrayDimension () {
		/** <summary>label of given dimension</summary> */
		public string label { get; set; }= "";
		/** <summary>size of given dimension (in type units)</summary> */
		public uint size { get; set; }= 0;
		/** <summary>stride of given dimension</summary> */
		public uint stride { get; set; }= 0;
	}
	
	 namespace msg {
		/** <summary>This is an example of using complex datatypes. It is not recommended to use directly. To use a similar datastruct please define a custom message with appropriate semantic meaning. </summary> */
		public class MultiArrayDimension : BaseMessage {
			
			/** <summary>The path to the topic you are sending to.</summary> */
			public override string topic { get; set; }= "";
			/** <summary>The type of topic you are sending.</summary> */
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


