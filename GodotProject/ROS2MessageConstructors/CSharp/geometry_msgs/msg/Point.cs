// THIS FILE IS AUTO GENERATED THROUGH THE SCRIPT IN ROVER-GODOT/godot_udp_ros_bridge/python_josn_tool
// DO NOT MANUALLY EDIT THE CONTENT OF THIS FILE, INSTEAD EDIT THE GENERATOR SCRIPT

// JSON PREVIEW :
//{
//   "topic": "",
//   "msgType": "geometry_msgs/msg/Point",
//   "data": {
//      "x": "double",
//      "y": "double",
//      "z": "double"
//   }
//}


using Godot;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Collections.Generic;
using Godot.Collections;
using System.Linq;

namespace ROS2Messages.geometry_msgs{
	/** <summary>This contains the position of a point in free space </summary> */
	public record Point () {
		public double x { get; set; }= 0.0;
		public double y { get; set; }= 0.0;
		public double z { get; set; }= 0.0;
	}
	
	 namespace msg {
		/** <summary>This contains the position of a point in free space </summary> */
		public class PointMessage : BaseMessage {
			
			/** <summary>The path to the topic you are sending to.</summary> */
			public override string topic { get; set; }= "";
			/** <summary>The type of topic you are sending.</summary> */
			public override string msgType { get; set; }= "geometry_msgs/msg/Point";
			public geometry_msgs.Point data { get; set; }= new();
			public override string to_json(JsonSerializerOptions options = null) {
				return JsonSerializer.Serialize(this, options??defaultOptions);
			}
			
			public override PointMessage from_json(string json, JsonSerializerOptions options = null) {
				return JsonSerializer.Deserialize<PointMessage>(json, options??defaultOptions);
			}
		}
	}
}


