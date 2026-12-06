// THIS FILE IS AUTO GENERATED THROUGH THE SCRIPT IN ROVER-GODOT/godot_udp_ros_bridge/python_josn_tool
// DO NOT MANUALLY EDIT THE CONTENT OF THIS FILE, INSTEAD EDIT THE GENERATOR SCRIPT

// JSON PREVIEW :
//{
//   "topic": "",
//   "msgType": "sensor_msgs/msg/CompressedImage",
//   "data": {
//      "header": "std_msgs.Header",
//      "format": "string",
//      "data": "List<byte>"
//   }
//}


using Godot;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Collections.Generic;
using Godot.Collections;
using System.Linq;

namespace ROS2Messages.sensor_msgs{
	/** <summary>This message contains a compressed image. </summary> */
	public record CompressedImage () {
		/** <summary>Header timestamp should be acquisition time of image</summary> */
		public std_msgs.Header header { get; set; }= new();
		/** <summary>Specifies the format of the data</summary> */
		public string format { get; set; }= "";
		/** <summary>Compressed image buffer</summary> */
		public List<byte> data { get; set; }= new();
	}
	
	 namespace msg {
		/** <summary>This message contains a compressed image. </summary> */
		public class CompressedImage : BaseMessage {
			/** <summary>The path to the topic you are sending to.</summary> */
			public override string topic { get; set; }= "";
			/** <summary>The type of topic you are sending.</summary> */
			public override string msgType { get; set; }= "sensor_msgs/msg/CompressedImage";
			public sensor_msgs.CompressedImage data { get; set; }= new();
			public CompressedImage(){}
			public override string to_json() {
				return JsonSerializer.Serialize(this);
			}
			public override CompressedImage from_json(string json) {
				return JsonSerializer.Deserialize<CompressedImage>(json);
			}
		}
	}
}


