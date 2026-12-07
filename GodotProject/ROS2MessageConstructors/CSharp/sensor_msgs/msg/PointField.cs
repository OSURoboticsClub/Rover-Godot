// THIS FILE IS AUTO GENERATED THROUGH THE SCRIPT IN ROVER-GODOT/godot_udp_ros_bridge/python_josn_tool
// DO NOT MANUALLY EDIT THE CONTENT OF THIS FILE, INSTEAD EDIT THE GENERATOR SCRIPT

// JSON PREVIEW :
//{
//   "topic": "",
//   "msgType": "sensor_msgs/msg/PointField",
//   "data": {
//      "INT8": "byte",
//      "UINT8": "byte",
//      "INT16": "byte",
//      "UINT16": "byte",
//      "INT32": "byte",
//      "UINT32": "byte",
//      "FLOAT32": "byte",
//      "FLOAT64": "byte",
//      "name": "string",
//      "offset": "uint",
//      "datatype": "byte",
//      "count": "uint"
//   }
//}


using Godot;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Collections.Generic;
using Godot.Collections;
using System.Linq;

namespace ROS2Messages.sensor_msgs{
	/** <summary>This message holds the description of one point entry in the PointCloud2 message format. Common PointField names are x, y, z, intensity, rgb, rgba </summary> */
	public record PointField () {
		public byte INT8 { get; set; }= 0;
		public byte UINT8 { get; set; }= 0;
		public byte INT16 { get; set; }= 0;
		public byte UINT16 { get; set; }= 0;
		public byte INT32 { get; set; }= 0;
		public byte UINT32 { get; set; }= 0;
		public byte FLOAT32 { get; set; }= 0;
		public byte FLOAT64 { get; set; }= 0;
		/** <summary>Name of field</summary> */
		public string name { get; set; }= "";
		/** <summary>Offset from start of point struct</summary> */
		public uint offset { get; set; }= 0;
		/** <summary>Datatype enumeration, see above</summary> */
		public byte datatype { get; set; }= 0;
		/** <summary>How many elements in the field</summary> */
		public uint count { get; set; }= 0;
	}
	
	 namespace msg {
		/** <summary>This message holds the description of one point entry in the PointCloud2 message format. Common PointField names are x, y, z, intensity, rgb, rgba </summary> */
		public class PointField : BaseMessage {
			
			/** <summary>The path to the topic you are sending to.</summary> */
			public override string topic { get; set; }= "";
			/** <summary>The type of topic you are sending.</summary> */
			public override string msgType { get; set; }= "sensor_msgs/msg/PointField";
			public sensor_msgs.PointField data { get; set; }= new();
			public override string to_json(JsonSerializerOptions options = null) {
				return JsonSerializer.Serialize(this, options??defaultOptions);
			}
			
			public override PointField from_json(string json, JsonSerializerOptions options = null) {
				return JsonSerializer.Deserialize<PointField>(json, options??defaultOptions);
			}
		}
	}
}


