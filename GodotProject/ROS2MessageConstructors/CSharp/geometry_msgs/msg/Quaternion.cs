// THIS FILE IS AUTO GENERATED THROUGH THE SCRIPT IN ROVER-GODOT/godot_udp_ros_bridge/python_josn_tool
// DO NOT MANUALLY EDIT THE CONTENT OF THIS FILE, INSTEAD EDIT THE GENERATOR SCRIPT

// JSON PREVIEW :
//{
//   "topic": "",
//   "msgType": "geometry_msgs/msg/Quaternion",
//   "data": {
//      "x": "double",
//      "y": "double",
//      "z": "double",
//      "w": "double"
//   }
//}


using Godot;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Collections.Generic;
using Godot.Collections;
using System.Linq;

namespace ROS2Messages.geometry_msgs{
	/** <summary>This represents an orientation in free space in quaternion form. </summary> */
	public record Quaternion () {
		public double x { get; set; }= 0.0;
		public double y { get; set; }= 0.0;
		public double z { get; set; }= 0.0;
		public double w { get; set; }= 0.0;
	}
	
	 namespace msg {
		/** <summary>This represents an orientation in free space in quaternion form. </summary> */
		public class QuaternionMessage : BaseMessage {
			
			/** <summary>The path to the topic you are sending to.</summary> */
			public override string topic { get; set; }= "";
			/** <summary>The type of topic you are sending.</summary> */
			public override string msgType { get; set; }= "geometry_msgs/msg/Quaternion";
			public geometry_msgs.Quaternion data { get; set; }= new();
			public override string to_json(JsonSerializerOptions options = null) {
				return JsonSerializer.Serialize(this, options??defaultOptions);
			}
			
			public override QuaternionMessage from_json(string json, JsonSerializerOptions options = null) {
				return JsonSerializer.Deserialize<QuaternionMessage>(json, options??defaultOptions);
			}
		}
	}
}


